using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace SaveLayout.Editor
{
    public sealed class SaveLayoutWindow : EditorWindow
    {
        string _productName = "SaveLayout";
        float _cooldown = 0.5f;
        Vector2 _scroll;
        string _statusKey = string.Empty;
        object[] _statusArgs;
        SaveLayoutApi _api;

        static readonly SaveLayoutLang[] LanguageOptions =
        {
            SaveLayoutLang.English,
            SaveLayoutLang.Korean
        };

        [MenuItem("Tools/Save Layout", false, 0)]
        public static void Open()
        {
            var window = GetWindow<SaveLayoutWindow>();
            window.ApplyTitle();
            window.minSize = new Vector2(420, 360);
            window.Show();
        }

        void OnEnable()
        {
            EnsureApi();
            SaveLayoutLocale.LanguageChanged += OnLanguageChanged;
            ApplyTitle();
        }

        void OnDisable()
        {
            SaveLayoutLocale.LanguageChanged -= OnLanguageChanged;
        }

        void OnLanguageChanged()
        {
            ApplyTitle();
            Repaint();
        }

        string ResolveStatus()
        {
            if (string.IsNullOrEmpty(_statusKey))
                return string.Empty;
            return SaveLayoutLocale.T(_statusKey, _statusArgs);
        }

        void SetStatus(string key, params object[] args)
        {
            _statusKey = key;
            _statusArgs = args;
        }

        void ApplyTitle()
        {
            titleContent = new GUIContent(SaveLayoutLocale.T("editor.window_title"));
        }

        void EnsureApi()
        {
            if (_api == null)
                _api = new SaveLayoutApi();
            _api.Configure(_productName, SaveLayoutConfig.DefaultSlotCount, _cooldown);
        }

        void DrawLanguagePopup()
        {
            var labels = new[]
            {
                SaveLayoutLocale.T("editor.lang.english"),
                SaveLayoutLocale.T("editor.lang.korean")
            };
            var currentIndex = Array.IndexOf(LanguageOptions, SaveLayoutLocale.Current);
            if (currentIndex < 0)
                currentIndex = 0;

            EditorGUI.BeginChangeCheck();
            var nextIndex = EditorGUILayout.Popup(
                SaveLayoutLocale.T("editor.language"),
                currentIndex,
                labels);
            if (EditorGUI.EndChangeCheck() && nextIndex >= 0 && nextIndex < LanguageOptions.Length)
                SaveLayoutLocale.SetLanguage(LanguageOptions[nextIndex]);
        }

        void OnGUI()
        {
            EnsureApi();
            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            DrawLanguagePopup();

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField(SaveLayoutLocale.T("editor.config"), EditorStyles.boldLabel);
            EditorGUI.BeginChangeCheck();
            _productName = EditorGUILayout.TextField(SaveLayoutLocale.T("editor.product_name"), _productName);
            _cooldown = EditorGUILayout.FloatField(SaveLayoutLocale.T("editor.cooldown"), _cooldown);
            if (EditorGUI.EndChangeCheck())
                _api.Configure(_productName, SaveLayoutConfig.DefaultSlotCount, _cooldown);

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField(SaveLayoutLocale.T("editor.environment"), EditorStyles.boldLabel);
            EditorGUILayout.LabelField(
                SaveLayoutLocale.T("editor.dev_suffix"),
                SaveLayoutConfig.UseDevSuffix
                    ? SaveLayoutLocale.T("common.yes")
                    : SaveLayoutLocale.T("common.no"));
            EditorGUILayout.LabelField(SaveLayoutLocale.T("editor.root"), SavePaths.RootDirectory);

            EditorGUILayout.Space(8);
            EditorGUILayout.LabelField(SaveLayoutLocale.T("editor.canonical_paths"), EditorStyles.boldLabel);
            foreach (var path in _api.GetCanonicalPaths())
            {
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.SelectableLabel(path, GUILayout.Height(18));
                if (GUILayout.Button(SaveLayoutLocale.T("editor.reveal"), GUILayout.Width(80)))
                    Reveal(path);
                if (GUILayout.Button(SaveLayoutLocale.T("common.delete"), GUILayout.Width(64)))
                {
                    if (EditorUtility.DisplayDialog(
                            SaveLayoutLocale.T("editor.delete_file_title"),
                            path,
                            SaveLayoutLocale.T("common.delete"),
                            SaveLayoutLocale.T("common.cancel")))
                        AtomicFile.DeleteIfExists(path);
                }

                EditorGUILayout.EndHorizontal();
            }

            EditorGUILayout.Space(8);
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button(SaveLayoutLocale.T("editor.open_persistent")))
                Reveal(SavePaths.RootDirectory);
            if (GUILayout.Button(SaveLayoutLocale.T("editor.open_backup")))
            {
                SavePaths.EnsureBackupDirectory();
                Reveal(SavePaths.BackupDirectory);
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button(SaveLayoutLocale.T("editor.delete_canonical")))
            {
                if (EditorUtility.DisplayDialog(
                        SaveLayoutLocale.T("editor.delete_canonical_title"),
                        SaveLayoutLocale.T("editor.delete_canonical_body"),
                        SaveLayoutLocale.T("common.delete"),
                        SaveLayoutLocale.T("common.cancel")))
                {
                    _api.DeleteCanonicalFiles(includeBackupFolder: false);
                    SetStatus("editor.canonical_deleted");
                }
            }

            if (GUILayout.Button(SaveLayoutLocale.T("editor.delete_canonical_backup")))
            {
                if (EditorUtility.DisplayDialog(
                        SaveLayoutLocale.T("editor.delete_canonical_backup_title"),
                        SaveLayoutLocale.T("editor.delete_canonical_backup_body"),
                        SaveLayoutLocale.T("common.delete"),
                        SaveLayoutLocale.T("common.cancel")))
                {
                    _api.DeleteCanonicalFiles(includeBackupFolder: true);
                    SetStatus("editor.canonical_backup_deleted");
                }
            }

            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(8);
            if (GUILayout.Button(SaveLayoutLocale.T("editor.load_diagnose")))
            {
                var hub = _api.LoadWithRecovery();
                var report = _api.Diagnose();
                SetStatus("editor.hub_selected", hub.SelectedIndex, report.Summary);
                Debug.Log($"{SaveLayoutLocale.T("log.editor_prefix")} {ResolveStatus()}");
            }

            var status = ResolveStatus();
            if (!string.IsNullOrEmpty(status))
            {
                EditorGUILayout.Space(4);
                EditorGUILayout.HelpBox(status, MessageType.Info);
            }

            EditorGUILayout.EndScrollView();
        }

        static void Reveal(string path)
        {
            if (string.IsNullOrEmpty(path))
                return;

            if (File.Exists(path) || Directory.Exists(path))
            {
                EditorUtility.RevealInFinder(path);
                return;
            }

            var dir = Path.GetDirectoryName(path);
            if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                EditorUtility.RevealInFinder(dir);
            else
                EditorUtility.RevealInFinder(Application.persistentDataPath);
        }
    }
}
