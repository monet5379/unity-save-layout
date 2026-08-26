using UnityEngine;
using UnityEngine.UI;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SaveLayout.Demo
{
    public enum TitleScreenState
    {
        Title,
        Slots,
        ConfirmDelete,
        Entered
    }

    /// <summary>
    /// Title → slot select → entered stub. Driven by TitleUiBuilder + SaveLayoutApi.
    /// </summary>
    public sealed class TitleFlow : MonoBehaviour
    {
        [SerializeField] DemoHost host;

        TitleSaveBridge _bridge;
        TitleNav _nav;
        TitleUiBuilder.BuiltUi _ui;
        TitleScreenState _state = TitleScreenState.Title;
        int _pendingDeleteIndex = -1;
        int _enteredSlot = -1;

        void Awake()
        {
            if (host == null)
                host = GetComponent<DemoHost>() ?? FindFirstObjectByType<DemoHost>();
        }

        void Start()
        {
            if (host == null || host.Api == null)
            {
                Debug.LogError("[TitleFlow] DemoHost / Api missing.");
                enabled = false;
                return;
            }

            _bridge = new TitleSaveBridge(host);
            _ui = TitleUiBuilder.Build(transform);
            _nav = gameObject.AddComponent<TitleNav>();

            WireViews();
            RefreshLocale();
            ShowState(TitleScreenState.Title);

            SaveLayoutLocale.LanguageChanged += OnLanguageChanged;
        }

        void OnDestroy()
        {
            SaveLayoutLocale.LanguageChanged -= OnLanguageChanged;
            if (_nav != null)
            {
                _nav.MoveUp -= OnMoveUp;
                _nav.MoveDown -= OnMoveDown;
                _nav.MoveLeft -= OnMoveLeft;
                _nav.MoveRight -= OnMoveRight;
                _nav.Submit -= OnSubmit;
                _nav.Cancel -= OnCancel;
            }
        }

        void WireViews()
        {
            _ui.Menu.StartPressed += () => ShowState(TitleScreenState.Slots);
            _ui.Menu.QuitPressed += QuitGame;

            _ui.Slots.BackPressed += () => ShowState(TitleScreenState.Title);
            _ui.Slots.SlotConfirmed += OnSlotConfirmed;
            _ui.Slots.DeleteRequested += OnDeleteRequested;

            _ui.ConfirmYes.onClick.AddListener(ConfirmDeleteYes);
            _ui.ConfirmNo.onClick.AddListener(ConfirmDeleteNo);
            _ui.EnteredStartRun.onClick.AddListener(OnStartRun);
            _ui.EnteredLoot.onClick.AddListener(OnLootTick);
            _ui.EnteredGiveUp.onClick.AddListener(OnGiveUp);
            _ui.EnteredDie.onClick.AddListener(OnDie);
            _ui.EnteredBack.onClick.AddListener(() => ShowState(TitleScreenState.Title));

            _nav.MoveUp += OnMoveUp;
            _nav.MoveDown += OnMoveDown;
            _nav.MoveLeft += OnMoveLeft;
            _nav.MoveRight += OnMoveRight;
            _nav.Submit += OnSubmit;
            _nav.Cancel += OnCancel;
        }

        void OnLanguageChanged() => RefreshLocale();

        void RefreshLocale()
        {
            _ui.Menu.RefreshLocale();
            _ui.Slots.RefreshLocale();
            if (_ui.ConfirmYesLabel != null)
                _ui.ConfirmYesLabel.text = SaveLayoutLocale.T("title.yes");
            if (_ui.ConfirmNoLabel != null)
                _ui.ConfirmNoLabel.text = SaveLayoutLocale.T("title.no");
            if (_ui.ConfirmTitle != null)
                _ui.ConfirmTitle.text = SaveLayoutLocale.T("title.delete_confirm_title");
            if (_ui.EnteredStartRunLabel != null)
                _ui.EnteredStartRunLabel.text = SaveLayoutLocale.T("title.run_start");
            if (_ui.EnteredLootLabel != null)
                _ui.EnteredLootLabel.text = SaveLayoutLocale.T("title.run_loot");
            if (_ui.EnteredGiveUpLabel != null)
                _ui.EnteredGiveUpLabel.text = SaveLayoutLocale.T("title.run_give_up");
            if (_ui.EnteredDieLabel != null)
                _ui.EnteredDieLabel.text = SaveLayoutLocale.T("title.run_die");
            if (_ui.EnteredBackLabel != null)
                _ui.EnteredBackLabel.text = SaveLayoutLocale.T("title.back_to_title");

            // Re-bind slot card delete labels + bodies
            if (_state == TitleScreenState.Slots || _state == TitleScreenState.ConfirmDelete)
                _ui.Slots.BindSlots(_bridge);

            if (_state == TitleScreenState.ConfirmDelete && _pendingDeleteIndex >= 0)
                RefreshConfirmBody();

            if (_state == TitleScreenState.Entered && _enteredSlot >= 0)
                RefreshEnteredPanel();
        }

        void ShowState(TitleScreenState state)
        {
            _state = state;
            _ui.Menu.Show(state == TitleScreenState.Title);
            _ui.Slots.Show(state == TitleScreenState.Slots || state == TitleScreenState.ConfirmDelete);
            _ui.ConfirmRoot.SetActive(state == TitleScreenState.ConfirmDelete);
            _ui.EnteredRoot.SetActive(state == TitleScreenState.Entered);

            if (state == TitleScreenState.Slots)
            {
                _bridge.Reload();
                _ui.Slots.BindSlots(_bridge);
                _ui.Slots.RefreshLocale();
            }
            else if (state == TitleScreenState.Title)
            {
                _ui.Menu.RefreshLocale();
            }
            else if (state == TitleScreenState.Entered)
            {
                RefreshEnteredPanel();
            }
        }

        void RefreshEnteredPanel()
        {
            if (_ui.EnteredLabel != null)
                _ui.EnteredLabel.text = SaveLayoutLocale.T("title.entered", _enteredSlot);
            if (_ui.EnteredDetail != null)
            {
                _bridge.TryGetSide(_enteredSlot, out var side);
                _ui.EnteredDetail.text = DemoProfilePayload.FormatEnteredDetail(
                    _bridge.GetProfile(_enteredSlot),
                    side);
            }

            if (_ui.EnteredStartRunLabel != null)
                _ui.EnteredStartRunLabel.text = SaveLayoutLocale.T("title.run_start");
            if (_ui.EnteredLootLabel != null)
                _ui.EnteredLootLabel.text = SaveLayoutLocale.T("title.run_loot");
            if (_ui.EnteredGiveUpLabel != null)
                _ui.EnteredGiveUpLabel.text = SaveLayoutLocale.T("title.run_give_up");
            if (_ui.EnteredDieLabel != null)
                _ui.EnteredDieLabel.text = SaveLayoutLocale.T("title.run_die");
            if (_ui.EnteredBackLabel != null)
                _ui.EnteredBackLabel.text = SaveLayoutLocale.T("title.back_to_title");

            var inRun = _enteredSlot >= 0 && _bridge.IsSideContinueable(_enteredSlot);
            SetEnteredActionEnabled(_ui.EnteredStartRun, _ui.EnteredStartRunLabel, !inRun);
            SetEnteredActionEnabled(_ui.EnteredLoot, _ui.EnteredLootLabel, inRun);
            SetEnteredActionEnabled(_ui.EnteredGiveUp, _ui.EnteredGiveUpLabel, inRun);
            SetEnteredActionEnabled(_ui.EnteredDie, _ui.EnteredDieLabel, inRun);
        }

        static void SetEnteredActionEnabled(Button button, Text label, bool enabled)
        {
            if (button != null)
                button.interactable = enabled;
            if (label != null)
                label.color = enabled ? Color.white : new Color(1f, 1f, 1f, 0.35f);
        }

        void OnStartRun()
        {
            if (_enteredSlot < 0)
                return;
            _bridge.StartRun(_enteredSlot);
            RefreshEnteredPanel();
        }

        void OnLootTick()
        {
            if (_enteredSlot < 0)
                return;
            _bridge.LootTick(_enteredSlot);
            RefreshEnteredPanel();
        }

        void OnGiveUp()
        {
            if (_enteredSlot < 0)
                return;
            _bridge.GiveUp(_enteredSlot);
            RefreshEnteredPanel();
        }

        void OnDie()
        {
            if (_enteredSlot < 0)
                return;
            _bridge.Die(_enteredSlot);
            RefreshEnteredPanel();
        }

        void OnSlotConfirmed(int index)
        {
            _bridge.EnterSlot(index);
            _enteredSlot = index;
            ShowState(TitleScreenState.Entered);
        }

        void OnDeleteRequested(int index)
        {
            if (_bridge.IsSlotEmpty(index))
                return;
            _pendingDeleteIndex = index;
            RefreshConfirmBody();
            ShowState(TitleScreenState.ConfirmDelete);
        }

        void RefreshConfirmBody()
        {
            if (_ui.ConfirmBody != null)
                _ui.ConfirmBody.text = SaveLayoutLocale.T("title.delete_confirm_body", _pendingDeleteIndex);
            if (_ui.ConfirmTitle != null)
                _ui.ConfirmTitle.text = SaveLayoutLocale.T("title.delete_confirm_title");
        }

        void ConfirmDeleteYes()
        {
            if (_pendingDeleteIndex >= 0)
                _bridge.ClearSlot(_pendingDeleteIndex);
            _pendingDeleteIndex = -1;
            ShowState(TitleScreenState.Slots);
        }

        void ConfirmDeleteNo()
        {
            _pendingDeleteIndex = -1;
            ShowState(TitleScreenState.Slots);
        }

        void OnMoveUp()
        {
            if (_state == TitleScreenState.Title)
                _ui.Menu.MoveFocus(-1);
        }

        void OnMoveDown()
        {
            if (_state == TitleScreenState.Title)
                _ui.Menu.MoveFocus(1);
        }

        void OnMoveLeft()
        {
            if (_state == TitleScreenState.Slots)
                _ui.Slots.MoveFocus(-1);
        }

        void OnMoveRight()
        {
            if (_state == TitleScreenState.Slots)
                _ui.Slots.MoveFocus(1);
        }

        void OnSubmit()
        {
            switch (_state)
            {
                case TitleScreenState.Title:
                    _ui.Menu.SubmitFocused();
                    break;
                case TitleScreenState.Slots:
                    _ui.Slots.SubmitFocused();
                    break;
                case TitleScreenState.ConfirmDelete:
                    ConfirmDeleteYes();
                    break;
                case TitleScreenState.Entered:
                    ShowState(TitleScreenState.Title);
                    break;
            }
        }

        void OnCancel()
        {
            switch (_state)
            {
                case TitleScreenState.Slots:
                    ShowState(TitleScreenState.Title);
                    break;
                case TitleScreenState.ConfirmDelete:
                    ConfirmDeleteNo();
                    break;
                case TitleScreenState.Entered:
                    ShowState(TitleScreenState.Title);
                    break;
            }
        }

        static void QuitGame()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
