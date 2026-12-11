using UnityEngine;

// Camera mostly shows the whole maze, but leans a little towards the player.
public class CameraRig : MonoBehaviour
{
    static CameraRig instance;

    [SerializeField] Transform player;
    [SerializeField] Vector3 boardCenter = new Vector3(14.25f, 0f, 7.5f);
    [SerializeField] float follow = 0.07f;
    [SerializeField] float smooth = 3f;

    Vector3 startPos;
    Vector3 lean;
    float shakeAmount;

    void Awake()
    {
        instance = this;
        startPos = transform.position;
    }

    public static void Shake(float amount)
    {
        if (instance != null) instance.shakeAmount = Mathf.Max(instance.shakeAmount, amount);
    }

    void LateUpdate()
    {
        if (player != null)
        {
            Vector3 d = player.position - boardCenter;
            d.y = 0f;
            lean = Vector3.Lerp(lean, d * follow, smooth * Time.deltaTime);
        }

        Vector3 shake = Vector3.zero;
        if (shakeAmount > 0f)
        {
            shake = Random.insideUnitSphere * shakeAmount;
            shakeAmount = Mathf.MoveTowards(shakeAmount, 0f, Time.deltaTime);
        }

        transform.position = startPos + lean + shake;
    }
}
