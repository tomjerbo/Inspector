using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object = UnityEngine.Object;

namespace Jerbo.Inspector {
    public class FindWorkWindow : EditorWindow {
        [MenuItem("Jerbo/Find Work")]
        static void open_window() {
            find_work_window         = GetWindow<FindWorkWindow>(WINDOW_TITLE, true);
            find_work_window.minSize = new Vector2(240, 360);
            find_work_window.Show();
        }

        const string WINDOW_TITLE = "Find Work";
        static FindWorkWindow find_work_window;
        static readonly List<Work_Object_Data> prefabs = new (64);
        static int work_types_to_display_flags;
        static int num_of_work_types_found;
        static int[] work_type_selection_state;
        static FindWork.Work_Type selected_work_type;

        bool is_dragging_scrollbar_with_mouse;
        Vector2 scroll_pos;
        Vector2 scroll_pos_target;

        struct Work_Object_Data {
            public FindWork work;
            public string details;
            public GameObject prefab_gob;
            public Texture2D prefab_icon;
            public Work_Object_Data(FindWork work, string details, GameObject prefab_gob, Texture2D prefab_icon) {
                this.work        = work;
                this.details     = details;
                this.prefab_gob  = prefab_gob;
                this.prefab_icon = prefab_icon;
            }
        }

        void OnEnable() {
            wantsLessLayoutEvents      = false;
            wantsMouseMove             = true;
            wantsMouseEnterLeaveWindow = true;
            find_assets();
        }

        static void find_assets() {
            prefabs.Clear();
            var prefab_guids = AssetDatabase.FindAssetGUIDs("", new[] { "Assets/" });
            foreach (GUID guid in prefab_guids) {
                var obj = AssetDatabase.LoadAssetByGUID<Object>(guid);
                if (obj != null && obj is GameObject gob) {
                    PrefabAssetType   prefab_type = PrefabUtility.GetPrefabAssetType(gob);
                    HashSet<FindWork> work_cmps   = new (6);
                    bool              skip        = false;

                    switch (prefab_type) {
                        case PrefabAssetType.Variant:
                        case PrefabAssetType.Model:
                            var comps = PrefabUtility.GetAddedComponents(gob);
                            foreach (AddedComponent comp in comps) {
                                if (comp.instanceComponent is FindWork work) {
                                    work_cmps.Add(work);
                                }
                            }

                        break;

                        case PrefabAssetType.Regular:
                            work_cmps.Add(gob.GetComponent<FindWork>());
                            var child_comp = gob.transform.root.GetComponentsInChildren<FindWork>();
                            foreach (FindWork work in child_comp) {
                                work_cmps.Add(work);
                            }

                        break;

                        default:
                            skip = true;
                        break;
                    }

                    if (skip) continue;


                    string   found_valid = null;
                    FindWork fw          = null;
                    foreach (FindWork work_cmp in work_cmps) {
                        if (work_cmp == null)
                            continue;

                        // prefabs.Add((gob.name, false));
                        var nearest_instance_root= PrefabUtility.GetPrefabAssetPathOfNearestInstanceRoot(work_cmp);
                        var nearest_instance_root_gob = AssetDatabase.LoadAssetAtPath<GameObject>(nearest_instance_root);
                        // var nearest_prefab_instance_root = PrefabUtility.GetNearestPrefabInstanceRoot(work_cmp);
                        // var outer_prefab_instance_root = PrefabUtility.GetOutermostPrefabInstanceRoot(work_cmp);
                        // var original_source_root = PrefabUtility.GetOriginalSourceRootWhereGameObjectIsAdded(work_cmp.gameObject);

                        bool near_root_same = obj == nearest_instance_root_gob;
                        // bool near_prefab_ist_same  = obj == nearest_prefab_instance_root;
                        // bool outer_prefab_ist_same = obj == outer_prefab_instance_root;
                        // bool org_source_root_same  = obj == original_source_root;


                        if (near_root_same) {
                            found_valid = work_cmp.name;
                            fw          = work_cmp;
                        }

                        // Debug.Log($"{prefab_type} - {work_cmp.gameObject.name}\n" +
                        //           $"nearest_instance_root {nearest_instance_root}\n" +
                        //           $"nearest_instance_root_gob {nearest_instance_root_gob}\n" + 
                        //           $"nearest_prefab_instance_root {nearest_prefab_instance_root}\n" + 
                        //           $"outer_prefab_instance_root {outer_prefab_instance_root}\n" + 
                        //           $"original_source_root {original_source_root}\n"
                        //           );
                    }

                    bool has_value = string.IsNullOrEmpty(found_valid) == false;
                    if (has_value) {
                        int    completed_work = 0;
                        foreach (FindWork.Work_Reference work_reference in fw.references) {
                            if (work_reference.work_status == FindWork.Work_Status.done) completed_work++;
                        }
                        
                        string detail = $"\"{gob.name}\" - {fw.work_type} ({completed_work} / {fw.references.Count})";
                        prefabs.Add(new Work_Object_Data(fw, detail, gob, AssetPreview.GetAssetPreview(gob)));
                    }

                    // prefabs.Add(obj);
                }
            }

            Debug.Log($"Added {prefabs.Count} prefabs");
        }

