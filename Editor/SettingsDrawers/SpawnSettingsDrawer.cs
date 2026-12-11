using System.IO;
using UnityEditor;
using UnityEngine;

namespace NeonImperium.IconsCreation.SettingsDrawers
{
    public static class SpawnSettingsDrawer
    {
        private static readonly int[] SIZE_OPTIONS = { 32, 64, 128, 256, 512, 1024, 2048, 4096 };
        private static readonly string[] SIZE_OPTIONS_STR = { "32px", "64px", "128px", "256px", "512px", "1024px", "2048px", "4096px" };

        public static void Draw(ref bool showSpawnSettings, ref string directory, ref string cameraTag, ref string objectsLayer,
            ref string scenePath, TextureSettings textureSettings, CameraSettings cameraSettings, EditorStyleManager styleManager,
            Color headerColor, ref IconType iconType)
        {
            EditorGUILayout.BeginVertical("box");
            string colorHex = ColorUtility.ToHtmlStringRGB(headerColor);
            string label = $"⚙️ <color=#{colorHex}>Настройки иконки</color>";
            showSpawnSettings = EditorGUILayout.Foldout(showSpawnSettings, label,
                styleManager?.FoldoutStyle ?? EditorStyles.foldout);

            if (showSpawnSettings)
            {
                EditorGUI.indentLevel++;

                iconType = (IconType)EditorGUILayout.EnumPopup(new GUIContent("Тип иконки", "Mesh — 3D модель, Texture — композиция из текстур"), iconType);

                DrawScenePathField(ref scenePath);
                DrawDirectoryField(ref directory);
                DrawCameraTagField(ref cameraTag);
                DrawObjectsLayerField(ref objectsLayer);
                DrawSizeDropdown(textureSettings, "Размер иконки (Max Size)",
                    "Размер текстуры в пикселях (Max Size при импорте)", ref textureSettings.Size);
                DrawSizeDropdown(textureSettings, "Разрешение рендеринга",
                    "Разрешение готовой иконки (чем выше, тем качественнее)", ref textureSettings.RenderSize);
                DrawSizeDropdown(textureSettings, "Разрешение превью",
                    "Разрешение для живого превью (влияет только на редактор)", ref textureSettings.PreviewSize);

                if (iconType == IconType.Mesh)
                {
                    DrawPaddingSlider(cameraSettings);
                    DrawRotationField(cameraSettings);
                    DrawOffsetField(cameraSettings);
                    DrawShadowsToggle(cameraSettings);
                }

                EditorGUI.indentLevel--;
            }
            EditorGUILayout.EndVertical();
            EditorGUILayout.Space(4f);
        }

        private static void DrawScenePathField(ref string scenePath)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent("Сцена генерации", "Путь к сцене для создания иконок"), GUILayout.Width(120));
            scenePath = EditorGUILayout.TextField(scenePath);
            if (GUILayout.Button("Обзор", GUILayout.Width(60)))
            {
                string path = EditorUtility.SaveFilePanel("Выберите сцену", "Assets", "Icons_Creation", "unity");
                if (!string.IsNullOrEmpty(path) && path.StartsWith(Application.dataPath))
                {
                    scenePath = "Assets" + path.Substring(Application.dataPath.Length);
                }
            }
            EditorGUILayout.EndHorizontal();

