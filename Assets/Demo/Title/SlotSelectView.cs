using System;
using UnityEngine;
using UnityEngine.UI;

namespace SaveLayout.Demo
{
    public sealed class SlotSelectView : MonoBehaviour
    {
        public event Action BackPressed;
        public event Action<int> SlotConfirmed;
        public event Action<int> DeleteRequested;

        Text _header;
        Button _backButton;
        Text _backLabel;
        SlotCardView[] _cards;
        GameObject _root;
        int _focusIndex;

        public GameObject Root => _root;
        public int FocusIndex => _focusIndex;

        public void Bind(
            GameObject root,
            Text header,
            Button backButton,
            Text backLabel,
            SlotCardView[] cards)
        {
            _root = root;
            _header = header;
            _backButton = backButton;
            _backLabel = backLabel;
            _cards = cards ?? Array.Empty<SlotCardView>();

            _backButton.onClick.RemoveAllListeners();
            _backButton.onClick.AddListener(() => BackPressed?.Invoke());

            foreach (var card in _cards)
            {
                card.CardClicked -= OnCardClicked;
                card.DeleteClicked -= OnDeleteClicked;
                card.CardClicked += OnCardClicked;
                card.DeleteClicked += OnDeleteClicked;
            }
        }

        public void Show(bool visible)
        {
            if (_root != null)
                _root.SetActive(visible);
        }

        public void RefreshLocale()
        {
            if (_header != null)
                _header.text = SaveLayoutLocale.T("title.select_profile");
            if (_backLabel != null)
                _backLabel.text = SaveLayoutLocale.T("title.back");
        }

        public void BindSlots(TitleSaveBridge bridge)
        {
            if (_cards == null || bridge == null)
                return;

            _focusIndex = Mathf.Clamp(bridge.SelectedIndex, 0, _cards.Length - 1);
            for (var i = 0; i < _cards.Length; i++)
            {
                _cards[i].SetData(bridge.GetProfile(i));
                _cards[i].SetFocused(i == _focusIndex);
            }
        }

        public void MoveFocus(int delta)
        {
            if (_cards == null || _cards.Length == 0)
                return;
            _focusIndex = (_focusIndex + delta + _cards.Length) % _cards.Length;
            for (var i = 0; i < _cards.Length; i++)
                _cards[i].SetFocused(i == _focusIndex);
        }

        public void SubmitFocused()
        {
            if (_cards == null || _cards.Length == 0)
                return;
            SlotConfirmed?.Invoke(_focusIndex);
        }

        void OnCardClicked(int index)
        {
            _focusIndex = index;
            for (var i = 0; i < _cards.Length; i++)
                _cards[i].SetFocused(i == _focusIndex);
            SlotConfirmed?.Invoke(index);
        }

        void OnDeleteClicked(int index) => DeleteRequested?.Invoke(index);
    }
}