        void OnGUI() {
            const float LABEL_HEIGHT              = 62;
            const float BUTTON_HEIGHT             = 52;
            const float SCROLL_BAR_WIDTH          = 20;
            const float RECT_AUTO_SPACING         = 2;
            const float BUTTON_AND_SPACING_HEIGHT = BUTTON_HEIGHT + Draw.spacing;
            const char  TEXT_PADDING              = ' ';

            Draw.init_assets();

            Event input_event = Event.current;
            if (input_event.type != EventType.Repaint) {
                Repaint(); // always repaint, fuck it
            }
            
            Rect label_rect = EditorGUILayout.GetControlRect(false, LABEL_HEIGHT);
            GUI.Label(label_rect, WINDOW_TITLE, Draw.header);
            selected_work_type = (FindWork.Work_Type)EditorGUI.EnumPopup(label_rect,  selected_work_type, Draw.label_center_bottom);
            
            
            float scroll_view_height = position.height - LABEL_HEIGHT - Draw.spacing * 3;
            Rect  scroll_view_rect   = EditorGUILayout.GetControlRect(false, scroll_view_height);
            Rect button_rect = new () {
                height = BUTTON_HEIGHT,
                width  = scroll_view_rect.width - Draw.spacing * 2 - SCROLL_BAR_WIDTH + RECT_AUTO_SPACING * 2,
                x      = 0, // buttons will get relative position in scroll view
                y      = 0, // buttons will get relative position in scroll view
            };
            Rect scroll_bar_rect = new () {
                height = scroll_view_rect.height,
                width  = SCROLL_BAR_WIDTH - Draw.spacing,
                x      = scroll_view_rect.xMax - SCROLL_BAR_WIDTH + RECT_AUTO_SPACING,
                y      = scroll_view_rect.y,
            };
            

            
            scroll_pos.x = 0;
            Vector2 scroll_offset = new (0, 0);
            GUI.BeginClip(scroll_view_rect, scroll_offset - scroll_pos_target, Vector2.zero, false);
            int button_count       = prefabs.Count;
            int visible_work_items = 0;
            for (int idx = 0; idx < button_count; idx++) {
                Work_Object_Data work_object = prefabs[idx % prefabs.Count];
                if (work_object.work.work_type != selected_work_type) {
                    continue;
                }
                visible_work_items++;

                if (work_object.prefab_icon == null && AssetPreview.IsLoadingAssetPreview(work_object.prefab_gob.GetEntityId()) == false) {
                    work_object.prefab_icon      = AssetPreview.GetAssetPreview(work_object.prefab_gob);
                    prefabs[idx % prefabs.Count] = work_object;
                }

                int work_done  = 0;
                int work_total = work_object.work.references.Count;
                foreach (FindWork.Work_Reference work_ref in work_object.work.references) {
                    if (work_ref.work_status == FindWork.Work_Status.done) {
                        work_done++;
                    }
                }

                float  work_done_percentage = Mathf.InverseLerp(0, work_total, work_done);
                Color  work_done_color      = Color.Lerp(Draw.red, Draw.green, work_done_percentage);
                string work_color           = ColorUtility.ToHtmlStringRGB(work_done_color);
                
                work_object.details = $"<Color=#{work_color}>[{work_done}/{work_total}]</Color> - {work_object.prefab_gob.name}";
                GUIContent cont                = new ($"{TEXT_PADDING}{work_object.details}", work_object.prefab_icon);
                Rect[]     open_or_ping_button = button_rect.divide_horizontal_fixed_from_right(Draw.spacing, 56);

                if (GUI.Button(open_or_ping_button[0], cont, Draw.style_button)) {
                    AssetDatabase.OpenAsset(work_object.prefab_gob);
                }
                
                if (GUI.Button(open_or_ping_button[1], "Ping", Draw.style_button_centered)) {
                    EditorGUIUtility.PingObject(work_object.prefab_gob);
                }
                
                button_rect.y += BUTTON_AND_SPACING_HEIGHT;
            }

            GUI.EndClip();


            // Scroll pos
            const float SCROLL_SPEED      = 9f;
            const float SCROLL_LERP_SPEED = 1.2f;

            float scrollable_size = Math.Max(0, visible_work_items * BUTTON_AND_SPACING_HEIGHT - scroll_view_rect.height);
            if (input_event.isScrollWheel) {
                scroll_pos.y += input_event.delta.y * SCROLL_SPEED;
            }

            float mouse_pos_y           = input_event.mousePosition.y;
            bool  is_mouse_on_scrollbar = scroll_bar_rect.Contains(input_event.mousePosition);

            if (input_event.mouse_down(KeyCode.Mouse0) && is_mouse_on_scrollbar) {
                is_dragging_scrollbar_with_mouse = true;
            }
            else if (input_event.mouse_up(KeyCode.Mouse0) || input_event.mouse_leave_window()) {
                is_dragging_scrollbar_with_mouse = false;
            }

            scroll_pos.y        = Math.Clamp(scroll_pos.y, 0, scrollable_size);
            scroll_pos_target.y = Mathf.Lerp(scroll_pos_target.y, scroll_pos.y, Time.unscaledDeltaTime * SCROLL_LERP_SPEED);


            // Scroll bar
            float scroll_bar_height = scroll_bar_rect.height;
            float content_height    = visible_work_items * BUTTON_AND_SPACING_HEIGHT;

            float scroll_handle_height = scroll_bar_height * Mathf.InverseLerp(0, content_height, scroll_bar_height);
            float room_to_scroll       = Mathf.Max(content_height - scroll_bar_height, 0);

            if (is_dragging_scrollbar_with_mouse && input_event.is_input_event()) {
                float start    = scroll_bar_rect.y + scroll_handle_height * 0.5f;
                float end      = start + scroll_bar_height - scroll_handle_height;
                float inv_lerp = Mathf.InverseLerp(start, end, mouse_pos_y);
                scroll_pos.y = Mathf.Lerp(0, room_to_scroll, inv_lerp);
            }

            float scroll_handle_lerp = Mathf.InverseLerp(0, room_to_scroll, scroll_pos.y);
            float scroll_handle_pos  = Mathf.Lerp(0, scroll_bar_height - scroll_handle_height, Mathf.Clamp(scroll_handle_lerp, 0f, 1f));


            Rect scroll_bar_handle_rect = new (scroll_bar_rect) {
                height = scroll_handle_height - RECT_AUTO_SPACING,
                y      = scroll_bar_rect.y + scroll_handle_pos
            };
            
            
            Draw.rect(scroll_bar_rect,        Draw.grey_dark_bright * 0.6f);
            Draw.rect(scroll_bar_handle_rect, Draw.grey_dark_bright * (is_dragging_scrollbar_with_mouse ? 1.2f : 1.0f));
        }
    }
}