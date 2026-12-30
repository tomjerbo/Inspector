using UnityEditor;
using UnityEngine;

public static class Draw {
    
    
    static bool has_loaded_assets;
    static Color gui_color = Color.white;
    static Color gui_color_bg = Color.white;
    static Color gui_color_content = Color.white;

    public static void init_assets() {
        if (has_loaded_assets) {
            return;
        }

        has_loaded_assets = true;

        draw_skin = Resources.Load<GUISkin>("Inspector Style");
    }

    public static void reset_frame_variables() {
        gui_color         = Color.white;
        gui_color_bg      = Color.white;
        gui_color_content = Color.white;
    }


    public static GUISkin draw_skin;
    public static GUIStyle style_button => draw_skin.customStyles[0];
    public static GUIStyle style_button_centered => draw_skin.customStyles[1];

    public const float spacing = 3;
    public const float color_tint_adjustment = 2.0f;

    public static readonly Color red = new Color(222 / 255f,    96 / 255f,  96 / 255f);
    public static readonly Color green = new Color(144f / 255f, 194 / 255f, 104f / 255f);

    public static readonly Color blue_bright = new Color(104f / 255f, 154 / 255f, 194f / 255f) * color_tint_adjustment;
    public static readonly Color green_bright = green * color_tint_adjustment;
    public static readonly Color grey_bright = new Color(96 / 255f,      96 / 255f, 96 / 255f) * color_tint_adjustment;
    public static readonly Color grey_dark_bright = new Color(36 / 255f, 36 / 255f, 36 / 255f) * color_tint_adjustment;


    public static readonly GUIContent empty_content = GUIContent.none;
    public static readonly GUIStyle empty_style = new ();


    // --- Label ---
    public static readonly GUIStyle label = new (EditorStyles.label) {
        fontStyle     = FontStyle.Bold,
        fontSize      = 14,
        contentOffset = new Vector2(0, -1),
    };

    public static readonly GUIStyle label_center = new (label) {
        alignment = TextAnchor.MiddleCenter,
    };

    public static readonly GUIStyle label_center_bottom = new (label) {
        alignment = TextAnchor.LowerCenter,
    };

    public static readonly GUIStyle label_center_thin = new (label_center) {
        fontStyle     = FontStyle.Normal,
        fontSize      = 13,
        contentOffset = Vector2.zero,
    };

    public static readonly GUIStyle label_left = new (label) {
        alignment     = TextAnchor.MiddleLeft,
        imagePosition = ImagePosition.ImageLeft
    };

    public static readonly GUIStyle label_right = new (label) {
        alignment = TextAnchor.MiddleRight,
    };


    // --- Header ---  
    public static readonly GUIStyle header = new (label) {
        alignment     = TextAnchor.MiddleCenter,
        fontSize      = 28,
        contentOffset = new Vector2(0, -1),
    };

    public static readonly GUIStyle header_left = new (header) {
        alignment = TextAnchor.MiddleLeft,
    };

    public static readonly GUIStyle header_right = new (header) {
        alignment = TextAnchor.MiddleRight,
    };


    // --- Button ---
    public static readonly GUIStyle button = new (GUI.skin.button) {
        fontStyle     = FontStyle.Bold,
        fontSize      = 14,
        contentOffset = new Vector2(0, -1),
    };

    public static readonly GUIStyle button_right = new (button) {
        alignment = TextAnchor.MiddleRight,
    };

    public static readonly GUIStyle button_left = new (button) {
        alignment = TextAnchor.MiddleLeft,
    };


    // -- Popup ---
    public static readonly GUIStyle popup_center = new (EditorStyles.popup) {
        alignment     = TextAnchor.MiddleCenter,
        fontSize      = 14,
        contentOffset = new Vector2(0, -1),
        fixedHeight   = 0,
        stretchHeight = true,
    };
    
    public static void rect(Rect rect, Color color, bool highlight_on_hover = false) {
        if (rect.Contains(Event.current.mousePosition)) {
            if (highlight_on_hover) {
                color *= 1.2f;
            }
        }

        EditorGUI.DrawRect(rect, color);
    }
    
    public static void text_label(Rect rect, string text) {
        EditorGUI.LabelField(rect, text, label_center);
    }
    
    public static void set_color(Color col) {
        if (gui_color != col) {
            gui_color = col;
            GUI.color = col;
        }
    }

    public static void set_color_bg(Color col) {
        if (gui_color_bg != col) {
            gui_color_bg = col;
            GUI.color    = col;
        }
    }

    public static void set_color_content(Color col) {
        if (gui_color_content != col) {
            gui_color_content = col;
            GUI.color         = col;
        }
    }

}