            if (!IsScenePathValid(scenePath))
            {
                EditorGUILayout.HelpBox("Путь к сцене некорректен. Сцена будет создана автоматически при необходимости.", MessageType.Warning);
            }
        }

        private static bool IsScenePathValid(string path)
        {
            if (string.IsNullOrEmpty(path) || !path.StartsWith("Assets/"))
                return false;
            string directory = Path.GetDirectoryName(path);
            return !string.IsNullOrEmpty(directory);
        }

        private static void DrawDirectoryField(ref string directory)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent("Папка сохранения", "Путь для сохранения созданных иконок"), GUILayout.Width(120));
            directory = EditorGUILayout.TextField(directory);
            if (GUILayout.Button("Обзор", GUILayout.Width(60)))
            {
                string path = EditorUtility.SaveFolderPanel("Выберите папку", "Assets", "");
                if (!string.IsNullOrEmpty(path) && path.StartsWith(Application.dataPath))
                    directory = "Assets" + path.Substring(Application.dataPath.Length);
            }
            EditorGUILayout.EndHorizontal();

            if (string.IsNullOrEmpty(directory) || !directory.StartsWith("Assets/"))
            {
                EditorGUILayout.HelpBox("Укажите корректную папку сохранения (начинающуюся с Assets/)", MessageType.Warning);
            }
        }

        private static void DrawCameraTagField(ref string cameraTag)
        {
            string[] tags = UnityEditorInternal.InternalEditorUtility.tags;
            int currentIndex = System.Array.IndexOf(tags, cameraTag);
            if (currentIndex == -1) currentIndex = 0;

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent("Тег камеры", "Тег для временной камеры, используется для изоляции"), GUILayout.Width(120));
            int newIndex = EditorGUILayout.Popup(currentIndex, tags);
            if (newIndex >= 0 && newIndex < tags.Length && newIndex != currentIndex)
            {
                cameraTag = tags[newIndex];
            }
            EditorGUILayout.EndHorizontal();
        }

        private static void DrawObjectsLayerField(ref string objectsLayer)
        {
            string[] layers = UnityEditorInternal.InternalEditorUtility.layers;
            int currentIndex = System.Array.IndexOf(layers, objectsLayer);
            if (currentIndex == -1) currentIndex = 0;

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent("Слой объектов", "Слой для объектов на сцене создания иконок"), GUILayout.Width(120));
            int newIndex = EditorGUILayout.Popup(currentIndex, layers);
            if (newIndex >= 0 && newIndex < layers.Length && newIndex != currentIndex)
            {
                objectsLayer = layers[newIndex];
            }
            EditorGUILayout.EndHorizontal();
        }

        private static void DrawSizeDropdown(TextureSettings textureSettings, string label, string tooltip, ref int sizeField)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent(label, tooltip), GUILayout.Width(120));

            int currentSizeIndex = System.Array.IndexOf(SIZE_OPTIONS, sizeField);
            if (currentSizeIndex == -1) currentSizeIndex = 4;

            int newSizeIndex = EditorGUILayout.Popup(currentSizeIndex, SIZE_OPTIONS_STR);
            sizeField = SIZE_OPTIONS[newSizeIndex];

            EditorGUILayout.EndHorizontal();
        }

        private static void DrawPaddingSlider(CameraSettings cameraSettings)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(new GUIContent("Отступ", "Отступ от краев объекта в кадре"), GUILayout.Width(120));
            cameraSettings.Padding = EditorGUILayout.Slider(cameraSettings.Padding, 0f, 0.5f);
            EditorGUILayout.EndHorizontal();
        }

        private static void DrawRotationField(CameraSettings cameraSettings)
        {
            EditorGUILayout.LabelField(new GUIContent("Поворот камеры", "Углы Эйлера для поворота камеры"));
            cameraSettings.Rotation = EditorGUILayout.Vector3Field("", cameraSettings.Rotation);
        }

        private static void DrawOffsetField(CameraSettings cameraSettings)
        {
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField(
                new GUIContent("Смещение", "Сдвиг объекта в кадре в долях размера кадра"),
                GUILayout.Width(120));
            cameraSettings.Offset = EditorGUILayout.Vector2Field("", cameraSettings.Offset);
            EditorGUILayout.EndHorizontal();
        }

        private static void DrawShadowsToggle(CameraSettings cameraSettings)
        {
            cameraSettings.RenderShadows = EditorGUILayout.Toggle(new GUIContent("Тени на сцене", "Рендерить тени на сцене создания иконок"), cameraSettings.RenderShadows);
        }
    }
}