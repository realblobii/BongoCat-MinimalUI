using BongoCat.OSSpecific;
using MelonLoader;
using UnityEngine;
using UnityEngine.UI;
using BongoCat;
using System.Reflection;
[assembly: MelonInfo(typeof(MinimalUI), "BongoCat-MinimalUI", "1.4.0", "realblobii")]
[assembly: MelonGame("Irox Games", "BongoCat")]
public partial class MinimalUI : MelonMod
{
    static T Field<T>(object o, string name) => (T)o.GetType().GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(o);
    Options opt;
    TMPro.TMP_Text counter;
    RectTransform frame, gear, bar, windows;
    MenuRepositioner menu;
    System.Collections.Generic.List<RectTransform> tabs;
    readonly Glyph[] glyphs = new Glyph[17];
    readonly System.Collections.Generic.Dictionary<Graphic, bool> original = new();
    string last;
    bool dirty = true;
    float lastScale;
    Texture2D atlas;
    Color32[] pixels;
    readonly float[] widths = new float[16];
    readonly Vector3[] corners = new Vector3[4];
    public override void OnInitializeMelon()
    {
        BindController();
        MelonPreferences.CreateCategory<Options>("MinimalUI");
        MelonPreferences.Save();
        ConfigureDiscordPrivacy();
    }
    public override void OnPreferencesLoaded(string path) { dirty = true; }
    void Bind()
    {
        counter = Field<TMPro.TMP_Text>(Pets.Instance, "_petsText");
        frame = (RectTransform)counter.transform.parent;
        bar = (RectTransform)frame.parent;
        gear = (RectTransform)bar.Find("Inventory_Button");
        foreach (var m in Resources.FindObjectsOfTypeAll<MenuRepositioner>())
            if (m.transform.parent && m.transform.parent.name == "MainCat") { menu = m; break; }
        windows = Field<RectTransform>(menu, "_windows");
        tabs = Field<System.Collections.Generic.List<RectTransform>>(menu, "_sideTabs");
        original.Clear();
        foreach (var g in bar.GetComponentsInChildren<Graphic>(true))
            if (g.transform == frame || g.transform == gear || g.transform == counter.transform ||
               g.transform.parent == gear || g.name == "UI Overlay") original[g] = g.enabled;
        for (int i = 0; i < glyphs.Length; i++)
        {
            var obj = new GameObject("MinimalUI", typeof(RectTransform), typeof(CanvasRenderer), typeof(Glyph));
            obj.layer = frame.gameObject.layer;
            obj.transform.SetParent(i == 16 ? gear : frame, false);
            glyphs[i] = obj.GetComponent<Glyph>();
        }
        BindSettings();
        gear.GetComponent<Button>().onClick.AddListener(OpenSettings);
        dirty = true;
        LoggerInstance.Msg("Bound native counter and menu");
    }
    void OpenSettings()
    {
        if (opt.Enabled && menu.gameObject.activeInHierarchy)
        {
            var pages = menu.GetComponentInChildren<MenuTabs>(true);
            if (pages) pages.GetComponent<Tabs>().OpenTab((int)MenuTabs.MenuTab.Settings);
        }
    }
    void Refresh()
    {
        dirty = false;
        opt = MelonPreferences.GetCategory<Options>("MinimalUI");
        foreach (var kv in original)
            kv.Key.enabled = kv.Value && (!opt.Enabled || (!opt.TransparentBackground && kv.Key.transform == frame));
        foreach (var g in glyphs) g.gameObject.SetActive(false);
        last = null;
        menu.enabled = !(opt.Enabled && opt.SmartMenuPositioning);
        UpdateSettingsLayout();
        if (!opt.Enabled) { UpdateSideTabs(); return; }
        if (atlas) UnityEngine.Object.Destroy(atlas);
        atlas = Glyph.MakeAtlas(opt, widths, out pixels);
        foreach (var g in glyphs) { g.texture = atlas; g.mask = pixels; }
    }
    public override void OnLateUpdate()
    {
        if (!Pets.Instance || !Cat.Instance || !SettingsManager.Instance) return;
        if (!counter) Bind();
        if (dirty) Refresh();
        UpdateSettingsLayout();
        if (!opt.Enabled) { UpdateSideTabs(); return; }
        Rect cat = Cat.Instance.RestingWorldRect;
        float scale = opt.FollowCatScale ? SettingsManager.Instance.CatScaleSetting.GetRealScaleFactor() : 1f;
        if (last != counter.text || scale != lastScale)
        {
            last = counter.text; lastScale = scale;
            Layout(last ?? "", scale);
        }
        var origin = cat.center;
        float x = Mathf.Clamp(origin.x + opt.CounterOffsetX * scale, half + 2, Screen.width - half - 2);
        float y = cat.yMax - 0.27f * cat.height + opt.CounterOffsetY * scale + rise;
        if (y + rise + curve > Screen.height) y = cat.yMin - rise - curve - opt.CounterOffsetY * scale;
        var pointer = TransparentWindow.MousePosition;
        var anchor = new Vector3(x, Mathf.Clamp(y, rise, Screen.height - rise - curve), 0);
        bool visible = !opt.AutoHide || menu.gameObject.activeInHierarchy ||
            Vector2.Distance(TransparentWindow.MousePosition, origin) < Mathf.Max(half, cat.width) * 1.6f;
        if (visible != shown) { shown = visible; last = null; }
        for (int i = 0; i < glyphs.Length; i++)
        {
            var g = glyphs[i];
            if (g.used && g.gameObject.activeSelf != visible) g.gameObject.SetActive(visible);
            if (!g.used || !visible) continue;
            var p = anchor + g.offset;
            if ((g.transform.position - p).sqrMagnitude > .001f) g.transform.position = p;
            // The Linux input region is a list of rectangles. Only request a
            // rectangle while the pointer actually hits the painted glyph.
            bool hit = g.Contains(pointer);
            if (g.raycastTarget != hit) g.raycastTarget = hit;
        }
        if (opt.SmartMenuPositioning && menu.gameObject.activeInHierarchy)
            PlaceMenu(cat, anchor.y + rise + curve, anchor.y - rise);
        UpdateBridge(cat, anchor);
        UpdateSideTabs();
    }
    bool shown = true;
    float half, rise, curve;
    void Layout(string value, float scale)
    {
        string digits = value.Replace(" ", "").Replace(",", "");
        if (!long.TryParse(digits, out long number)) number = 0;
        string s = CountFormat.Display(number, opt.ShowThousandsSeparator);
        float size = Mathf.Clamp(opt.FontSize, 10, 100);
        float icon = opt.ShowSettingsIcon ? Mathf.Clamp(opt.SettingsIconSize, 10, 90) : 0;
        float gap = Mathf.Max(0, opt.CharacterSpacing) + opt.OutlineWidth * 1.25f;
        float span = -gap;
        foreach (char c in s) span += widths[Index(c)] * size + gap;
        float extra = icon > 0 ? icon + gap + 6 : 0;
        scale = Mathf.Min(scale, Mathf.Min(220 * scale, Screen.width - 12) / (span + extra));
        half = (span + extra) * scale / 2 + opt.OutlineWidth * scale;
        rise = (Mathf.Max(size * .42f, icon * .5f) + opt.OutlineWidth + 3) * scale;
        curve = Mathf.Clamp(opt.CurveHeight, 0, span * .13f) * scale;
        float cursor = -span / 2;
        for (int i = 0; i < 16; i++)
        {
            if (i >= s.Length) { glyphs[i].Hide(); continue; }
            int id = Index(s[i]);
            float w = widths[id] * size;
            float u = (cursor + w / 2) * 2 / span;
            float angle = Mathf.Atan(-4 * curve * u / (span * scale)) * 57.29578f;
            glyphs[i].Show(id, (cursor + w / 2 - extra / 2) * scale, curve * (1 - u * u) - (size * scale * (id == 10 ? .32f : id == 12 ? .25f : id == 14 ? .08f : 0)), angle, size * scale);
            cursor += w + gap;
        }
        if (icon > 0) glyphs[16].Show(11, (span + extra - icon) * scale / 2, -3 * scale, 0, icon * scale);
        else glyphs[16].Hide();
    }
    static int Index(char c) => "0123456789,*.kmb".IndexOf(c);
    void PlaceMenu(Rect cat, float top, float bottom)
    {
        var root = (RectTransform)menu.transform;
        Rect bounds = new Rect();
        void Include(RectTransform t)
        {
            t.GetWorldCorners(corners);
            for (int i = 0; i < 4; i++)
            {
                bounds.min = Vector2.Min(bounds.min, corners[i]);
                bounds.max = Vector2.Max(bounds.max, corners[i]);
            }
        }
        root.GetWorldCorners(corners);
        bounds = Rect.MinMaxRect(corners[0].x, corners[0].y, corners[2].x, corners[2].y);
        // Center the panel itself. Allow side tabs to shift it only at an edge.
        float panelCenter = bounds.center.x;
        foreach (var t in tabs) if (t.gameObject.activeInHierarchy) Include(t);
        for (int i = 0; i < windows.childCount; i++)
        {
            var t = (RectTransform)windows.GetChild(i);
            if (t.gameObject.activeInHierarchy) Include(t);
        }
        float pad = Mathf.Max(0, opt.MenuScreenPadding) + 9;
        float above = Mathf.Max(cat.yMax, top) + opt.MenuGap;
        float below = Mathf.Min(cat.yMin, bottom) - opt.MenuGap;
        float room = Screen.height - pad - above;
        float y = room >= bounds.height || room >= below - pad ? above : below - bounds.height;
        float x = Mathf.Clamp(cat.center.x - (panelCenter - bounds.xMin), pad, Mathf.Max(pad, Screen.width - pad - bounds.width));
        y = Mathf.Clamp(y, pad, Mathf.Max(pad, Screen.height - pad - bounds.height));
        var delta = new Vector3(x - bounds.xMin, y - bounds.yMin, 0);
        if (delta.sqrMagnitude > .01f) root.position += delta;
    }
}
public class Options
{
    public bool Enabled = true;
    public string TextColor = "#FFFFFF", OutlineColor = "#000000";
    public float OutlineWidth = 3, FontSize = 32, CurveHeight = 12, CharacterSpacing = 3, CounterOffsetX = 0, CounterOffsetY = 5;
    public bool ShowThousandsSeparator = true, ShowSettingsIcon = true;
    public float SettingsIconSize = 28, SettingsIconOutlineWidth = 3;
    public bool TransparentBackground = true, FollowCatScale = true, SmartMenuPositioning = true;
    public float MenuScreenPadding = 12, MenuGap = 8;
    public bool AutoHide = false;
    public bool ControllerTaps = true;
    public bool HideDiscordActivity = true;
}
