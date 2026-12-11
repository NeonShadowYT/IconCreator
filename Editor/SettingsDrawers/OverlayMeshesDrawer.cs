using UnityEditor;
using UnityEngine;

namespace NeonImperium.IconsCreation.SettingsDrawers
{
    public static class OverlayMeshesDrawer
    {
        public static void Draw(ref bool show, SerializedProperty overlaysProperty,
            EditorStyleManager styleManager, Color headerColor)
        {
            if (overlaysProperty == null) return;

            EditorGUILayout.BeginVertical("box");
            string colorHex = ColorUtility.ToHtmlStringRGB(headerColor);
            show = EditorGUILayout.Foldout(show,
                $"🧩 <color=#{colorHex}>Дополнительные меши</color>",
                styleManager?.FoldoutStyle ?? EditorStyles.foldout);

            if (show)
            {
                EditorGUI.indentLevel++;

                int deleteIndex = -1;
                for (int i = 0; i < overlaysProperty.arraySize; i++)
                {
                    if (DrawItem(overlaysProperty.GetArrayElementAtIndex(i), i))
                        deleteIndex = i;
                }

                if (deleteIndex >= 0)
                    overlaysProperty.DeleteArrayElementAtIndex(deleteIndex);

                EditorGUILayout.Space(2f);
                if (GUILayout.Button("➕ Добавить меш"))
                    overlaysProperty.arraySize++;

                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(4f);
        }

        private static bool DrawItem(SerializedProperty element, int index)
        {
            bool requestDelete = false;

            EditorGUILayout.BeginVertical("helpBox");

            var enabledProp = element.FindPropertyRelative("enabled");
            var prefabProp  = element.FindPropertyRelative("prefab");

            EditorGUILayout.BeginHorizontal();
            enabledProp.boolValue = EditorGUILayout.Toggle(enabledProp.boolValue, GUILayout.Width(18));
            EditorGUILayout.PropertyField(prefabProp, GUIContent.none);
            if (GUILayout.Button("✖", GUILayout.Width(24)))
                requestDelete = true;
            EditorGUILayout.EndHorizontal();

            bool hasPrefab = prefabProp.objectReferenceValue != null;
            if (enabledProp.boolValue && hasPrefab)
            {
                EditorGUI.indentLevel++;
                EditorGUILayout.PropertyField(element.FindPropertyRelative("offset"),
                    new GUIContent("Смещение", "-1..1 относительно границ объекта"));
                EditorGUILayout.PropertyField(element.FindPropertyRelative("eulerAngles"),
                    new GUIContent("Поворот"));
                EditorGUILayout.Slider(element.FindPropertyRelative("scale"),
                    0.01f, 3f, new GUIContent("Размер", "1.0 = размер целевого меша"));
                EditorGUI.indentLevel--;
            }

            EditorGUILayout.EndVertical();
            return requestDelete;
        }
    }
}