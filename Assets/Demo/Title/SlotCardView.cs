using System;
using UnityEngine;
using UnityEngine.UI;

namespace SaveLayout.Demo
{
    public sealed class SlotCardView : MonoBehaviour
    {
        public event Action<int> CardClicked;
        public event Action<int> DeleteClicked;

        int _index;
        Text _body;
        Text _number;
        Button _cardButton;
        Button _deleteButton;
        GameObject _root;
        bool _empty;
        bool _focused;

        public int Index => _index;
        public GameObject Root => _root;

        public void Bind(
            GameObject root,
            int index,
            Text body,
            Text number,
            Button cardButton,
            Button deleteButton)
        {
            _root = root;
            _index = index;
            _body = body;
            _number = number;
            _cardButton = cardButton;
            _deleteButton = deleteButton;

            _cardButton.onClick.RemoveAllListeners();
            _deleteButton.onClick.RemoveAllListeners();
            _cardButton.onClick.AddListener(() => CardClicked?.Invoke(_index));
            _deleteButton.onClick.AddListener(() => DeleteClicked?.Invoke(_index));
        }

        public void SetData(ProfileData profile)
        {
            _empty = DemoProfilePayload.IsEmpty(profile);
            if (_body != null)
                _body.text = DemoProfilePayload.FormatSummary(profile);
            if (_number != null)
                _number.text = $"{_index + 1}.";
            if (_deleteButton != null)
            {
                _deleteButton.gameObject.SetActive(!_empty);
                var label = _deleteButton.GetComponentInChildren<Text>();
                if (label != null)
                    label.text = SaveLayoutLocale.T("title.delete");
            }
            ApplyFocusVisual();
        }

        public void SetFocused(bool focused)
        {
            _focused = focused;
            ApplyFocusVisual();
        }

        void ApplyFocusVisual()
        {
            if (_body == null)
                return;
            _body.color = _focused ? Color.white : new Color(0.75f, 0.75f, 0.75f);
            if (_number != null)
                _number.color = _focused ? Color.white : new Color(0.55f, 0.55f, 0.55f);
        }
    }
}
