using System;
using UnityEditor;
using UnityEngine;

[CustomPropertyDrawer(typeof(ToEnum))]
public class ScriptableObjectToEnumDrawer : PropertyDrawer
{
    const string SEARCH_FILTER = "t:";
    ScriptableObject[] scriptableObjects;
    string[] scriptableObjectNames;
    int selectedIndex = -1;
    bool hasFoundReferences;
    DateTime lastUpdate;
    const float UPDATE_INTERVAL = 5f;
    
    public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
    {
        if (hasFoundReferences == false)
        {
            hasFoundReferences = FindAllRegionAssets(property);
            EditorGUI.PropertyField(position, property, label);
            return;
        }

        float propertyHeight = base.GetPropertyHeight(property, label);
        float labelWidth = EditorGUIUtility.labelWidth;
        float fieldWidth = position.width - (labelWidth + EditorGUIUtility.standardVerticalSpacing);
        
        Rect labelRect = new Rect(position.position, new Vector2(labelWidth, propertyHeight));
        EditorGUI.LabelField(labelRect, label);
        Rect popupRect = new Rect(new Vector2(labelRect.xMax + EditorGUIUtility.standardVerticalSpacing, position.y), new Vector2(fieldWidth, propertyHeight));
        int outIndex = EditorGUI.Popup(popupRect, selectedIndex, scriptableObjectNames);
        
        if (outIndex != selectedIndex)
        {
            selectedIndex = outIndex;
            property.objectReferenceValue = scriptableObjects[selectedIndex];
            property.serializedObject.ApplyModifiedProperties();
        }
    }

    bool FindAllRegionAssets(SerializedProperty property)
    {
        if (lastUpdate > DateTime.Now) return false;
        lastUpdate = DateTime.Now;
        lastUpdate = lastUpdate.AddSeconds(UPDATE_INTERVAL);
        
        string typeName = fieldInfo.FieldType.Name;
        string[] guids = AssetDatabase.FindAssets(SEARCH_FILTER + typeName);
        
        if (guids.Length <= 0) return false;
        
        ScriptableObject assignedObject = property.objectReferenceValue as ScriptableObject;
        scriptableObjects = new ScriptableObject[guids.Length];
        scriptableObjectNames = new string[guids.Length];
        selectedIndex = -1;

        for (int i = 0; i < guids.Length; i++)
        {
            string path = AssetDatabase.GUIDToAssetPath(guids[i]);
            scriptableObjects[i] = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
            scriptableObjectNames[i] = scriptableObjects[i].name;
            if (assignedObject == scriptableObjects[i]) { selectedIndex = i; }
        }
        
        if (selectedIndex == -1)
        {
            selectedIndex = 0;
            property.objectReferenceValue = scriptableObjects[selectedIndex];
            property.serializedObject.ApplyModifiedProperties();
            
            Debug.Log($"<color=cyan><i>{nameof(ToEnum)}</i></color> Applied Default Value To <b>{fieldInfo.DeclaringType}</b>: " +
                      $"<color=yellow>'{scriptableObjects[selectedIndex].name}'</color>" +
                      $" -> <color=yellow>'{property.name}'</color>!", property.serializedObject.targetObject);
        }

        return true;
    }
}