using UnityEngine;

public class FinishLine : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<PlayerBox>() == null) return;
        if (GameManager.Instance == null || GameManager.Instance.IsOver) return;

        // confetti everywhere
        for (int i = 0; i < 5; i++)
        {
            Vector3 p = transform.position + new Vector3(0f, 1f, Random.Range(-2.5f, 2.5f));
            Fx.Burst(p, PaintColors.Get((Paint)Random.Range(1, 5)), 35);
        }
        GameManager.Instance.ReachedFinish();
    }
}
