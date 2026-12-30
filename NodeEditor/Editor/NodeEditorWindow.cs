using System;
using UnityEditor;
using UnityEngine;

namespace Jerbo.NodeEditor {
    public class NodeEditorWindow : EditorWindow {
        [MenuItem("Jerbo/Open Node Editor")]
        static void open_node_editor_window() {
            node_editor_window                            = GetWindow<NodeEditorWindow>(false, "Node Editor", true);
            node_editor_window.minSize                    = new Vector2(600, 400);
            node_editor_window.wantsLessLayoutEvents      = false;
            node_editor_window.wantsMouseMove             = true;
            node_editor_window.wantsMouseEnterLeaveWindow = true;
        }

        const float SCROLL_SPEED = 5.35f;
        const float MIN_SCALE = 0.2f;
        const float MAX_SCALE = 5f;
        const string WINDOW_BACKGROUND_TEXTURE = "Grid";

        static NodeEditorWindow node_editor_window;
        static Vector2 window_position;

        float zoom = 1f;
        Vector2 scroll_offset;

        void OnGUI() {
            Repaint();
            handle_inputs();
            window_calced_matrix();
        }


        void handle_inputs() {
            Event e = Event.current;
            // if (e.isScrollWheel) {
            //     zoom = Mathf.Clamp(zoom + e.delta.y * 0.2f, 0.1f, 10f);
            //     e.Use();
            // }

            if (e.isScrollWheel) {
                zoom = Mathf.Clamp(zoom + e.delta.y * 0.2f, MIN_SCALE, MAX_SCALE);
            }

            if (e.keyCode == KeyCode.Space) {
                zoom          = 1;
                scroll_offset = Vector2.zero;
                e.Use();
            }

            if (e.button == 0) {
                scroll_offset += e.delta / zoom * 0.5f;
            }

            switch (e.keyCode) {
                case KeyCode.DownArrow:
                    scroll_offset += Vector2.down * SCROLL_SPEED;
                break;
                case KeyCode.UpArrow:
                    scroll_offset += Vector2.up * SCROLL_SPEED;
                break;
                case KeyCode.RightArrow:
                    scroll_offset += Vector2.right * SCROLL_SPEED;
                break;
                case KeyCode.LeftArrow:
                    scroll_offset += Vector2.left * SCROLL_SPEED;
                break;
            }
        }


        void window_calced_matrix() {
            GUI.EndGroup();

            const float TITLE_HEIGHT     = 26;
            const float TEXTURE_SIZE     = 64f;
            float       width            = position.width;
            float       height           = position.height;
            Vector2     window_half_size = new Vector2(width, height) * 0.5f;


            Matrix4x4 old_matrix = GUI.matrix;
            Matrix4x4 move       = Matrix4x4.Translate(window_half_size);
            Matrix4x4 scale      = Matrix4x4.Scale(new Vector3(zoom, zoom, 1f));
            Matrix4x4 inverse    = Matrix4x4.Inverse(move);
            GUI.matrix = move * scale * inverse;


            Rect full_rect = new (0, 0, width / zoom, height / zoom);
            full_rect.center = new Vector2(width / 2, height / 2 + TITLE_HEIGHT / zoom);
            GUI.BeginClip(full_rect, scroll_offset + window_half_size / zoom - window_half_size, Vector2.zero, false);



            Texture2D background_texture = Resources.Load<Texture2D>(WINDOW_BACKGROUND_TEXTURE);
            full_rect.center = new Vector2(width / 2, height / 2); // remove titlebar offset since clip sets new local space origin
            Rect texture_draw_rect = new Rect(full_rect);
            texture_draw_rect.position    -= scroll_offset;

            { // zoomed in
                float   color_fade            = Mathf.InverseLerp(0.8f, 0.6f, zoom);
                float   texture_sample_size   = TEXTURE_SIZE * 2.0f;
                Vector2 texture_sample_offset = new Vector2(-scroll_offset.x, scroll_offset.y) / texture_sample_size;
                Rect    texture_coords_small  = new Rect(texture_sample_offset - full_rect.center / zoom / texture_sample_size, full_rect.size / texture_sample_size);
                GUI.color = Color.white * (0.35f * color_fade);
                GUI.DrawTextureWithTexCoords(texture_draw_rect, background_texture, texture_coords_small, true);
            }
            
            { // base grid
                float   color_fade            = 1.0f - (Mathf.InverseLerp(0.6f, 0.5f, zoom) + Mathf.InverseLerp(1.4f, 1.6f, zoom));
                float   texture_sample_size   = TEXTURE_SIZE * 1.0f;
                Vector2 texture_sample_offset = new Vector2(-scroll_offset.x, scroll_offset.y) / texture_sample_size;
                Rect    texture_coords_small  = new Rect(texture_sample_offset - full_rect.center / zoom / texture_sample_size, full_rect.size / texture_sample_size);
                GUI.color = Color.white * (0.35f * color_fade);
                GUI.DrawTextureWithTexCoords(texture_draw_rect, background_texture, texture_coords_small, true);
            }
           
            { // zoomed out
                float   color_fade            = Mathf.InverseLerp(1.3f, 1.5f, zoom);
                float   texture_sample_size   = TEXTURE_SIZE * 0.5f;
                Vector2 texture_sample_offset = new Vector2(-scroll_offset.x, scroll_offset.y) / texture_sample_size;
                Rect    texture_coords_small  = new Rect(texture_sample_offset - full_rect.center / zoom / texture_sample_size, full_rect.size / texture_sample_size);
                GUI.color = Color.white * (0.35f * color_fade);
                GUI.DrawTextureWithTexCoords(texture_draw_rect, background_texture, texture_coords_small, true);
            }
           
            GUI.color = Color.white;

            


            // debug corners
            EditorGUI.DrawRect(new Rect(0,           0,            100, 200), Color.coral);
            EditorGUI.DrawRect(new Rect(width - 100, height - 200, 100, 200), Color.deepSkyBlue);
            EditorGUI.DrawRect(new Rect(0,           height - 200, 100, 200), Color.pink);
            EditorGUI.DrawRect(new Rect(width - 100, 0,            100, 200), Color.mediumSeaGreen);

            GUI.EndClip();


            GUI.matrix = old_matrix;
            Event e = Event.current;
            GUI.Box(new Rect(position.width / 2 - 100, 21,          200, 24), $"Zoom: {zoom}");
            GUI.Box(new Rect(position.width / 2 - 100, 21 + 26,     200, 24), $"scrollOffset: {scroll_offset}");
            GUI.Box(new Rect(position.width / 2 - 100, 21 + 26 * 2, 200, 24), $"Mouse Pos: {e.mousePosition}");

            GUI.BeginGroup(position);
        }
    }
}