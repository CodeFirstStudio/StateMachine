using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;
using PrismSoft.StateMachine.ScriptableObjects;

namespace PrismSoft.StateMachine.Editor
{
    internal class TransitionTableEditorWindow : EditorWindow
    {
        // Absolute location for package files
        private static readonly string _folderPath = "Packages/com.prismsoft.unity3d-statemachine/Editor";
        // UI code
        private static readonly string _uxmlPath = $"{_folderPath}/TransitionTableEditorWindow.uxml";
        // Style code
        private static readonly string _ussPath = $"{_folderPath}/TransitionTableEditorWindow.uss";
        // Singleton instance of the window
        private static TransitionTableEditorWindow _window;

        private bool doRefresh;

        private UnityEditor.Editor _transitionTableEditor;

        [MenuItem("State Machine Editor", menuItem = "Prismsoft/State Machine Editor")]
        internal static void Display()
        {
            if (_window == null)
            {
                _window = GetWindow<TransitionTableEditorWindow>("State Machine Editor");
            }

            _window.Show();
        }

        private void OnEnable()
        {
            var visualTree = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>(_uxmlPath);
            var styleSheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(_ussPath);

            if (visualTree != null && styleSheet != null)
            {
                rootVisualElement.Add(visualTree.CloneTree());

                string labelClass = $"label-{(EditorGUIUtility.isProSkin ? "pro" : "personal")}";
                rootVisualElement.Query<Label>().Build().ForEach(label => label.AddToClassList(labelClass));

                rootVisualElement.styleSheets.Add(styleSheet);

                minSize = new Vector2(480, 360);

                EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
            }
            else
            {
                Debug.Log("Could not find UI Toolkit assets.");
                Debug.Log($"Folder path: {_folderPath}");
            }
        }

        private void OnDisable()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
        }

        private void OnPlayModeStateChanged(PlayModeStateChange obj)
        {
            if (obj == PlayModeStateChange.EnteredPlayMode)
            {
                doRefresh = true;
            }
        }

        /// <summary>
        /// Update list every time we gain focus.
        /// </summary>
        private void OnFocus()
        {
            // Calling CreateListView() from here when the window is docked
            // throws a NullReferenceException in UnityEditor.DockArea:OnEnable().
            if (doRefresh == false)
            {
                doRefresh = true;
            }
        }

        private void OnLostFocus()
        {
            ListView listView = rootVisualElement.Q<ListView>(nameof(UIDocumentNames.ListView_TransitionTables));
            if (listView != null)
            {
                listView.selectionChanged -= OnListSelectionChanged;
            }
        }

        private void Update()
        {
            if (doRefresh)
            {
                CreateListView();
                doRefresh = false;
            }
        }

        private void CreateListView()
        {
            // Get all transition table scriptable objects
            var transitionTables = FindAllTransitionTableSO();
            // If we found at least one display list of objects
            if (transitionTables?.Length > 0)
            {
                ListView listView = rootVisualElement.Q<ListView>(nameof(UIDocumentNames.ListView_TransitionTables));
                if (listView != null)
                {
                    listView.itemsSource = transitionTables;
                    listView.fixedItemHeight = 16;
                    string labelClass = $"label-{(EditorGUIUtility.isProSkin ? "pro" : "personal")}";
                    listView.makeItem = () =>
                    {
                        var label = new Label();
                        label.AddToClassList(labelClass);
                        return label;
                    };
                    listView.bindItem = (element, i) => ((Label)element).text = transitionTables[i].name;
                    listView.selectionType = SelectionType.Single;

                    listView.selectionChanged -= OnListSelectionChanged;
                    listView.selectionChanged += OnListSelectionChanged;

                    if (_transitionTableEditor && _transitionTableEditor.target)
                    {
                        listView.selectedIndex = System.Array.IndexOf(transitionTables, _transitionTableEditor.target);
                    }
                }
                else
                {
                    throw new ArgumentNullException($"Unable to find '{nameof(UIDocumentNames.ListView_TransitionTables)}' element within UXML document.");
                }
            }
            else
            {

            }
        }

        private void OnListSelectionChanged(IEnumerable<object> enumerable)
        {
            IMGUIContainer editor = rootVisualElement.Q<IMGUIContainer>(nameof(UIDocumentNames.Container_TableEditor));
            editor.onGUIHandler = null;

            List<object> list = (List<object>)enumerable;

            if (list.Count == 0)
            {
                return;
            }

            var table = (TransitionTableSO)list[0];
            if (table == null)
            {
                return;
            }

            if (_transitionTableEditor == null)
            {
                _transitionTableEditor = UnityEditor.Editor.CreateEditor(table, typeof(TransitionTableEditor));
            }
            else if (_transitionTableEditor.target != table)
            {
                UnityEditor.Editor.CreateCachedEditor(table, typeof(TransitionTableEditor), ref _transitionTableEditor);
            }

            editor.onGUIHandler = () =>
            {
                if (!_transitionTableEditor.target)
                {
                    editor.onGUIHandler = null;
                    return;
                }

                ListView listView = rootVisualElement.Q<ListView>(nameof(UIDocumentNames.ListView_TransitionTables));
                if ((UnityEngine.Object)listView.selectedItem != _transitionTableEditor.target)
                {
                    var i = listView.itemsSource.IndexOf(_transitionTableEditor.target);
                    listView.selectedIndex = i;
                    if (i < 0)
                    {
                        editor.onGUIHandler = null;
                        return;
                    }
                }

                _transitionTableEditor.OnInspectorGUI();
            };
        }

        private TransitionTableSO[] FindAllTransitionTableSO()
        {
            var guids = AssetDatabase.FindAssets($"t:{nameof(TransitionTableSO)}");
            var assets = new TransitionTableSO[guids.Length];
            for (int i = 0; i < guids.Length; i++)
            {
                assets[i] = AssetDatabase.LoadAssetAtPath<TransitionTableSO>(AssetDatabase.GUIDToAssetPath(guids[i]));
            }

            return assets;
        }

        /// <summary>
        /// Enum with a 1 to 1 correlation of all named elements in the UXML file.
        /// </summary>
        private enum UIDocumentNames // Order does not matter
        {
            Container_TableEditor,
            ListView_TransitionTables
        }
    }
}
