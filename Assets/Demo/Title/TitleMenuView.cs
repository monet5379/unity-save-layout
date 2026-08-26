using System;
using UnityEngine;
using UnityEngine.UI;

namespace SaveLayout.Demo
{
    public sealed class TitleMenuView : MonoBehaviour
    {
        public event Action StartPressed;
        public event Action QuitPressed;

        Text _logo;
        Text _startLabel;
        Text _quitLabel;
        Button _startButton;
        Button _quitButton;
        int _focusIndex;
        GameObject _root;

        public GameObject Root => _root;

        public void Bind(
            GameObject root,
            Text logo,
            Text startLabel,
            Text quitLabel,
            Button startButton,
            Button quitButton)
        {
            _root = root;
            _logo = logo;
            _startLabel = startLabel;
            _quitLabel = quitLabel;
            _startButton = startButton;
            _quitButton = quitButton;

            _startButton.onClick.RemoveAllListeners();
            _quitButton.onClick.RemoveAllListeners();
            _startButton.onClick.AddListener(() => StartPressed?.Invoke());
            _quitButton.onClick.AddListener(() => QuitPressed?.Invoke());
        }

        public void Show(bool visible)
        {
            if (_root != null)
                _root.SetActive(visible);
            if (visible)
            {
                _focusIndex = 0;
                RefreshLabels();
            }
        }

        public void RefreshLocale()
        {
            if (_logo != null)
                _logo.text = SaveLayoutLocale.T("title.logo");
            RefreshLabels();
        }

        public void MoveFocus(int delta)
        {
            _focusIndex = (_focusIndex + delta + 2) % 2;
            RefreshLabels();
        }

        public void SubmitFocused()
        {
            if (_focusIndex == 0)
                StartPressed?.Invoke();
            else
                QuitPressed?.Invoke();
        }

        void RefreshLabels()
        {
            if (_startLabel == null || _quitLabel == null)
                return;

            var start = SaveLayoutLocale.T("title.start_game");
            var quit = SaveLayoutLocale.T("title.quit_game");
            _startLabel.text = _focusIndex == 0
                ? SaveLayoutLocale.T("title.menu_selected", start)
                : start;
            _quitLabel.text = _focusIndex == 1
                ? SaveLayoutLocale.T("title.menu_selected", quit)
                : quit;

            var focused = _focusIndex == 0 ? Color.white : new Color(0.65f, 0.65f, 0.65f);
            var other = _focusIndex == 1 ? Color.white : new Color(0.65f, 0.65f, 0.65f);
            _startLabel.color = focused;
            _quitLabel.color = other;
        }
    }
}
