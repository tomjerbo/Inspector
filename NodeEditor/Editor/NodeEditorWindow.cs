using System.Collections.Generic;
using Jerbo.DevConsole;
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

        const float GRID_TEXTURE_SIZE = 32f;
        const float SCROLL_SPEED = 0.02f;
        const float MIN_SCALE = 0.1f;
        const float MAX_SCALE = 5.0f;
        const string WINDOW_BACKGROUND_TEXTURE = "Grid";

        static Texture2D tex_background_grid;
        static NodeEditorWindow node_editor_window;
        static Vector2 window_position;

        float zoom = 1f;
        Drag canvas_pos = new ("Canvas");
        Drag drag_target;
        Drag[] rects;

        class Drag {
            public Drag(string label) { this.label = label; }

            public string label;
            public Vector2 pos = Vector2.zero;
            public float x => pos.x;
            public float y => pos.y;
        }

        class Node {
            public Drag node_pos;
            public Vector2 size = new (60, 120);
            public Color col;
            public Rect body;
            public Rect header;
            public bool is_hovered;
        }

        List<Node> nodes = new () {
            new Node { node_pos = new Drag("Node 1"){ pos = Vector2.one * 200}, col = Color.deepSkyBlue},
            new Node { node_pos = new Drag("Node 2"){ pos = Vector2.one * 400}, col = Color.indianRed},
            new Node { node_pos = new Drag("Node 3"){ pos = Vector2.one * 600}, col = Color.yellowGreen},
            new Node { node_pos = new Drag("Node 4"){ pos = Vector2.one * 800}, col = Color.softYellow},
        };
        
        void OnEnable() {
            load_assets();
        }

        void OnGUI() {
            Draw.init_assets();
            draw_window_and_nodes();
            Repaint();
        }

        void load_assets() {
            tex_background_grid = Resources.Load<Texture2D>(WINDOW_BACKGROUND_TEXTURE);
        }
        
        bool select_drag(Drag target) {
            if (drag_target == null) {
                drag_target = target;
                return true;
            }

            return false;
        }
        
        void process_inputs_after_nodes() {
            Event e = Event.current;
            if (e.is_input_event() == false) return;
            
            if (e.mouse_scroll() != 0) {
                zoom = Mathf.Clamp(zoom - e.delta.y * SCROLL_SPEED, MIN_SCALE, MAX_SCALE);
            }

            if (e.down(KeyCode.Space)) {
                zoom           = 1;
                canvas_pos.pos = Vector2.zero;
            }

            if (drag_target != null) {
                drag_target.pos += e.delta;
            }
            if (e.mouse_down(KeyCode.Mouse0)) {
                select_drag(canvas_pos);
            }
        }

        void process_inputs_before_nodes() {
            Event e = Event.current;
            if (e.is_input_event() == false) return;
            
            if (drag_target != null) {
                if (e.mouse_up(KeyCode.Mouse0) || e.mouse_leave_window()) {
                    drag_target = null;
                }
            }
        }

        void draw_window_and_nodes() {
            Draw.reset_frame_variables();
            GUI.EndGroup();
            const float TITLE_HEIGHT     = 26;
            Event       input_event      = Event.current;
            float       width            = position.width;
            float       height           = position.height;
            Vector2     window_half_size = new Vector2(width, height) * 0.5f;
            Rect full_rect = new () {
                width  = width / zoom,
                height = height / zoom,
                center = new Vector2(width / 2, height / 2 + TITLE_HEIGHT / zoom)
            };

            Matrix4x4 old_matrix = GUI.matrix;
            Matrix4x4 move       = Matrix4x4.Translate(window_half_size);
            Matrix4x4 scale      = Matrix4x4.Scale(new Vector3(zoom, zoom, 1f));
            Matrix4x4 inverse    = Matrix4x4.Inverse(move);
            GUI.matrix = move * scale * inverse;
            GUI.BeginClip(full_rect, canvas_pos.pos + window_half_size / zoom - window_half_size, Vector2.zero, false);
            
            
            process_inputs_before_nodes();
            
            draw_background_grid(full_rect, width, height);

            for (int idx = 0; idx < nodes.Count; idx++) {
                draw_node(nodes[idx]);
            }

            bool has_found_hover = false;
            for (int idx = nodes.Count - 1; idx >= 0; idx--) {
                bool move_to_end = process_input_node(nodes[idx], input_event, ref has_found_hover);
                if (move_to_end) {
                    Node n = nodes[idx];
                    nodes.RemoveAt(idx);
                    nodes.Add(n);
                }
            }
            
            process_inputs_after_nodes();
            
            GUI.EndClip();
            GUI.matrix = old_matrix;
            
            GUI.Box(new Rect(position.width / 2 - 100, 21,          240, 24), $"Zoom: {zoom}");
            GUI.Box(new Rect(position.width / 2 - 100, 21 + 26,     240, 24), $"scrollOffset: {canvas_pos.pos}");
            GUI.Box(new Rect(position.width / 2 - 100, 21 + 26 * 2, 240, 24), $"Mouse Pos: {input_event.mousePosition}");
            GUI.Box(new Rect(position.width / 2 - 100, 21 + 26 * 3, 240, 24), $"{drag_target?.label} {drag_target?.pos}");

            GUI.BeginGroup(position);
        }
        
        void draw_background_grid(Rect full_rect, float width, float height) {
            full_rect.center = new Vector2(width / 2, height / 2); // remove titlebar offset since clip sets new local space origin
            Rect texture_draw_rect = new Rect(full_rect);
            texture_draw_rect.position    -= canvas_pos.pos;
            
            // zoomed in
            float color_fade = Mathf.InverseLerp(0.8f, 0.6f, zoom);
            if (color_fade > 0) { 
                float   texture_sample_size   = GRID_TEXTURE_SIZE * 2.0f;
                Vector2 texture_sample_offset = new Vector2(-canvas_pos.x, canvas_pos.y) / texture_sample_size;
                Rect    texture_coords_small  = new Rect(texture_sample_offset - full_rect.center / zoom / texture_sample_size, full_rect.size / texture_sample_size);
                Draw.set_color(Color.white * (0.35f * color_fade));
                GUI.DrawTextureWithTexCoords(texture_draw_rect, tex_background_grid, texture_coords_small, true);
            }
            
            // base grid
            color_fade = 1.0f - (Mathf.InverseLerp(0.6f, 0.5f, zoom) + Mathf.InverseLerp(1.4f, 1.6f, zoom));
            if (color_fade > 0) { 
                float   texture_sample_size   = GRID_TEXTURE_SIZE * 1.0f;
                Vector2 texture_sample_offset = new Vector2(-canvas_pos.x, canvas_pos.y) / texture_sample_size;
                Rect    texture_coords_small  = new Rect(texture_sample_offset - full_rect.center / zoom / texture_sample_size, full_rect.size / texture_sample_size);
                Draw.set_color(Color.white * (0.35f * color_fade));
                GUI.DrawTextureWithTexCoords(texture_draw_rect, tex_background_grid, texture_coords_small, true);
            }
            
            // zoomed out
            color_fade = Mathf.InverseLerp(1.3f, 1.5f, zoom);
            if (color_fade > 0) { 
                float   texture_sample_size   = GRID_TEXTURE_SIZE * 0.5f;
                Vector2 texture_sample_offset = new Vector2(-canvas_pos.x, canvas_pos.y) / texture_sample_size;
                Rect    texture_coords_small  = new Rect(texture_sample_offset - full_rect.center / zoom / texture_sample_size, full_rect.size / texture_sample_size);
                    
                Draw.set_color(Color.white * (0.35f * color_fade));
                GUI.DrawTextureWithTexCoords(texture_draw_rect, tex_background_grid, texture_coords_small, true);
            }
           
            Draw.set_color(Color.white);
        }
        
        void draw_node(Node node) {
            node.body = new Rect(node.node_pos.pos, node.size);

            Color col = node.col * (node.is_hovered ? 1.0f : 0.8f);
            Draw.rect(node.body, col);
            
            node.is_hovered = false;
        }
        
        bool process_input_node(Node node, Event e, ref bool has_found_hover) {
            bool update_node_array_pos = false;
            if (node.body.Contains(e.mousePosition)) {
                if (e.mouse_down(KeyCode.Mouse0) && select_drag(node.node_pos)) {
                    update_node_array_pos = true;
                }

                if (has_found_hover == false) {
                    node.is_hovered = true;
                    has_found_hover = true;
                }
            }
            
            return update_node_array_pos;
        }
    }
}