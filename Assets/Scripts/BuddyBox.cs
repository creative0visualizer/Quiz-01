using UnityEngine;

// The other boxes walking around the maze. They wander inside their own little
// area and get "shy" (run away) when the player has the same color as them.
[RequireComponent(typeof(Rigidbody))]
public class BuddyBox : MonoBehaviour
{
    [SerializeField] Paint paint = Paint.Teal;
    [SerializeField] Renderer body;
    [SerializeField] Wobble wobble;

    [Header("Wander area (world space)")]
    [SerializeField] Vector3 areaCenter;
    [SerializeField] Vector2 areaSize = new Vector2(4f, 3f);

    [Header("Movement")]
    [SerializeField] float speed = 2.2f;
    [SerializeField] float shyRadius = 3.2f;
    [SerializeField] float shySpeed = 4.2f;

    public Paint CurrentPaint => paint;

    Rigidbody rb;
    Vector3 target;
    float waitTimer;
    float catchCooldown;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        if (areaCenter == Vector3.zero) areaCenter = transform.position;
    }

    void Start()
    {
        PaintColors.Tint(body, PaintColors.Get(paint));
        PickNewSpot();
        waitTimer = Random.Range(0f, 0.8f);   // so they don't all start at the same time
    }

    void FixedUpdate()
    {
        if (catchCooldown > 0f) catchCooldown -= Time.fixedDeltaTime;
        if (GameManager.Instance != null && GameManager.Instance.IsOver) return;

        Vector3 pos = rb.position;
        float spd = speed;

        var player = PlayerBox.Current;
        if (player != null && player.CurrentPaint == paint)
        {
            Vector3 away = pos - player.transform.position;
            away.y = 0f;
            if (away.magnitude < shyRadius)
            {
                target = Clamp(pos + away.normalized * 2.5f);
                spd = shySpeed;
                waitTimer = 0f;
            }
        }

        if (waitTimer > 0f)
        {
            waitTimer -= Time.fixedDeltaTime;
            return;
        }

        Vector3 next = Vector3.MoveTowards(pos, target, spd * Time.fixedDeltaTime);
        Vector3 step = next - pos;
        rb.MovePosition(next);

        if (step.sqrMagnitude > 0.00001f)
        {
            Quaternion look = Quaternion.LookRotation(step.normalized, Vector3.up);
            rb.MoveRotation(Quaternion.RotateTowards(rb.rotation, look, 360f * Time.fixedDeltaTime));
        }

        if ((next - target).sqrMagnitude < 0.01f)
        {
            waitTimer = Random.Range(0.15f, 1.1f);
            PickNewSpot();
        }
    }

    void PickNewSpot()
    {
        float hx = areaSize.x * 0.5f;
        float hz = areaSize.y * 0.5f;
        target = new Vector3(areaCenter.x + Random.Range(-hx, hx), transform.position.y, areaCenter.z + Random.Range(-hz, hz));
    }

    Vector3 Clamp(Vector3 p)
    {
        float hx = areaSize.x * 0.5f;
        float hz = areaSize.y * 0.5f;
        p.x = Mathf.Clamp(p.x, areaCenter.x - hx, areaCenter.x + hx);
        p.z = Mathf.Clamp(p.z, areaCenter.z - hz, areaCenter.z + hz);
        p.y = transform.position.y;
        return p;
    }

    // returns true if the colors matched
    public bool TryCatch(PlayerBox player)
    {
        if (catchCooldown > 0f) return true;   // just got caught, ignore the extra hits
        if (player.CurrentPaint != paint) return false;

        catchCooldown = 1f;
        GameManager.Instance?.AddMatch();
        HudView.Floater(transform.position, "+10", PaintColors.Get(paint));
        Fx.Burst(transform.position + Vector3.up * 0.7f, PaintColors.Get(paint), 30);
        Blip.Play(Blip.Sound.Pop);

        paint = PaintColors.RandomOtherThan(paint);
        PaintColors.Tint(body, PaintColors.Get(paint));
        if (wobble) wobble.Pop(0.5f);

        // hop to a new spot so it doesn't sit inside the player
        target = Clamp(transform.position + (transform.position - player.transform.position).normalized * 2f);
        waitTimer = 0f;
        return true;
    }

    void OnDrawGizmosSelected()
    {
        Vector3 c = areaCenter == Vector3.zero ? transform.position : areaCenter;
        Gizmos.color = PaintColors.Get(paint);
        Gizmos.DrawWireCube(c, new Vector3(areaSize.x, 0.1f, areaSize.y));
    }
}
