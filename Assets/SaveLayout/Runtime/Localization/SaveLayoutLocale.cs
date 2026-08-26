using System;
using UnityEngine;

namespace SaveLayout
{
    /// <summary>
    /// Current UI language, persistence, and lookup. Raises LanguageChanged for immediate UI refresh.
    /// </summary>
    public static class SaveLayoutLocale
    {
        public const string PrefsKey = "SaveLayout.UI.Language";

        static SaveLayoutLang _current;
        static bool _initialized;

        public static event Action LanguageChanged;

        public static SaveLayoutLang Current
        {
            get
            {
                EnsureInitialized();
                return _current;
            }
        }

        public static void SetLanguage(SaveLayoutLang lang)
        {
            EnsureInitialized();
            if (_current == lang)
                return;

            _current = lang;
            PlayerPrefs.SetInt(PrefsKey, (int)lang);
            PlayerPrefs.Save();
            LanguageChanged?.Invoke();
        }

        public static string T(string key) => SaveLayoutStrings.Get(key, Current);

        public static string T(string key, params object[] args)
        {
            var format = T(key);
            if (args == null || args.Length == 0)
                return format;
            try
            {
                return string.Format(format, args);
            }
            catch (FormatException)
            {
                return format;
            }
        }

        static void EnsureInitialized()
        {
            if (_initialized)
                return;

            _initialized = true;
            var stored = PlayerPrefs.GetInt(PrefsKey, (int)SaveLayoutLang.English);
            _current = stored == (int)SaveLayoutLang.Korean
                ? SaveLayoutLang.Korean
                : SaveLayoutLang.English;
        }
    }
}
