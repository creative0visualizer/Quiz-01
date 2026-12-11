using UnityEngine;

public enum Paint
{
    None,
    Teal,
    Grape,
    Leaf,
    Lemon
}

public static class PaintColors
{
    // tweaked these a bunch, the original flat colors looked too dull for kids
    static readonly Color teal  = new Color32(38, 198, 186, 255);
    static readonly Color grape = new Color32(124, 92, 230, 255);
    static readonly Color leaf  = new Color32(108, 200, 72, 255);
    static readonly Color lemon = new Color32(255, 206, 46, 255);
    static readonly Color blank = new Color32(245, 245, 240, 255);

    public static Color Get(Paint p)
    {
        switch (p)
        {
            case Paint.Teal: return teal;
            case Paint.Grape: return grape;
            case Paint.Leaf: return leaf;
            case Paint.Lemon: return lemon;
            default: return blank;
        }
    }

    public static string Name(Paint p)
    {
        if (p == Paint.Grape) return "Purple";
        if (p == Paint.Leaf) return "Green";
        if (p == Paint.Lemon) return "Yellow";
        if (p == Paint.Teal) return "Blue";
        return "White";
    }

    public static Paint RandomOtherThan(Paint current)
    {
        Paint pick;
        do
        {
            pick = (Paint)Random.Range(1, 5);
        } while (pick == current);
        return pick;
    }

    // URP lit uses _BaseColor, keep _Color too in case someone swaps the shader
    public static void Tint(Renderer r, Color c)
    {
        if (r == null) return;
        var block = new MaterialPropertyBlock();
        r.GetPropertyBlock(block);
        block.SetColor("_BaseColor", c);
        block.SetColor("_Color", c);
        r.SetPropertyBlock(block);
    }
}
