using UnityEngine;

public class PaintGate : MonoBehaviour
{
    [SerializeField] Paint paint = Paint.Teal;
    [SerializeField] Renderer[] visuals;
    [SerializeField] float shimmerSpeed = 2.5f;

    float flash;

    void Start()
    {
        Refresh(0f);
    }

    void Update()
    {
        if (flash > 0f) flash -= Time.deltaTime * 2f;
        Refresh(Mathf.Sin(Time.time * shimmerSpeed + transform.position.x) * 0.5f + 0.5f);
    }

    void Refresh(float wave)
    {
        Color c = PaintColors.Get(paint);
        c = Color.Lerp(c, Color.white, Mathf.Max(0f, flash) * 0.6f);
        c.a = 0.35f + wave * 0.2f + Mathf.Max(0f, flash) * 0.4f;
        foreach (var r in visuals)
            PaintColors.Tint(r, c);
    }

    void OnTriggerEnter(Collider other)
    {
        var player = other.GetComponentInParent<PlayerBox>();
        if (player == null) return;

        if (player.CurrentPaint != paint)
        {
            flash = 1f;
            player.SetPaint(paint);
            HudView.Floater(player.transform.position, PaintColors.Name(paint) + "!", PaintColors.Get(paint));
        }
    }
}
