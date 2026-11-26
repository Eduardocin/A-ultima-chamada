using UnityEngine;

namespace UltimaChamada.UI
{
    // UI04-SKIN / UI04-THEME: Aurora palette — plum/lavender (Before) transitioning to warm gold (After).
    public static class UiThemePalette
    {
        public static readonly Color PanelFill = new Color32(0x25, 0x1E, 0x31, 0xF1);
        public static readonly Color PromptFill = new Color32(0x1D, 0x19, 0x29, 0xF4);
        public static readonly Color OverlayDim = new Color(0.06f, 0.045f, 0.09f, 0.72f);

        public static readonly Color TextPrimary = new Color32(0xED, 0xE7, 0xF2, 0xFF);
        public static readonly Color TextSecondary = new Color32(0xBE, 0xAC, 0xC9, 0xFF);

        public static readonly Color BeforePanelBorder = new Color32(0x73, 0x5B, 0x86, 0xFF);
        public static readonly Color AfterPanelBorder = new Color32(0xA6, 0x84, 0x4E, 0xFF);

        public static readonly Color BeforeHighlightBorder = new Color32(0xA3, 0x7E, 0xB1, 0xFF);
        public static readonly Color AfterHighlightBorder = new Color32(0xE0, 0xB4, 0x5A, 0xFF);

        public static readonly Color BeforeAccent = new Color32(0xC7, 0xA0, 0xDC, 0xFF);
        public static readonly Color AfterAccent = new Color32(0xE0, 0xB4, 0x5A, 0xFF);

        public static Color PanelBorder(float afterWeight)
            => Color.Lerp(BeforePanelBorder, AfterPanelBorder, Mathf.Clamp01(afterWeight));

        public static Color HighlightBorder(float afterWeight)
            => Color.Lerp(BeforeHighlightBorder, AfterHighlightBorder, Mathf.Clamp01(afterWeight));

        public static Color Accent(float afterWeight)
            => Color.Lerp(BeforeAccent, AfterAccent, Mathf.Clamp01(afterWeight));
    }
}
