using System;
using System.IO;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SaveLayout.Demo
{
    /// <summary>
    /// F1 overlay: tabbed Slots/Save, Side lane, failure scenarios, plus diagnose.
    /// </summary>
    public sealed class DemoF1Overlay : MonoBehaviour
    {
        [SerializeField] DemoHost host;

        enum OverlayTab
        {
            Slots = 0,
            Side = 1,
            Scenarios = 2,
        }

        bool _visible = true;
        OverlayTab _tab;
        string _statusKey = string.Empty;
        object[] _statusArgs;
        string _statusLiteral;
        Vector2 _scroll;
        readonly DemoImguiStyles _styles = new DemoImguiStyles();
        string[] _tabLabels;

        void Awake()
        {
            if (host == null)
                host = FindFirstObjectByType<DemoHost>();
        }

        void OnEnable()
        {
            SaveLayoutLocale.LanguageChanged += OnLanguageChanged;
        }

        void OnDisable()
        {
            SaveLayoutLocale.LanguageChanged -= OnLanguageChanged;
        }

        void OnLanguageChanged()
        {
            _tabLabels = null;
            // OnGUI picks up new strings next frame; status keys re-resolve via ResolveStatus.
        }

        void Update()
        {
            if (WasF1PressedThisFrame())
                _visible = !_visible;
        }

        static bool WasF1PressedThisFrame()
        {
#if ENABLE_INPUT_SYSTEM
            var keyboard = Keyboard.current;
            if (keyboard != null && keyboard.f1Key.wasPressedThisFrame)
                return true;
#endif
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.F1))
                return true;
#endif
            return false;
        }

        void OnGUI()
        {
            if (!_visible || host == null || host.Api == null)
                return;

            _styles.Ensure();

            const float width = 460f;
            var rect = new Rect(12, 12, width, Screen.height - 24);
            GUI.Box(rect, SaveLayoutLocale.T("demo.title"), _styles.Box);

            GUILayout.BeginArea(new Rect(rect.x + 8, rect.y + 28, rect.width - 16, rect.height - 36));

            var api = host.Api;
            var hub = api.Hub;

            GUILayout.Label(SaveLayoutLocale.T(
                "demo.product_line",
                SaveLayoutConfig.ProductName,
                SaveLayoutConfig.UseDevSuffix), _styles.Content);
            GUILayout.Label(SaveLayoutLocale.T(
                "demo.selected_line",
                hub?.SelectedIndex ?? -1,
                api.HasPendingSave), _styles.Content);
            if (hub?.Profiles != null)
            {
                for (var i = 0; i < hub.Profiles.Length; i++)
                {
                    var p = hub.Profiles[i];
                    var name = p == null
                        ? SaveLayoutLocale.T("common.null")
                        : (DemoPayloadCodec.FromProfile(p)?.DisplayNameOrFallback ?? "(unnamed)");
                    GUILayout.Label(SaveLayoutLocale.T("demo.slot_line", i, name), _styles.Content);
                }
            }

            GUILayout.Space(6);
            EnsureTabLabels();
            var nextTab = (OverlayTab)GUILayout.Toolbar((int)_tab, _tabLabels, _styles.Button);
            if (nextTab != _tab)
            {
                _tab = nextTab;
                _scroll = Vector2.zero;
            }

            GUILayout.Space(4);
            _scroll = GUILayout.BeginScrollView(_scroll);

            switch (_tab)
            {
                case OverlayTab.Slots:
                    DrawSlotsTab(api);
                    break;
                case OverlayTab.Side:
                    DrawSideTab(api, hub);
                    break;
                case OverlayTab.Scenarios:
                    DrawScenariosTab(api);
                    break;
            }

            GUILayout.Space(8);
            if (GUILayout.Button(SaveLayoutLocale.T("demo.open_save_folder"), _styles.Button))
            {
                OpenSaveFolder();
                SetStatusKey("demo.status.open_save_folder", SavePaths.RootDirectory);
            }

            Hint("demo.hint.open_save_folder");

            if (GUILayout.Button(SaveLayoutLocale.T("demo.diagnose"), _styles.Button))
                SetStatusLiteral(api.Diagnose().Summary);

            Hint("demo.hint.diagnose");

            var status = ResolveStatus();
            if (!string.IsNullOrEmpty(status))
            {
                GUILayout.Space(8);
                GUILayout.Label(status, _styles.Content);
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        void EnsureTabLabels()
        {
            if (_tabLabels != null)
                return;

            _tabLabels = new[]
            {
                SaveLayoutLocale.T("demo.tab_slots"),
                SaveLayoutLocale.T("demo.tab_side"),
                SaveLayoutLocale.T("demo.tab_scenarios"),
            };
        }

        void DrawSlotsTab(SaveLayoutApi api)
        {
            GUILayout.BeginHorizontal();
            for (var i = 0; i < SaveLayoutConfig.SlotCount; i++)
            {
                var idx = i;
                if (GUILayout.Button(SaveLayoutLocale.T("demo.select", idx), _styles.Button))
                {
                    api.SelectSlot(idx);
                    api.SetProfilePayload(
                        idx,
                        DemoPayloadCodec.ToJObject(
                            DemoProfilePayload.CreateSample($"Slot{idx}", UnityEngine.Random.Range(1, 99))));
                    SetStatusKey("demo.status.selected_slot", idx);
                }
            }

            GUILayout.EndHorizontal();
            Hint("demo.hint.select");

            if (GUILayout.Button(SaveLayoutLocale.T("demo.save_pending"), _styles.Button))
            {
                api.EnsureSelectedProfileSeeded();
                api.Save();
                SetStatusKey("demo.status.save_pending");
            }

            Hint("demo.hint.save_pending");

            if (GUILayout.Button(SaveLayoutLocale.T("demo.flush_now"), _styles.Button))
            {
                api.EnsureSelectedProfileSeeded();
                api.FlushNow();
                SetStatusKey("demo.status.flushed");
            }

            Hint("demo.hint.flush_now");

            if (GUILayout.Button(SaveLayoutLocale.T("demo.reload"), _styles.Button))
            {
                api.LoadWithRecovery();
                SetStatusLiteral(api.Diagnose().Summary);
            }

            Hint("demo.hint.reload");
        }

        void DrawSideTab(SaveLayoutApi api, SaveHub hub)
        {
            if (GUILayout.Button(SaveLayoutLocale.T("demo.side_save"), _styles.Button))
            {
                var slot = hub?.SelectedIndex ?? 0;
                api.SaveSide(slot, DemoPayloadCodec.ToJObject(DemoSidePayload.CreateSample(slot)));
                SetStatusKey("demo.status.side_saved", slot);
            }

            Hint("demo.hint.side_save");

            if (GUILayout.Button(SaveLayoutLocale.T("demo.side_invalidate"), _styles.Button))
            {
                var slot = hub?.SelectedIndex ?? 0;
                api.InvalidateSide(slot);
                SetStatusKey("demo.status.side_invalidated", slot);
            }

            Hint("demo.hint.side_invalidate");

            if (GUILayout.Button(SaveLayoutLocale.T("demo.side_clear"), _styles.Button))
            {
                var slot = hub?.SelectedIndex ?? 0;
                api.ClearSide(slot);
                SetStatusKey("demo.status.side_cleared", slot);
            }

            Hint("demo.hint.side_clear");

            if (GUILayout.Button(SaveLayoutLocale.T("demo.side_corrupt"), _styles.Button))
            {
                var slot = hub?.SelectedIndex ?? 0;
                api.InjectCorruptSide(slot);
                SetStatusKey("demo.status.side_corrupt", slot);
            }

            Hint("demo.hint.side_corrupt");
        }

        void DrawScenariosTab(SaveLayoutApi api)
        {
            if (GUILayout.Button(SaveLayoutLocale.T("demo.scenario_1"), _styles.Button))
            {
                EnsureBaseline(api);
                api.InjectEmptyProfile(0);
                api.InjectCorruptProfile(1);
                SetStatusKey("demo.status.scenario_1");
            }

            Hint("demo.hint.scenario_1");

            if (GUILayout.Button(SaveLayoutLocale.T("demo.scenario_2"), _styles.Button))
            {
                api.InjectMetaOnly();
                SetStatusKey("demo.status.scenario_2");
            }

            Hint("demo.hint.scenario_2");

            if (GUILayout.Button(SaveLayoutLocale.T("demo.scenario_3"), _styles.Button))
            {
                api.InjectNothing();
                SetStatusKey("demo.status.scenario_3");
            }

            Hint("demo.hint.scenario_3");
        }

        void Hint(string key)
        {
            GUILayout.Label(SaveLayoutLocale.T(key), _styles.Sub);
        }

        void EnsureBaseline(SaveLayoutApi api)
        {
            api.InjectNothing();
            for (var i = 0; i < SaveLayoutConfig.SlotCount; i++)
            {
                api.SelectSlot(i);
                api.SetProfilePayload(
                    i,
                    DemoPayloadCodec.ToJObject(DemoProfilePayload.CreateSample($"Slot{i}", i + 1)));
                api.FlushNow();
            }

            api.SelectSlot(0);
            api.FlushNow();
        }

        void SetStatusKey(string key, params object[] args)
        {
            _statusKey = key;
            _statusArgs = args;
            _statusLiteral = null;
            Debug.Log($"[DemoF1] {ResolveStatus()}");
        }

        void SetStatusLiteral(string message)
        {
            _statusKey = string.Empty;
            _statusArgs = null;
            _statusLiteral = message ?? string.Empty;
            Debug.Log($"[DemoF1] {_statusLiteral}");
        }

        string ResolveStatus()
        {
            if (!string.IsNullOrEmpty(_statusLiteral))
                return _statusLiteral;
            if (string.IsNullOrEmpty(_statusKey))
                return string.Empty;
            return SaveLayoutLocale.T(_statusKey, _statusArgs);
        }

        // OS 파일 탐색기에서 persistentDataPath(세이브 루트)를 연다.
        static void OpenSaveFolder()
        {
            var path = SavePaths.RootDirectory;
            if (string.IsNullOrEmpty(path))
                return;

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

#if UNITY_EDITOR
            EditorUtility.RevealInFinder(path);
#elif UNITY_STANDALONE_WIN
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = "explorer.exe",
                Arguments = path.Replace('/', '\\'),
                UseShellExecute = true
            });
#else
            Application.OpenURL(new Uri(path).AbsoluteUri);
#endif
        }
    }
}
