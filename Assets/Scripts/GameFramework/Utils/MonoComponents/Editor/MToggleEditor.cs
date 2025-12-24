// 文件功能：MToggle 自定义 Odin 检视器，用于展示扩展字段并控制显示顺序。
// 模块归属：GameFramework.Utils.MonoComponents.Editor。
// 关键依赖：Sirenix.OdinInspector.Editor、UnityEditor.UI.ToggleEditor。

#if UNITY_EDITOR
using Sirenix.OdinInspector.Editor;
using Sirenix.Utilities.Editor;
using UnityEditor;
using UnityEditor.UI;
using UnityEngine;

    [CustomEditor(typeof(MToggle))]
    [CanEditMultipleObjects]
    public class MToggleEditor : OdinEditor
    {
        private UnityEditor.Editor toggleEditor;

        protected override void OnEnable()
        {
            base.OnEnable();
            toggleEditor = UnityEditor.Editor.CreateEditor(targets, typeof(ToggleEditor));
        }

        protected override void OnDisable()
        {
            if (toggleEditor != null)
            {
                Object.DestroyImmediate(toggleEditor);
                toggleEditor = null;
            }

            base.OnDisable();
        }

        public override void OnInspectorGUI()
        {
            serializedObject.Update();

            SirenixEditorGUI.Title("扩展设置", string.Empty, TextAlignment.Left, true);
            SirenixEditorGUI.InfoMessageBox("音效 Clip Id：-1 表示无音效，0 表示默认音效，其余为 Audio 表中的具体 ID。");

            DrawClipId();
            DrawManagedArray("m_onGameObjects", "Toggle 激活时显示的物体");
            DrawManagedArray("m_NotOnGameObjects", "Toggle 隐藏时显示的物体");

            serializedObject.ApplyModifiedProperties();

            EditorGUILayout.Space();
            if (toggleEditor != null)
            {
                toggleEditor.OnInspectorGUI();
            }
        }

        private void DrawClipId()
        {
            SerializedProperty property = serializedObject.FindProperty("clipId");
            if (property == null)
            {
                return;
            }

            SirenixEditorGUI.BeginBox();
            EditorGUILayout.PropertyField(property, new GUIContent("Clip Id"));
            SirenixEditorGUI.EndBox();
        }

        private void DrawManagedArray(string propertyName, string label)
        {
            SerializedProperty property = serializedObject.FindProperty(propertyName);
            if (property == null)
            {
                return;
            }

            SirenixEditorGUI.BeginBox();
            EditorGUILayout.LabelField(label, EditorStyles.boldLabel);
            EditorGUILayout.PropertyField(property, GUIContent.none, true);
            SirenixEditorGUI.EndBox();
        }
    }
#endif
