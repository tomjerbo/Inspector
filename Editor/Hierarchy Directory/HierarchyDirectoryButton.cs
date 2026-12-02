using UnityEditor;
using UnityEngine;

namespace Jerbo
{
    [InitializeOnLoad]
    public static class HierarchyDirectoryButton
    {
        static GameObject directory;
        static GameObject lastProcessedObject;

        static Texture icon;
        static Texture fenceIcon;
        static GUIStyle emptyStyle;
        static Color iconColorHighlight = new Color32(127, 177, 249, 255);
        static Color iconColorNormal = new Color32(104,104,104,255);
        static Color iconColorHover = new Color32(179,179,179,255);
        static Color iconColorSelected = new Color32(238,238,239,255);
        
        const float BUTTON_WIDTH = 14;
        const float BUTTON_HEIGHT = 12;
        const float UNITY_INSPECTOR_ICON_WIDTH = 15;
        
        static HierarchyDirectoryButton() {
            EditorApplication.hierarchyWindowItemOnGUI += OnDrawHierarchyItem;
            EditorApplication.hierarchyChanged += OnHierarchyChanged;

            emptyStyle = new GUIStyle();
            Debug.Log("Hierarchy Directory Initialized");
        }
        
        static void OnDrawHierarchyItem(int instanceid, Rect selectionrect) {
            Object currentObject = EditorUtility.InstanceIDToObject(instanceid);
            if (currentObject == null) return;
            if (icon == null) {
                icon = Resources.Load<Texture>("Directory Icon");
            }
            
            selectionrect.x = 0;
            selectionrect.width = EditorGUIUtility.currentViewWidth;
            
            Vector2 mousePos = Event.current.mousePosition;
            bool isDirectoryObject = directory == currentObject;
            if (selectionrect.Contains(mousePos) == false && isDirectoryObject == false) return;

            
            Rect iconRect = new (
                new Vector2(UNITY_INSPECTOR_ICON_WIDTH * 2f + 3, selectionrect.y + 2),
                new Vector2(BUTTON_WIDTH, BUTTON_HEIGHT));
            

            bool isHovering = iconRect.Contains(mousePos);
            bool isSelected = Selection.activeGameObject == currentObject;
            if (isDirectoryObject) {
                GUI.color = isSelected ? iconColorSelected : iconColorHighlight;
            }
            else if (isHovering) {
                GUI.color = iconColorHover;
            }
            else {
                GUI.color = iconColorNormal;
            }
            GUI.DrawTexture(iconRect, icon);
            
            if (GUI.Button(iconRect, "", emptyStyle)) {
                if (directory == currentObject) {
                    directory = null;
                }
                else {
                    directory = currentObject as GameObject;
                }
            }
            GUI.color = Color.white;
        }


        static void OnHierarchyChanged() {
            if (directory == null) return;

            GameObject newObject = Selection.activeGameObject;
            if (newObject == null || newObject == lastProcessedObject || IsUnderContainer(newObject)) return;

            if (ShouldMoveToContainer(newObject))
            {
                lastProcessedObject = newObject;
                Undo.RecordObject(newObject, "Re-parent object");
                newObject.transform.SetParent(directory.transform);
                Debug.Log($"Moved {newObject.name} to working directory! -> ({directory.name})");
                EditorGUIUtility.PingObject(newObject);
            }
        }

        static bool ShouldMoveToContainer(GameObject obj) {
            return obj.scene.IsValid() && IsUnderContainer(obj) == false && obj != directory;
        }

        static bool IsUnderContainer(GameObject obj) {
            Transform parent = obj.transform.parent;
            while (parent != null)
            {
                if (parent == directory.transform)
                    return true;
                parent = parent.parent;
            }
            return false;
        }
    }
}
