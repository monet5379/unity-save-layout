using System.Collections.Generic;

namespace SaveLayout
{
    /// <summary>
    /// All Demo / Editor UI display strings (en + ko).
    /// </summary>
    public static class SaveLayoutStrings
    {
        static readonly Dictionary<string, Entry> Table = new Dictionary<string, Entry>
        {
            // Shared
            { "common.yes", E("Yes (_Dev)", "예 (_Dev)") },
            { "common.no", E("No (Release paths)", "아니오 (릴리스 경로)") },
            { "common.delete", E("Delete", "삭제") },
            { "common.cancel", E("Cancel", "취소") },
            { "common.null", E("(null)", "(null)") },

            // Editor window
            { "editor.window_title", E("Save Layout", "Save Layout") },
            { "editor.config", E("Config", "설정") },
            { "editor.product_name", E("Product Name", "제품 이름") },
            { "editor.cooldown", E("Save Cooldown (s)", "저장 쿨다운 (초)") },
            { "editor.environment", E("Environment", "환경") },
            { "editor.dev_suffix", E("Dev suffix active", "Dev 접미사 사용") },
            { "editor.root", E("Root", "루트") },
            { "editor.canonical_paths", E("Canonical paths", "정본 경로") },
            { "editor.reveal", E("Reveal", "위치 열기") },
            { "editor.delete_file_title", E("Delete file?", "파일을 삭제할까요?") },
            { "editor.open_persistent", E("Open persistentDataPath", "persistentDataPath 열기") },
            { "editor.open_backup", E("Open Backup/", "Backup/ 열기") },
            { "editor.delete_canonical", E("Delete all canonical", "정본 전부 삭제") },
            { "editor.delete_canonical_title", E("Delete canonical saves?", "정본 세이브를 삭제할까요?") },
            { "editor.delete_canonical_body", E("Deletes Meta + Profile0..N + Side (not Backup/).", "Meta + Profile0..N + Side를 삭제합니다 (Backup/ 제외).") },
            { "editor.delete_canonical_backup", E("Delete canonical + Backup", "정본 + Backup 삭제") },
            { "editor.delete_canonical_backup_title", E("Delete saves and Backup?", "세이브와 Backup을 삭제할까요?") },
            { "editor.delete_canonical_backup_body", E("Deletes Meta, Profiles, Side, and Backup/.", "Meta, Profile, Side, Backup/을 삭제합니다.") },
            { "editor.load_diagnose", E("LoadWithRecovery + Diagnose", "LoadWithRecovery + 진단") },
            { "editor.canonical_deleted", E("Canonical files deleted.", "정본 파일을 삭제했습니다.") },
            { "editor.canonical_backup_deleted", E("Canonical + Backup deleted.", "정본과 Backup을 삭제했습니다.") },
            { "editor.hub_selected", E("Hub selected={0}\n{1}", "허브 선택={0}\n{1}") },

            // Demo overlay
            { "demo.title", E("Save Layout Demo (F1 toggle)", "Save Layout 데모 (F1 토글)") },
            { "demo.product_line", E("Product: {0}  DevSuffix: {1}", "제품: {0}  Dev접미사: {1}") },
            { "demo.selected_line", E("Selected: {0}  Pending: {1}", "선택: {0}  Pending: {1}") },
            { "demo.slot_line", E("  Slot {0}: {1}", "  슬롯 {0}: {1}") },
            { "demo.section_slots", E("Slots / Save", "슬롯 / 저장") },
            { "demo.select", E("Select {0}", "선택 {0}") },
            { "demo.save_pending", E("Save (pending)", "저장 (pending)") },
            { "demo.flush_now", E("FlushNow", "즉시 flush") },
            { "demo.reload", E("Reload", "다시 로드") },
            { "demo.section_side", E("Side lane (selected slot)", "Side 레인 (선택 슬롯)") },
            { "demo.side_save", E("SaveSide", "Side 저장") },
            { "demo.side_invalidate", E("InvalidateSide", "Side 무효") },
            { "demo.side_clear", E("ClearSide", "Side 삭제") },
            { "demo.side_corrupt", E("Inject corrupt Side", "손상 Side 주입") },
            { "demo.status.side_saved", E("Saved Side for slot {0} (valid=true).", "슬롯 {0} Side를 저장했습니다 (valid=true).") },
            { "demo.status.side_invalidated", E("Invalidated Side for slot {0}.", "슬롯 {0} Side를 무효화했습니다.") },
            { "demo.status.side_cleared", E("Cleared Side for slot {0}.", "슬롯 {0} Side를 삭제했습니다.") },
            { "demo.status.side_corrupt", E("Injected corrupt Side on slot {0}. Diagnose / TryGetSide.", "슬롯 {0}에 손상 Side를 주입했습니다. Diagnose / TryGetSide.") },
            { "demo.section_scenarios", E("Inject failure scenarios (then Reload)", "실패 시나리오 주입 (이후 Reload)") },
            { "demo.scenario_1", E("1 Empty/Corrupt Profile", "1 빈/손상 Profile") },
            { "demo.scenario_2", E("2 Meta only", "2 Meta만") },
            { "demo.scenario_3", E("3 Nothing on disk", "3 디스크에 없음") },
            { "demo.diagnose", E("Diagnose", "진단") },
            { "demo.status.selected_slot", E("Selected slot {0} and set demo payload.", "슬롯 {0}을(를) 선택하고 데모 페이로드를 설정했습니다.") },
            { "demo.status.save_pending", E("Save pending — waiting for cooldown tick.", "저장 pending — 쿨다운 틱을 기다립니다.") },
            { "demo.status.flushed", E("Flushed selected profile + meta.", "선택 프로필과 Meta를 flush했습니다.") },
            { "demo.status.scenario_1", E("Injected empty P0 + corrupt P1. Press Reload.", "빈 P0 + 손상 P1을 주입했습니다. Reload를 누르세요.") },
            { "demo.status.scenario_2", E("Injected Meta only. Press Reload.", "Meta만 주입했습니다. Reload를 누르세요.") },
            { "demo.status.scenario_3", E("Cleared disk. Press Reload → default hub.", "디스크를 비웠습니다. Reload → 기본 허브.") },

            // Title / slot select (Demo playground)
            { "title.logo", E("SAVE LAYOUT", "SAVE LAYOUT") },
            { "title.start_game", E("START GAME", "게임 시작") },
            { "title.quit_game", E("QUIT GAME", "게임 종료") },
            { "title.select_profile", E("SELECT PROFILE", "프로필 선택") },
            { "title.new_game", E("NEW GAME", "새 게임") },
            { "title.back", E("BACK", "뒤로") },
            { "title.delete", E("DELETE", "삭제") },
            { "title.delete_confirm_title", E("DELETE SAVE?", "세이브를 삭제할까요?") },
            { "title.delete_confirm_body", E("Slot {0} will be cleared.", "슬롯 {0}이(가) 비워집니다.") },
            { "title.yes", E("YES", "예") },
            { "title.no", E("NO", "아니오") },
            { "title.entered", E("ENTERED SLOT {0}", "슬롯 {0} 진입") },
            { "title.back_to_title", E("BACK TO TITLE", "타이틀로") },
            { "title.slot_summary", E("{0}\nPlay count: {1}", "{0}\n플레이 횟수: {1}") },
            { "title.menu_selected", E("« {0} »", "« {0} »") },
        };

        public static string Get(string key, SaveLayoutLang lang)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            if (!Table.TryGetValue(key, out var entry))
                return key;

            return lang == SaveLayoutLang.Korean ? entry.Ko : entry.En;
        }

        static Entry E(string en, string ko) => new Entry(en, ko);

        readonly struct Entry
        {
            public readonly string En;
            public readonly string Ko;

            public Entry(string en, string ko)
            {
                En = en;
                Ko = ko;
            }
        }
    }
}
