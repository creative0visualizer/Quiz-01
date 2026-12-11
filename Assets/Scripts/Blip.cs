using UnityEngine;

// No sound files in the project yet, so the sounds are just made in code.
// Simple sine sweeps, good enough for a kids game.
[RequireComponent(typeof(AudioSource))]
public class Blip : MonoBehaviour
{
    public enum Sound { Pop, Bonk, Gate, Win, Lose }

    static Blip instance;

    AudioSource source;
    AudioClip pop, bonk, gate, win, lose;
    const int Rate = 44100;

    void Awake()
    {
        instance = this;
        source = GetComponent<AudioSource>();
        source.playOnAwake = false;

        pop  = Sweep("pop", 520f, 1250f, 0.12f);
        bonk = Sweep("bonk", 240f, 110f, 0.18f);
        gate = Sweep("gate", 700f, 980f, 0.09f);
        win  = Notes("win", new[] { 523f, 659f, 784f, 1046f }, 0.13f);
        lose = Notes("lose", new[] { 440f, 370f, 311f, 247f }, 0.18f);
    }

    public static void Play(Sound s)
    {
        if (instance == null) return;
        AudioClip clip = null;
        switch (s)
        {
            case Sound.Pop: clip = instance.pop; break;
            case Sound.Bonk: clip = instance.bonk; break;
            case Sound.Gate: clip = instance.gate; break;
            case Sound.Win: clip = instance.win; break;
            case Sound.Lose: clip = instance.lose; break;
        }
        instance.source.pitch = Random.Range(0.95f, 1.05f);
        instance.source.PlayOneShot(clip, 0.6f);
    }

    static AudioClip Sweep(string name, float from, float to, float length)
    {
        int n = Mathf.CeilToInt(Rate * length);
        var data = new float[n];
        float phase = 0f;
        for (int i = 0; i < n; i++)
        {
            float t = i / (float)n;
            float f = Mathf.Lerp(from, to, t);
            phase += 2f * Mathf.PI * f / Rate;
            float env = (1f - t) * Mathf.Min(1f, i / 200f);
            data[i] = Mathf.Sin(phase) * env * 0.5f;
        }
        var clip = AudioClip.Create(name, n, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }

    static AudioClip Notes(string name, float[] freqs, float noteLength)
    {
        int per = Mathf.CeilToInt(Rate * noteLength);
        var data = new float[per * freqs.Length];
        for (int k = 0; k < freqs.Length; k++)
        {
            for (int i = 0; i < per; i++)
            {
                float t = i / (float)per;
                float env = (1f - t) * Mathf.Min(1f, i / 150f);
                // a bit of the octave on top makes it sound less like a test tone
                float s = Mathf.Sin(2f * Mathf.PI * freqs[k] * i / Rate) + 0.3f * Mathf.Sin(4f * Mathf.PI * freqs[k] * i / Rate);
                data[k * per + i] = s * env * 0.35f;
            }
        }
        var clip = AudioClip.Create(name, data.Length, 1, Rate, false);
        clip.SetData(data, 0);
        return clip;
    }
}
