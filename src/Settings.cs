using UnityEngine;
using UnityEngine.UI;

public partial class MinimalUI
{
    RectTransform scrollBar, content, settings, categoryRow, bridge, panel;
    VerticalLayoutGroup settingsLayout, categoryLayout;
    MenuWindow sidePosition;
    Vector2 nativeSize, nativeRowSize, nativeRowPosition;
    int nativePadding;
    Vector2 nativeScrollMax, nativeContentSize;
    bool compact;

    static MinimalUI current;
    static bool focusHook;

    // A focus-follows-mouse WM can report a transient focus loss during
    // a pointer crossing. Ignore it only over this open menu and its bridge.
    static bool BeforeFocus(bool __0, GameObject ____gameObject)
    {
        var ui = current;
        if (__0 || ui == null || !ui.compact || !ui.panel ||
            ____gameObject != ui.panel.gameObject || !ui.bridge.gameObject.activeInHierarchy)
            return true;
        var pointer = BongoCat.OSSpecific.TransparentWindow.MousePosition;
        if (ui.backing && ui.backing.gameObject.activeInHierarchy &&
            ui.backing.rect.Contains(ui.backing.InverseTransformPoint(pointer))) return false;
        return !ui.bridge.rect.Contains(ui.bridge.InverseTransformPoint(pointer));
    }

    void BindSettings()
    {
        panel = (RectTransform)menu.transform;
        settings = (RectTransform)panel.Find("Content/SettingsView");
        content = (RectTransform)settings.parent;
        nativeContentSize = content.sizeDelta;
        scrollBar = (RectTransform)settings.Find("ScrollBar");
        nativeScrollMax = scrollBar.offsetMax;
        categoryRow = (RectTransform)settings.Find("TabButtons");
        settingsLayout = settings.GetComponent<VerticalLayoutGroup>();
        categoryLayout = categoryRow.GetComponent<VerticalLayoutGroup>();
        sidePosition = categoryRow.GetComponent<MenuWindow>();
        nativeSize = panel.sizeDelta;
        nativeRowSize = categoryRow.sizeDelta;
        nativeRowPosition = categoryRow.anchoredPosition;
        nativePadding = settingsLayout.padding.top;

        // Keep the bridge behind the cat, buttons and all native menu canvases.
        var hit = new GameObject("Settings hover area", typeof(RectTransform), typeof(CanvasRenderer), typeof(RawImage));
        hit.layer = frame.gameObject.layer;
        bridge = (RectTransform)hit.transform;
        bridge.SetParent(panel.parent, false);
        bridge.SetSiblingIndex(0);
        // Keep inherited alpha opaque for InteractiveUiArea's X11 hit test.
        var empty = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        empty.SetPixels(new[] { Color.clear });
        empty.Apply(false, true);
        hit.GetComponent<RawImage>().texture = empty;
        hit.SetActive(false);
        BindSideTabs();
        BindFooter();
        current = this;
        if (!focusHook)
        {
            focusHook = true;
            HarmonyInstance.Patch(HarmonyLib.AccessTools.Method(typeof(OnDefocusCallback), "OnApplicationFocus"),
                prefix: new HarmonyLib.HarmonyMethod(typeof(MinimalUI), nameof(BeforeFocus)));
        }
    }

    void UpdateSettingsLayout()
    {
        // Keep the outer frame and input region stable when the active page
        // changes. Otherwise the header jumps away from the pointer.
        bool active = opt.Enabled && panel.gameObject.activeInHierarchy;
        if (!active && bridge.gameObject.activeSelf) bridge.gameObject.SetActive(false);
        if (active == compact) return;
        compact = active;
        SetFooter(active);
        sidePosition.enabled = categoryLayout.enabled = !active;
        panel.sizeDelta = active ? nativeSize + new Vector2(56, 98) : nativeSize;
        content.sizeDelta = active ? new Vector2(nativeContentSize.x, 352) : nativeContentSize;
        scrollBar.offsetMax = active ? nativeScrollMax - new Vector2(0, 98) : nativeScrollMax;
        settingsLayout.padding.top = nativePadding + (active ? 98 : 0);
        categoryRow.sizeDelta = active ? new Vector2(300, 94) : nativeRowSize;
        categoryRow.anchoredPosition = active ? new Vector2(300, 0) : nativeRowPosition;
        if (active)
        {
            // Preserve each localized button, its listeners and native navigation order.
            for (int i = 0; i < categoryRow.childCount; i++)
            {
                var item = (RectTransform)categoryRow.GetChild(i);
                int j = i;
                float x = j == 6 ? 150 : 48 + 102 * (j / 2);
                float y = j == 6 ? -78 : -14 - 32 * (j % 2);
                item.sizeDelta = j == 6 ? new Vector2(300, 28) : new Vector2(96, 28);
                item.anchoredPosition = new Vector2(x, y);
            }
        }
        if (panel.gameObject.activeInHierarchy) LayoutRebuilder.ForceRebuildLayoutImmediate(panel);
    }

    void UpdateBridge(Rect cat, Vector3 anchor)
    {
        if (!compact) return;
        panel.GetWorldCorners(corners);
        float left = Mathf.Min(corners[0].x, Mathf.Min(cat.xMin, anchor.x - half) - 8);
        float right = Mathf.Max(corners[2].x, Mathf.Max(cat.xMax, anchor.x + half) + 8);
        float bottom = Mathf.Min(cat.yMin, corners[0].y);
        float top = Mathf.Max(cat.yMax, corners[2].y);
        var center = new Vector3((left + right) / 2, (bottom + top) / 2, panel.position.z);
        var size = new Vector2(right - left, top - bottom) / bridge.lossyScale.x;
        if ((bridge.sizeDelta - size).sqrMagnitude > .01f) bridge.sizeDelta = size;
        if ((bridge.position - center).sqrMagnitude > .01f) bridge.position = center;
        if (!bridge.gameObject.activeSelf) bridge.gameObject.SetActive(true);
    }
}
