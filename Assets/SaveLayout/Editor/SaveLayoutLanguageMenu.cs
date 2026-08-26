using UnityEditor;

namespace SaveLayout.Editor
{
    public static class SaveLayoutLanguageMenu
    {
        const string EnglishPath = "Tools/Save Layout/Language/English";
        const string KoreanPath = "Tools/Save Layout/Language/한국어";

        [MenuItem(EnglishPath, false, 100)]
        public static void SetEnglish()
        {
            SaveLayoutLocale.SetLanguage(SaveLayoutLang.English);
        }

        [MenuItem(EnglishPath, true)]
        public static bool SetEnglishValidate()
        {
            Menu.SetChecked(EnglishPath, SaveLayoutLocale.Current == SaveLayoutLang.English);
            return true;
        }

        [MenuItem(KoreanPath, false, 101)]
        public static void SetKorean()
        {
            SaveLayoutLocale.SetLanguage(SaveLayoutLang.Korean);
        }

        [MenuItem(KoreanPath, true)]
        public static bool SetKoreanValidate()
        {
            Menu.SetChecked(KoreanPath, SaveLayoutLocale.Current == SaveLayoutLang.Korean);
            return true;
        }
    }
}
