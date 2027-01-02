using System;
using System.Collections.Generic;
using Jerbo.DevConsole;
using UnityEditor;
using UnityEngine;
using static Jerbo.NodeEditor.NodeEditorElements;
using Object = UnityEngine.Object;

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
        const float START_DRAG_DISTANCE = 8f;
        const float CANVAS_ZOOM_MIN = 0.1f;
        const float CANVAS_ZOOM_MAX = 3.0f;
        const string WINDOW_BACKGROUND_TEXTURE = "Grid";

        static Texture2D tex_background_grid;
        static NodeEditorWindow node_editor_window;
        static Vector2 window_position;

        static float canvas_zoom_value = 1f;
        static float canvas_zoom_lerp = 1f;
        
        static readonly List<Drag> drag_targets = new ();
        static readonly Drag canvas_pos = new ("Canvas");
        static Vector2 drag_start_pos;
        static bool try_start_dragging;
        static bool is_dragging;
        static bool is_selecting_area;
        static Vector2 selection_box_start_pos;
        
        static uint undo_start_idx;
        static uint undo_active_end_idx;
        static uint undo_last_assigned_idx;
        const uint UNDO_LIMIT = 64;
        // static readonly UndoRedo[] undo_buffer = new UndoRedo[UNDO_LIMIT];
        
        
        static void undo_add(List<Object> before, List<Object> after) {
            undo_active_end_idx++;
            undo_last_assigned_idx = undo_active_end_idx;
            
            if (undo_active_end_idx - UNDO_LIMIT > undo_start_idx) {
                undo_start_idx++;
            }

            // undo_buffer[undo_active_end_idx % UNDO_LIMIT] = new UndoRedo() { before = before, after = after };
        }

        static void undo_save(string label, params Object[] targets) {
            Undo.RecordObjects(targets, label);
        }

        static void undo_redo() {
            Undo.PerformRedo();
        }
        
        static void undo_perform() {
            if (undo_last_assigned_idx < undo_start_idx) return;
            
            // Undo.RecordObjects(undo_buffer[undo_active_end_idx].after, "bajs");
            undo_active_end_idx--;
        }
        
        
        List<Node> nodes = new () {
            new ButtonNode() { pivot = new Drag("Node 1") { pos = new Vector2(-100, 0)} },
            new ButtonNode() { pivot = new Drag("Node 2") { pos = new Vector2(100, 0)} },
            // new ButtonNode() { pivot = new Drag("Node 3") { pos = new Vector2(40, 0)} },
            // new ButtonNode() { pivot = new Drag("Node 4") { pos = new Vector2(40, 0)} },
            // new ButtonNode() { pivot = new Drag("Node 5") { pos = new Vector2(40, 0)} },
        };
        
        void OnEnable() {
            load_assets();
            canvas_zoom_value = 1;
            canvas_zoom_lerp  = Mathf.InverseLerp(CANVAS_ZOOM_MIN, CANVAS_ZOOM_MAX, canvas_zoom_value);
            canvas_pos.pos    = position.size * 0.5f;
        }

        void OnGUI() {
            Draw.init_assets();
            draw_window_and_nodes();
            Repaint();
        }

        void load_assets() {
            tex_background_grid = Resources.Load<Texture2D>(WINDOW_BACKGROUND_TEXTURE);
        }
        
        void drag_focus_target(Drag target, bool multiple_selection) {
            if (drag_targets.Contains(target) == false) {
                if (multiple_selection == false) {
                    drag_targets.Clear();
                }
                
                drag_targets.Add(target);
            }
        }

        void select_node(Node node, bool selection_add, bool selection_remove) {
            if (node.is_selected) {
                if (selection_add || selection_remove) {
                    node.is_selected = false;
                }
                return;
            }
            if (selection_add == false) {
                for (int idx = 0; idx < nodes.Count; idx++) {
                    nodes[idx].is_selected = false;
                }
            }

            node.is_selected = true;
        }
        
        void process_inputs_before_nodes(Event e) {
            if (e.is_input_event() == false) return;
            
            if (e.mouse_held(KeyCode.Mouse0, false) == false || e.mouse_leave_window(false)) {
                try_start_dragging = false;
            }
            else if (try_start_dragging) {
                try_start_dragging = false;
                is_dragging        = true;
            }
            
            if (is_dragging && e.mouse_up(KeyCode.Mouse0)) {
                is_dragging = false;
            }
            
            if (is_selecting_area && (e.mouse_up(KeyCode.Mouse0) || e.mouse_leave_window(false))) { 
                is_selecting_area = false;
                select_nodes_in_box(selection_box_start_pos, e.mousePosition, e.shift, e.control);
            }
        }
        
        void process_inputs_after_nodes(Event e) {
            if (e.is_input_event() == false) return;
            
            if (e.mouse_scroll() != 0) {
                canvas_zoom_lerp = Mathf.Clamp01(canvas_zoom_lerp - e.delta.y * SCROLL_SPEED);
                canvas_zoom_value = Mathf.Lerp(CANVAS_ZOOM_MIN, CANVAS_ZOOM_MAX, canvas_zoom_lerp);
            }

            if (e.down(KeyCode.Space)) {
                canvas_zoom_value = 1;
                canvas_pos.pos = Vector2.zero;
            }

            if (is_dragging) {
                // for (int idx = 0; idx < drag_targets.Count; idx++) {
                //     drag_targets[idx].pos += e.delta;
                // }
                for (int idx = 0; idx < nodes.Count; idx++) {
                    if (nodes[idx].is_selected) nodes[idx].pivot.pos += e.delta;
                }
            }
            
            if (e.mouse_held(KeyCode.Mouse2)) {
                canvas_pos.pos += e.delta;
            }

            if (e.mouse_down(KeyCode.Mouse0)) {
                // drag_targets.Clear();
                try_start_dragging      = false;
                is_dragging             = false;
                is_selecting_area       = true;
                selection_box_start_pos = e.mousePosition;
            }

            if (e.down(KeyCode.Escape)) {
                for (int idx = 0; idx < nodes.Count; idx++) {
                    nodes[idx].is_selected = false;
                }
            }
            
            // Keyobard debug
            if (e.held(KeyCode.W)) canvas_pos.pos.y += 25;
            if (e.held(KeyCode.S)) canvas_pos.pos.y -= 25;
            if (e.held(KeyCode.D)) canvas_pos.pos.x -= 25;
            if (e.held(KeyCode.A)) canvas_pos.pos.x += 25;
            if (e.held(KeyCode.E)) canvas_zoom_lerp = Mathf.Clamp01(canvas_zoom_lerp - 1f * SCROLL_SPEED);
            if (e.held(KeyCode.Q)) canvas_zoom_lerp = Mathf.Clamp01(canvas_zoom_lerp + 1f * SCROLL_SPEED);
            canvas_zoom_value = Mathf.Lerp(CANVAS_ZOOM_MIN, CANVAS_ZOOM_MAX, canvas_zoom_lerp);
        }

        enum SelectionType {
            single,
            add,
            remove
        }
        
        void select_nodes_in_box(Vector2 start_pos, Vector2 end_pos, bool selection_add, bool selection_remove) {
            Rect          box_rect = new (start_pos, end_pos - start_pos);
            SelectionType selection_type;
            if (selection_add) {
                selection_type = SelectionType.add;
            }
            else if (selection_remove) {
                selection_type = SelectionType.remove;
            }
            else {
                selection_type = SelectionType.single;
            }
            
            for (int idx = 0; idx < nodes.Count; idx++) {
                bool overlaps = box_rect.Overlaps(nodes[idx].bg_rect, true);
                switch (selection_type) {
                    default: throw new ArgumentOutOfRangeException();
                    
                    case SelectionType.single:
                        nodes[idx].is_selected = overlaps;
                    break;

                    case SelectionType.add:
                        if (overlaps) {
                            nodes[idx].is_selected = true;
                        }
                    break;
                    
                    case SelectionType.remove:
                        if (overlaps) {
                            nodes[idx].is_selected = false;
                        }
                    break;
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
                width  = width / canvas_zoom_value,
                height = height / canvas_zoom_value,
                center = new Vector2(width / 2, height / 2 + TITLE_HEIGHT / canvas_zoom_value)
            };

            Matrix4x4 old_matrix = GUI.matrix;
            Matrix4x4 move       = Matrix4x4.Translate(window_half_size);
            Matrix4x4 scale      = Matrix4x4.Scale(new Vector3(canvas_zoom_value, canvas_zoom_value, 1f));
            Matrix4x4 inverse    = Matrix4x4.Inverse(move);
            GUI.matrix = move * scale * inverse;
            GUI.BeginClip(full_rect, canvas_pos.pos + window_half_size / canvas_zoom_value - window_half_size, Vector2.zero, false);
            
            
            process_inputs_before_nodes(input_event);
            draw_background_grid(full_rect, width, height);

            for (int idx = 0; idx < nodes.Count; idx++) {
                if (nodes[idx].rebuild_layout) {
                    // nodes[idx].rebuild_layout = false; // TODO implement this
                    update_node_layout(nodes[idx]);
                }
                draw_node(nodes[idx]);
            }

            bool    has_found_hover = false;
            Vector2 mouse_pos       = input_event.mousePosition;
            for (int node_idx = nodes.Count - 1; node_idx >= 0; node_idx--) {
                int move_to_end = 0;
                Node node = nodes[node_idx];
                for (int el_idx = 0; el_idx < node.elements.Count; el_idx++) {
                    NodeElement el = node.elements[el_idx];
                    move_to_end += process_input_element(node, el, input_event, mouse_pos, ref has_found_hover);
                }
                if (has_found_hover == false) {
                    if (node.bg_rect.Contains(mouse_pos)) {
                        has_found_hover = true;
                        if (input_event.mouse_down(KeyCode.Mouse0)) {
                            select_node(node, input_event.shift, input_event.control);
                            // drag_focus_target(node.pivot, input_event.control);
                            move_to_end++;
                        }
                    }
                }
                
                if (move_to_end > 0) {
                    Node n = nodes[node_idx];
                    nodes.RemoveAt(node_idx);
                    nodes.Add(n);
                }
            }


            if (is_selecting_area) {
                Draw.rect(new Rect(selection_box_start_pos, mouse_pos - selection_box_start_pos), Color.cyan * 0.4f);
            }
            
            process_inputs_after_nodes(input_event);
            GUI.EndClip();
            GUI.matrix = old_matrix;
            
            
            // Debug
            GUI.Box(new Rect(position.width / 2 - 100, 21,          240, 24), $"Zoom: {canvas_zoom_value}");
            GUI.Box(new Rect(position.width / 2 - 100, 21 + 26,     240, 24), $"scrollOffset: {canvas_pos.pos}");
            GUI.Box(new Rect(position.width / 2 - 100, 21 + 26 * 2, 240, 24), $"Mouse Pos: {input_event.mousePosition}");

            GUI.BeginGroup(position);
        }
        
        void draw_background_grid(Rect full_rect, float width, float height) {
            full_rect.center = new Vector2(width / 2, height / 2); // remove titlebar offset since clip sets new local space origin
            Rect texture_draw_rect = new Rect(full_rect);
            texture_draw_rect.position    -= canvas_pos.pos;
            
            // zoomed in
            float color_fade = Mathf.InverseLerp(0.8f, 0.6f, canvas_zoom_value);
            if (color_fade > 0) { 
                float   texture_sample_size   = GRID_TEXTURE_SIZE * 2.0f;
                Vector2 texture_sample_offset = new Vector2(-canvas_pos.x, canvas_pos.y) / texture_sample_size;
                Rect    texture_coords_small  = new Rect(texture_sample_offset - full_rect.center / canvas_zoom_value / texture_sample_size, full_rect.size / texture_sample_size);
                Draw.set_color(Color.white * (0.35f * color_fade));
                GUI.DrawTextureWithTexCoords(texture_draw_rect, tex_background_grid, texture_coords_small, true);
            }
            
            // base grid
            color_fade = 1.0f - (Mathf.InverseLerp(0.6f, 0.5f, canvas_zoom_value) + Mathf.InverseLerp(1.4f, 1.6f, canvas_zoom_value));
            if (color_fade > 0) { 
                float   texture_sample_size   = GRID_TEXTURE_SIZE * 1.0f;
                Vector2 texture_sample_offset = new Vector2(-canvas_pos.x, canvas_pos.y) / texture_sample_size;
                Rect    texture_coords_small  = new Rect(texture_sample_offset - full_rect.center / canvas_zoom_value / texture_sample_size, full_rect.size / texture_sample_size);
                Draw.set_color(Color.white * (0.35f * color_fade));
                GUI.DrawTextureWithTexCoords(texture_draw_rect, tex_background_grid, texture_coords_small, true);
            }
            
            // zoomed out
            color_fade = Mathf.InverseLerp(1.3f, 1.5f, canvas_zoom_value);
            if (color_fade > 0) { 
                float   texture_sample_size   = GRID_TEXTURE_SIZE * 0.5f;
                Vector2 texture_sample_offset = new Vector2(-canvas_pos.x, canvas_pos.y) / texture_sample_size;
                Rect    texture_coords_small  = new Rect(texture_sample_offset - full_rect.center / canvas_zoom_value / texture_sample_size, full_rect.size / texture_sample_size);
                    
                Draw.set_color(Color.white * (0.35f * color_fade));
                GUI.DrawTextureWithTexCoords(texture_draw_rect, tex_background_grid, texture_coords_small, true);
            }
           
            Draw.set_color(Color.white);
        }
        
        int process_input_element(Node node, NodeElement el, Event e, Vector2 mouse_pos, ref bool has_found_hover) {
            int update_node_array_pos = 0;
            
            switch (el) {
                default:              throw new ArgumentOutOfRangeException(nameof(el));
                case Spacing spacing: break;
                case HorizontalGroup group:
                {
                    foreach (NodeElement group_el in group.elements) {
                        update_node_array_pos += process_input_element(node, group_el, e, mouse_pos, ref has_found_hover);
                    }
                    break;
                }

                case Button button:
                    if (button.rect.Contains(mouse_pos)) {
                        if (has_found_hover == false) {
                            button.is_hovered = true;
                        }

                        if (e.mouse_down(KeyCode.Mouse0)) {
                            button.on_use?.Invoke();
                            update_node_array_pos++;
                        }
                    }

                break;

                case Header header:
                    if (header.rect.Contains(mouse_pos)) {
                        if (has_found_hover == false) {
                            header.is_hovered = true;
                        }

                        if (e.mouse_down(KeyCode.Mouse0)) {
                            // drag_focus_target(node.pivot, e.control);
                            select_node(node, e.shift, e.control);
                            update_node_array_pos++;
                            try_start_dragging = true;
                        }
                    }

                break;
            }

            return update_node_array_pos;
        }

        void update_node_layout(Node node) {
            Vector2     node_pos        = node.pivot.pos;
            Vector2     draw_pos        = node_pos;
            Vector2     node_size       = node.size;
            
            foreach (NodeElement el in node.elements) {
                node_size.x = Mathf.Max(node_size.x, el.size.x);
            }

            for (int idx = 0; idx < node.elements.Count; idx++) {
                draw_pos.y += update_element_layout(node_size, node.elements[idx], draw_pos);
                if (idx + 1 < node.elements.Count) {
                    draw_pos.y += ELEMENT_SPACING;
                }
            }

            node_size.x           += NODE_EDGE_PADDING * 2;
            node_size.y           =  (draw_pos.y + NODE_EDGE_PADDING * 2) - node_pos.y;
            node.bg_rect.position =  node_pos - Vector2.one * NODE_EDGE_PADDING;
            node.bg_rect.size     =  node_size;
        }

        float update_element_layout(Vector2 node_size, NodeElement el, Vector2 draw_pos) {
            float   advance_draw_height = 0;
            
            switch (el) {
                default: throw new ArgumentOutOfRangeException(nameof(el));

                case Spacing spacing:
                    advance_draw_height += spacing.size.y;
                break;
                
                case HorizontalGroup group:
                    int    num_elements = group.elements.Count;
                    Vector2[] hor_split  = Rect_Extensions.calc_split_even_horizontal(node_size.x, num_elements, ELEMENT_SPACING);
                    for (int idx = 0; idx < num_elements; idx++) {
                        Vector2 size = new (hor_split[idx].y, 0);
                        Vector2 pos  = new (draw_pos.x + hor_split[idx].x, draw_pos.y);
                        advance_draw_height = Mathf.Max(advance_draw_height, update_element_layout(size, group.elements[idx], pos));
                    }
                break;

                case Button button:
                    layout_element_button(node_size, button, draw_pos);
                    advance_draw_height = button.rect.height;
                break;

                case Header header:
                    layout_element_header(node_size, header, draw_pos);
                    advance_draw_height = header.rect.height;
                break;
            }

            return advance_draw_height;
        }
        
        void draw_node(Node node) {
            if (node.is_selected) {
                Draw.rect(node.bg_rect.extend(2), Color.deepSkyBlue * 0.6f);
            }
            Draw.rect(node.bg_rect, Color.gray2);

            for (int idx = 0; idx < node.elements.Count; idx++) {
                draw_element(node.elements[idx]);
            }
        }

        void draw_element(NodeElement el) {
            switch (el) {
                default:              throw new ArgumentOutOfRangeException(nameof(el));
                case Spacing:         break;
                
                case HorizontalGroup group:
                    for (int idx = 0; idx < group.elements.Count; idx++) {
                        NodeElement group_el = group.elements[idx];
                        draw_element(group_el);
                    }

                break;
                    
                case Button button:
                    draw_element_button(button);
                break;

                case Header header:
                    draw_element_header(header);
                break;
            }
        }

        void layout_element_button(Vector2 node_size, Button button, Vector2 draw_pos) {
            button.rect.position = draw_pos;
            button.rect.size     = button.size;
            
            if (button.size.x == 0) {
                button.rect.width = node_size.x;
            }
        }
        
        void draw_element_button(Button button) {
            Draw.rect(button.rect, button.is_hovered ? button.color * 1.2f : button.color);
            button.is_hovered =  false;
        }

        void layout_element_header(Vector2 node_size, Header header, Vector2 draw_pos) {
            header.rect.position = draw_pos;
            header.rect.size     = header.size;
            
            if (header.size.x == 0) {
                header.rect.width = node_size.x;
            }
        }
        
        void draw_element_header(Header header) {
            Draw.rect(header.rect, header.is_hovered ? header.color * 1.2f : header.color);
            Draw.set_color_content(Color.navajoWhite);
            Draw.text_label(header.rect, header.text);
            Draw.set_color_content(Color.white);
            
            header.is_hovered =  false;
        }
        
    }
    
    
}