using System;
using Godot;

namespace HiddenWatts.Scripts.Ui;

public static class UiKit
{
    public static readonly Color Ink = new("243b32");
    public static readonly Color Muted = new("64746b");
    public static readonly Color Accent = new("287653");
    private static FontFile uiFont;
    public static FontFile UiFont
    {
        get
        {
            if (uiFont == null)
            {
                uiFont = GD.Load<FontFile>("res://assets/fonts/Inter/Inter.ttf");
                uiFont.MultichannelSignedDistanceField = false;
                uiFont.Oversampling = 3;
            }
            return uiFont;
        }
    }

    public static StyleBoxFlat Box(string color, int padding = 16)
    {
        return new StyleBoxFlat
        {
            BgColor = new Color(color),
            CornerRadiusTopLeft = 2,
            CornerRadiusTopRight = 2,
            CornerRadiusBottomLeft = 2,
            CornerRadiusBottomRight = 2,
            ContentMarginLeft = padding,
            ContentMarginRight = padding,
            ContentMarginTop = padding,
            ContentMarginBottom = padding
        };
    }

    public static Theme CreateTheme()
    {
        var theme = new Theme { DefaultFont = UiFont, DefaultFontSize = 16 };
        theme.SetFont("bold_font", "RichTextLabel", UiFont);
        theme.SetColor("font_color", "Label", Ink);
        theme.SetColor("default_color", "RichTextLabel", Ink);

        foreach (string type in new[] { "Button", "OptionButton" })
        {
            theme.SetStylebox("normal", type, Box("e9eee7", 12));
            theme.SetStylebox("hover", type, Box("dce7dc", 12));
            theme.SetStylebox("pressed", type, Box("c9ddcd", 12));
            theme.SetStylebox("disabled", type, Box("edf0e9", 12));
            var focus = Box("ffffff00", 0);
            focus.BorderColor = Accent;
            focus.SetBorderWidthAll(2);
            theme.SetStylebox("focus", type, focus);

            foreach (string state in new[] { "font_color", "font_hover_color", "font_focus_color", "font_pressed_color", "font_hover_pressed_color" })
            {
                theme.SetColor(state, type, Ink);
            }
            theme.SetColor("font_disabled_color", type, Muted);
        }
        theme.SetStylebox("panel", "PanelContainer", Box("f5f6ef", 24));
        theme.SetStylebox("panel", "PopupMenu", Box("f5f6ef", 12));
        theme.SetStylebox("hover", "PopupMenu", Box("dce7dc", 8));
        theme.SetColor("font_color", "PopupMenu", Ink);
        theme.SetColor("font_hover_color", "PopupMenu", Ink);
        theme.SetStylebox("normal", "LineEdit", Box("ffffff", 10));
        theme.SetColor("font_color", "LineEdit", Ink);
        theme.SetColor("caret_color", "LineEdit", Accent);
        theme.SetConstant("separation", "VBoxContainer", 14);
        theme.SetConstant("separation", "HBoxContainer", 12);
        var line = new StyleBoxLine { Color = new Color("dbe2d8"), Thickness = 1 };
        theme.SetStylebox("separator", "HSeparator", line);
        var track = Box("e3e9df", 0);
        var fill = Box("4e8d6e", 0);
        theme.SetStylebox("background", "ProgressBar", track);
        theme.SetStylebox("fill", "ProgressBar", fill);
        return theme;
    }

    public static T Fill<T>(T control) where T : Control
    {
        control.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        return control;
    }

    public static Label Text(string text, int size = 16, bool wrap = true)
    {
        var label = new Label { Text = text, MouseFilter = Control.MouseFilterEnum.Ignore };
        label.AddThemeFontOverride("font", UiFont);
        label.AddThemeFontSizeOverride("font_size", size);

        if (wrap)
        {
            label.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        }
        return label;
    }

    public static Label Caption(string text)
    {
        var label = Text(text, 13);
        label.AddThemeColorOverride("font_color", Muted);
        return label;
    }

    public static PanelContainer Card(Node content, string color = "ffffff", int padding = 18)
    {
        var panel = new PanelContainer { SizeFlagsHorizontal = Control.SizeFlags.ExpandFill };
        panel.AddThemeStyleboxOverride("panel", Box(color, padding));
        panel.AddChild(content);
        return panel;
    }

    public static Button Button(string text, Action pressed)
    {
        var button = new Button
        {
            Text = text,
            CustomMinimumSize = new Vector2(0, 42),
            AutowrapMode = TextServer.AutowrapMode.Off
        };
        button.Pressed += () =>
        {
            SoundEffects.Play(button, "Click");
            pressed();
        };
        return button;
    }

    public static Button Primary(string text, Action pressed)
    {
        Button button = Button(text, pressed);
        button.AddThemeStyleboxOverride("normal", Box("287653", 14));
        button.AddThemeStyleboxOverride("hover", Box("368864", 14));
        button.AddThemeStyleboxOverride("pressed", Box("1f5b40", 14));

        foreach (string state in new[] { "font_color", "font_hover_color", "font_focus_color", "font_pressed_color" })
        {
            button.AddThemeColorOverride(state, new Color("f6f9ee"));
        }
        return button;
    }
}
