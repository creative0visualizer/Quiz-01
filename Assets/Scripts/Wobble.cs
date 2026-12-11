using UnityEngine;

// squash & stretch, put it on the pivot object (pivot at the bottom of the box)
public class Wobble : MonoBehaviour
{
    [SerializeField] float stiffness = 220f;
    [SerializeField] float damping = 11f;
    [SerializeField] float idleBounce = 0.04f;

    Vector3 baseScale;
    float offset, velocity;
    float seed;

    void Awake()
    {
        baseScale = transform.localScale;
        seed = Random.value * 10f;
    }

    public void Pop(float amount)
    {
        velocity += amount * 12f;
    }

    void Update()
    {
        float dt = Mathf.Min(Time.deltaTime, 0.05f);
        float force = -stiffness * offset - damping * velocity;
        velocity += force * dt;
        offset += velocity * dt;

        float s = offset + Mathf.Sin((Time.time + seed) * 6f) * idleBounce;
        transform.localScale = new Vector3(
            baseScale.x * (1f - s * 0.5f),
            baseScale.y * (1f + s),
            baseScale.z * (1f - s * 0.5f));
    }
}
