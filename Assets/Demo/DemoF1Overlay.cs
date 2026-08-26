using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SaveLayout.Demo
{
    /// <summary>
    /// F1 overlay: save/load, Side lane, inject scenarios 1–3, diagnose.
    /// </summary>
    public sealed class DemoF1Overlay : MonoBehaviour
    {
        [SerializeField] DemoHost host;

        bool _visible = true;
        string _statusKey = string.Empty;
        object[] _statusArgs;
        string _statusLiteral;
        Vector2 _scroll;
        GUIStyle _labelStyle;
        GUIStyle _buttonStyle;
        GUIStyle _boxStyle;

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

        void EnsureGuiStyles()
        {
            if (_labelStyle != null)
                return;

            const int bump = 2;
            _labelStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = GUI.skin.label.fontSize + bump,
                wordWrap = true
            };
            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = GUI.skin.button.fontSize + bump
            };
            _boxStyle = new GUIStyle(GUI.skin.box)
            {
                fontSize = GUI.skin.box.fontSize + bump
            };
        }

        void OnGUI()
        {
            if (!_visible || host == null || host.Api == null)
                return;

            EnsureGuiStyles();

            const float width = 420f;
            var rect = new Rect(12, 12, width, Screen.height - 24);
            GUI.Box(rect, SaveLayoutLocale.T("demo.title"), _boxStyle);

            GUILayout.BeginArea(new Rect(rect.x + 8, rect.y + 28, rect.width - 16, rect.height - 36));
            _scroll = GUILayout.BeginScrollView(_scroll);

            var api = host.Api;
            var hub = api.Hub;

            GUILayout.Label(SaveLayoutLocale.T(
                "demo.product_line",
                SaveLayoutConfig.ProductName,
                SaveLayoutConfig.UseDevSuffix), _labelStyle);
            GUILayout.Label(SaveLayoutLocale.T(
                "demo.selected_line",
                hub?.SelectedIndex ?? -1,
                api.HasPendingSave), _labelStyle);
            if (hub?.Profiles != null)
            {
                for (var i = 0; i < hub.Profiles.Length; i++)
                {
                    var p = hub.Profiles[i];
                    var name = p == null
                        ? SaveLayoutLocale.T("common.null")
                        : DemoProfileStub.GetDisplayName(p.Payload);
                    GUILayout.Label(SaveLayoutLocale.T("demo.slot_line", i, name), _labelStyle);
                }
            }

            GUILayout.Space(8);
            GUILayout.Label(SaveLayoutLocale.T("demo.section_slots"), _labelStyle);
            GUILayout.BeginHorizontal();
            for (var i = 0; i < SaveLayoutConfig.SlotCount; i++)
            {
                var idx = i;
                if (GUILayout.Button(SaveLayoutLocale.T("demo.select", idx), _buttonStyle))
                {
                    api.SelectSlot(idx);
                    api.SetProfilePayload(idx, DemoProfileStub.Create($"Slot{idx}", Random.Range(1, 99)));
                    SetStatusKey("demo.status.selected_slot", idx);
                }
            }

            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(SaveLayoutLocale.T("demo.save_pending"), _buttonStyle))
            {
                api.EnsureSelectedProfileSeeded();
                api.Save();
                SetStatusKey("demo.status.save_pending");
            }

            if (GUILayout.Button(SaveLayoutLocale.T("demo.flush_now"), _buttonStyle))
            {
                api.EnsureSelectedProfileSeeded();
                api.FlushNow();
                SetStatusKey("demo.status.flushed");
            }

            if (GUILayout.Button(SaveLayoutLocale.T("demo.reload"), _buttonStyle))
            {
                api.LoadWithRecovery();
                SetStatusLiteral(api.Diagnose().Summary);
            }

            GUILayout.EndHorizontal();

            GUILayout.Space(8);
            GUILayout.Label(SaveLayoutLocale.T("demo.section_side"), _labelStyle);
            GUILayout.BeginHorizontal();
            if (GUILayout.Button(SaveLayoutLocale.T("demo.side_save"), _buttonStyle))
            {
                var slot = hub?.SelectedIndex ?? 0;
                api.SaveSide(slot, DemoProfileStub.Create($"Side{slot}", Random.Range(1, 99)));
                SetStatusKey("demo.status.side_saved", slot);
            }

            if (GUILayout.Button(SaveLayoutLocale.T("demo.side_invalidate"), _buttonStyle))
            {
                var slot = hub?.SelectedIndex ?? 0;
                api.InvalidateSide(slot);
                SetStatusKey("demo.status.side_invalidated", slot);
            }

            if (GUILayout.Button(SaveLayoutLocale.T("demo.side_clear"), _buttonStyle))
            {
                var slot = hub?.SelectedIndex ?? 0;
                api.ClearSide(slot);
                SetStatusKey("demo.status.side_cleared", slot);
            }

            GUILayout.EndHorizontal();
            if (GUILayout.Button(SaveLayoutLocale.T("demo.side_corrupt"), _buttonStyle))
            {
                var slot = hub?.SelectedIndex ?? 0;
                api.InjectCorruptSide(slot);
                SetStatusKey("demo.status.side_corrupt", slot);
            }

            GUILayout.Space(8);
            GUILayout.Label(SaveLayoutLocale.T("demo.section_scenarios"), _labelStyle);
            if (GUILayout.Button(SaveLayoutLocale.T("demo.scenario_1"), _buttonStyle))
            {
                EnsureBaseline(api);
                api.InjectEmptyProfile(0);
                api.InjectCorruptProfile(1);
                SetStatusKey("demo.status.scenario_1");
            }

            if (GUILayout.Button(SaveLayoutLocale.T("demo.scenario_2"), _buttonStyle))
            {
                api.InjectMetaOnly();
                SetStatusKey("demo.status.scenario_2");
            }

            if (GUILayout.Button(SaveLayoutLocale.T("demo.scenario_3"), _buttonStyle))
            {
                api.InjectNothing();
                SetStatusKey("demo.status.scenario_3");
            }

            GUILayout.Space(8);
            if (GUILayout.Button(SaveLayoutLocale.T("demo.diagnose"), _buttonStyle))
                SetStatusLiteral(api.Diagnose().Summary);

            var status = ResolveStatus();
            if (!string.IsNullOrEmpty(status))
            {
                GUILayout.Space(8);
                GUILayout.Label(status, _labelStyle);
            }

            GUILayout.EndScrollView();
            GUILayout.EndArea();
        }

        void EnsureBaseline(SaveLayoutApi api)
        {
            api.InjectNothing();
            for (var i = 0; i < SaveLayoutConfig.SlotCount; i++)
            {
                api.SelectSlot(i);
                api.SetProfilePayload(i, DemoProfileStub.Create($"Slot{i}", i + 1));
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
    }
}
