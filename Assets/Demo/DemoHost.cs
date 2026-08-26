using UnityEngine;

namespace SaveLayout.Demo
{
    /// <summary>
    /// Boots LoadWithRecovery and ticks ProcessPendingSave.
    /// </summary>
    public sealed class DemoHost : MonoBehaviour
    {
        [SerializeField] string productName = "SaveLayoutDemo";
        [SerializeField] float saveCooldownSeconds = 0.5f;

        public SaveLayoutApi Api { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void BootstrapPlayground()
        {
            if (FindFirstObjectByType<DemoHost>() != null)
                return;

            var go = new GameObject("SaveLayoutDemo");
            DontDestroyOnLoad(go);
            go.AddComponent<DemoHost>();
            go.AddComponent<TitleFlow>();
            go.AddComponent<DemoF1Overlay>();
        }

        void Awake()
        {
            Api = new SaveLayoutApi();
            Api.Configure(productName, SaveLayoutConfig.DefaultSlotCount, saveCooldownSeconds);
            var hub = Api.LoadWithRecovery();
            Debug.Log($"[DemoHost] Loaded hub selected={hub.SelectedIndex}; {Api.Diagnose().Summary}");
        }

        void Update()
        {
            Api?.ProcessPendingSave();
        }
    }
}
