using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
using Random = UnityEngine.Random;

namespace Jerbo.NodeEditor {
    public static class NodeEditorElements {
        
        public const float ELEMENT_SPACING   = 3F;
        public const float NODE_EDGE_PADDING = 2F;
        
        public class Drag {
            public Drag(string label) { this.label = label; }

            public string label;
            public Vector2 pos = Vector2.zero;
            public float x => pos.x;
            public float y => pos.y;
        }
    
        public class Connection {
            
        }
    
        public class Node {
            public Drag pivot;
            public Rect bg_rect;
            public Vector2 size = new (120, 0);
            public List<NodeElement> elements = new ();
            public bool rebuild_layout = true;
            public bool is_selected;

            public void rebuild() {
                rebuild_layout = true;
            }
        }
        
        public class ButtonNode : Node {
            Header head;
            public ButtonNode() {
                pivot = new ("im alive");
                elements.AddRange(new List<NodeElement> {
                    new Header  { text = "Event" },
                    new Spacing { size = new Vector2(0, 12) },
                    new Button  { text = "Trigger Event", on_use = on_pressed },
                    new HorizontalGroup { elements = new List<NodeElement>() {
                        new Button  { text = "Trigger Event", on_use = on_pressed},
                        new Button  { text = "Trigger Event", on_use = on_pressed},
                    }},
                });
                head = elements[0] as Header;
            }
            
            void on_pressed() {
                head.color = Random.ColorHSV();
            }
        }

        public class NodeElement {
            public bool is_hovered;
            public Vector2 size = new Vector2(0, 32);
        }
        public class Spacing : NodeElement { }

        public class HorizontalGroup : NodeElement {
            public List<NodeElement> elements = new();
            
        }
        public class Header : NodeElement {
            public Header() {
                rect = new Rect(default, size);
            }
            public string text;
            public Color color = Color.white;
            public Rect rect;
        }
        
        public class Button : NodeElement {
            public string text;
            public Action on_use;
            public Color color = Color.gray6;
            public Rect rect;
        }
    }
}