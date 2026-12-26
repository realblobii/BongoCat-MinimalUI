using UnityEngine;
using UnityEngine.UI;

public partial class MinimalUI
{
    RectTransform inventoryHeader, backing;

    void BindSideTabs()
    {
        foreach (var tab in tabs)
            if (tab.name == "InventoryHeader") inventoryHeader = tab;
        if (!inventoryHeader) return;

        // Draw below the buttons, outside their layout group. The opaque
        // center also gives the Linux input region a single continuous target.
        var obj = new GameObject("Inventory tab backing", typeof(RectTransform),
            typeof(CanvasRenderer), typeof(RawImage));
        obj.layer = frame.gameObject.layer;
        backing = (RectTransform)obj.transform;
        backing.SetParent(panel.parent, false);
        backing.SetSiblingIndex(1);
        var image = obj.GetComponent<RawImage>();
        const int w = 96, h = 204;
        var pixels = new Color32[w * h];
        Color32 rim = new Color32(110, 49, 43, 255);
        Color32 fill = new Color32(152, 68, 60, 255);
        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            float dx = Mathf.Max(0, Mathf.Abs(x + .5f - w / 2) - (w / 2 - 10));
            float dy = Mathf.Max(0, Mathf.Abs(y + .5f - h / 2) - (h / 2 - 10));
            float radius = Mathf.Sqrt(dx * dx + dy * dy);
            Color color = Color.Lerp(fill, rim, Mathf.Clamp01(radius - 7.5f));
            color.a = Mathf.Clamp01(10.5f - radius);
            pixels[y * w + x] = color;
        }
        var texture = new Texture2D(w, h, TextureFormat.RGBA32, false);
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        image.texture = texture;
        obj.SetActive(false);
    }

    void UpdateSideTabs()
    {
        if (!backing) return;
        bool show = compact && inventoryHeader.gameObject.activeInHierarchy;
        if (backing.gameObject.activeSelf != show) backing.gameObject.SetActive(show);
        if (!show) return;
        inventoryHeader.GetWorldCorners(corners);
        float unit = Mathf.Abs(inventoryHeader.lossyScale.y);
        // The selected button extends four units outward. The final row
        // ends eight units below the header's nominal layout rectangle.
        float x0 = Mathf.Min(corners[0].x, corners[2].x) - 10 * unit;
        float x1 = Mathf.Max(corners[0].x, corners[2].x) + 10 * unit;
        float y0 = corners[0].y - 14 * unit;
        float y1 = corners[2].y + 6 * unit;
        var center = new Vector3((x0 + x1) / 2, (y0 + y1) / 2, panel.position.z);
        var size = new Vector2(x1 - x0, y1 - y0) / backing.lossyScale.x;
        if ((backing.sizeDelta - size).sqrMagnitude > .01f) backing.sizeDelta = size;
        if ((backing.position - center).sqrMagnitude > .01f) backing.position = center;
    }
}
