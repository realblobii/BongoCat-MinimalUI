using UnityEngine;
using UnityEngine.UI;
using System.IO;

public sealed class Glyph : RawImage
{
    const int N = 192;
    public Color32[] mask;
    public bool used;
    public Vector3 offset;
    int index;
    public void Hide() { used = false; gameObject.SetActive(false); }
    public void Show(int id, float x, float y, float angle, float size)
    {
        used = true; index = id;
        offset = new Vector3(x, y, 0);
        uvRect = new Rect(id % 4 * .25f, id / 4 * .25f, .25f, .25f);
        rectTransform.sizeDelta = Vector2.one * size * 1.5f / Mathf.Max(.01f, transform.parent.lossyScale.x);
        transform.localRotation = Quaternion.Euler(0, 0, angle);
        gameObject.SetActive(true);
    }
    public override bool Raycast(Vector2 p, Camera camera)
    {
        return used && Contains(p) && base.Raycast(p, camera);
    }
    public bool Contains(Vector2 p)
    {
        Vector2 v = transform.InverseTransformPoint(p);
        v = v / rectTransform.rect.width + Vector2.one * .5f;
        if (index == 11 && v.y >= 0 && v.y < .5f && Mathf.Abs(v.x - .5f) <= .36f) return true;
        if (index == 11 && (v - Vector2.one * .5f).sqrMagnitude < .09f) return true;
        int x = (int)(v.x * N), y = (int)(v.y * N);
        return x >= 0 && y >= 0 && x < N && y < N && mask[Address(index, x, y)].a > 50;
    }
    static int Address(int i, int x, int y) => (i / 4 * N + y) * 4 * N + i % 4 * N + x;
    static Color Parse(string s, Color fallback)
    {
        if (s != null && s.Length == 7 && int.TryParse(s.Substring(1), System.Globalization.NumberStyles.HexNumber, null, out int c))
            return new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255);
        return fallback;
    }
    public static Texture2D MakeAtlas(Options o, float[] widths, out Color32[] pixels)
    {
        var tex = new Texture2D(4 * N, 4 * N, TextureFormat.RGBA32, true);
        pixels = new Color32[16 * N * N];
        Color fill = Parse(o.TextColor, Color.white), edge = Parse(o.OutlineColor, Color.black);
        var asm = typeof(Glyph).Assembly;
        using var r = new BinaryReader(asm.GetManifestResourceStream(System.Array.Find(asm.GetManifestResourceNames(), n => n.EndsWith("Glyphs.bin"))));
        for (int i = 0; i < 16; i++)
        {
            widths[i] = r.ReadByte() / 128f;
            float stroke = Mathf.Clamp(128 * (i == 11 ? o.SettingsIconOutlineWidth / Mathf.Max(10, o.SettingsIconSize) : o.OutlineWidth / Mathf.Max(10, o.FontSize)), 0, 27);
            for (int y = 0; y < N; y++) for (int x = 0; x < N; x++)
            {
                float d = (r.ReadByte() - 128) / 3f;
                Color c = Color.Lerp(edge, i == 11 ? Color.white : fill, .5f + d * .5f);
                c.a = Mathf.Clamp01(.5f + (d + stroke) * .5f);
                pixels[Address(i, x, y)] = c;
            }
        }
        tex.SetPixels32(pixels); tex.Apply(true, true); return tex;
    }
}
