using BongoCat.UiThemes;
using UnityEngine;
using UnityEngine.UI;
using System.Reflection;

public partial class MinimalUI
{
    HorizontalLayoutGroup footer, actions;
    LayoutElement actionSlot;
    RectTransform actionRow;
    RectTransform[] shortcuts;
    Vector2[] shortcutSizes;
    TextAnchor oldAlignment;
    float oldSpacing;
    FooterAction[] commands;

    // Copy theme roles, not sprites. Hover, press and theme changes then
    // follow the rest of the footer without replacing the game's buttons.
    sealed class FooterAction
    {
        static readonly string[] roles = {
            "_normalSprite", "_highlightedSprite", "_pressedSprite", "_selectedSprite",
            "_disabledSprite", "_iconDefaultColor", "_iconHoverColor", "_iconSelectedColor"
        };
        readonly RectTransform rect;
        readonly ThemedButton theme;
        readonly Image background;
        readonly Image.Type oldType;
        readonly Vector2 size;
        readonly object[] saved = new object[roles.Length];

        public FooterAction(RectTransform button)
        {
            rect = button;
            size = rect.sizeDelta;
            background = rect.GetComponent<Image>();
            oldType = background.type;
            theme = rect.GetComponent<ThemedButton>();
            for (int i = 0; i < roles.Length; i++) saved[i] = Role(i).GetValue(theme);
        }

        static FieldInfo Role(int i) => typeof(ThemedButton).GetField(roles[i],
            BindingFlags.Instance | BindingFlags.NonPublic);

        public void Apply(bool active, ThemedButton source)
        {
            rect.sizeDelta = active ? new Vector2(26, 26) : size;
            background.type = active ? Image.Type.Sliced : oldType;
            for (int i = 0; i < roles.Length; i++)
            {
                var role = Role(i);
                role.SetValue(theme, active ? role.GetValue(source) : saved[i]);
            }
            theme.Redraw();
        }
    }

    void BindFooter()
    {
        footer = panel.Find("FooterButtons").GetComponent<HorizontalLayoutGroup>();
        oldAlignment = footer.childAlignment;
        shortcuts = new RectTransform[footer.transform.childCount];
        shortcutSizes = new Vector2[shortcuts.Length];
        for (int i = 0; i < shortcuts.Length; i++)
        {
            shortcuts[i] = (RectTransform)footer.transform.GetChild(i);
            shortcutSizes[i] = shortcuts[i].sizeDelta;
        }
        actionRow = (RectTransform)categoryRow.Find("GameButtons");
        actions = actionRow.GetComponent<HorizontalLayoutGroup>();
        oldSpacing = actions.spacing;
        actionSlot = actionRow.gameObject.AddComponent<LayoutElement>();
        commands = new[] {
            new FooterAction((RectTransform)actionRow.Find("QuitButton")),
            new FooterAction((RectTransform)actionRow.Find("UpdateAndRestartButton"))
        };
    }

    void SetFooter(bool active)
    {
        footer.childAlignment = active ? TextAnchor.MiddleLeft : oldAlignment;
        for (int i = 0; i < shortcuts.Length; i++)
        {
            var size = shortcutSizes[i];
            shortcuts[i].sizeDelta = active ? new Vector2(size.x - 6, size.y) : size;
        }
        actionSlot.ignoreLayout = active;
        actionRow.SetParent(active ? footer.transform : categoryRow, false);
        if (!active) actionRow.SetSiblingIndex(0);
        actionRow.anchorMin = actionRow.anchorMax = active ? new Vector2(1, .5f) : new Vector2(0, 1);
        actionRow.sizeDelta = active ? new Vector2(58, 26) : new Vector2(100, 32);
        actionRow.anchoredPosition = active ? new Vector2(-29, -1) : new Vector2(50, -16);
        actions.spacing = active ? 6 : oldSpacing;
        var source = footer.transform.Find("DiscordBtn").GetComponent<ThemedButton>();
        foreach (var command in commands) command.Apply(active, source);
    }
}
