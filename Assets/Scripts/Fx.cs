using UnityEngine;

public class Fx : MonoBehaviour
{
    static Fx instance;

    [SerializeField] ParticleSystem confetti;

    void Awake()
    {
        instance = this;
    }

    public static void Burst(Vector3 pos, Color color, int count)
    {
        if (instance == null || instance.confetti == null) return;

        var ep = new ParticleSystem.EmitParams();
        ep.position = pos;
        ep.applyShapeToPosition = true;

        // mix in some white bits so it doesn't look flat
        for (int i = 0; i < count; i++)
        {
            ep.startColor = (i % 4 == 0) ? Color.white : color;
            instance.confetti.Emit(ep, 1);
        }
    }
}
