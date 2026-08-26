using System.Collections.Generic;

namespace SaveLayout
{
    /// <summary>
    /// Optional Korean overlays for Editor / demo / title UI.
    /// Delete this file (and the Korean branch in <see cref="SaveLayoutStrings.Get"/>) if unused.
    /// </summary>
    public static class SaveLayoutStringsKo
    {
        static readonly Dictionary<string, string> Table = new Dictionary<string, string>
        {
            // Shared
            { "common.yes", "예 (_Dev)" },
            { "common.no", "아니오 (릴리스 경로)" },
            { "common.delete", "삭제" },
            { "common.cancel", "취소" },
            { "common.null", "(null)" },

            // Editor window
            { "editor.window_title", "Save Layout" },
            { "editor.config", "설정" },
            { "editor.product_name", "제품 이름" },
            { "editor.cooldown", "저장 쿨다운 (초)" },
            { "editor.environment", "환경" },
            { "editor.dev_suffix", "Dev 접미사 사용" },
            { "editor.root", "루트" },
            { "editor.canonical_paths", "정본 경로" },
            { "editor.reveal", "위치 열기" },
            { "editor.delete_file_title", "파일을 삭제할까요?" },
            { "editor.open_persistent", "persistentDataPath 열기" },
            { "editor.open_backup", "Backup/ 열기" },
            { "editor.delete_canonical", "정본 전부 삭제" },
            { "editor.delete_canonical_title", "정본 세이브를 삭제할까요?" },
            { "editor.delete_canonical_body", "Meta + Profile0..N + Side를 삭제합니다 (Backup/ 제외)." },
            { "editor.delete_canonical_backup", "정본 + Backup 삭제" },
            { "editor.delete_canonical_backup_title", "세이브와 Backup을 삭제할까요?" },
            { "editor.delete_canonical_backup_body", "Meta, Profile, Side, Backup/을 삭제합니다." },
            { "editor.load_diagnose", "LoadWithRecovery + 진단" },
            { "editor.canonical_deleted", "정본 파일을 삭제했습니다." },
            { "editor.canonical_backup_deleted", "정본과 Backup을 삭제했습니다." },
            { "editor.hub_selected", "허브 선택={0}\n{1}" },

            // Demo overlay
            { "demo.title", "Save Layout 데모 (F1 토글)" },
            { "demo.product_line", "제품: {0}  Dev접미사: {1}" },
            { "demo.selected_line", "선택: {0}  Pending: {1}" },
            { "demo.slot_line", "  슬롯 {0}: {1}" },
            { "demo.section_slots", "슬롯 / 저장" },
            { "demo.tab_slots", "슬롯 / 저장" },
            { "demo.tab_side", "사이드 레인" },
            { "demo.tab_scenarios", "실패 시나리오" },
            { "demo.select", "선택 {0}" },
            { "demo.hint.select", "슬롯을 선택하고 데모 페이로드를 메모리에 심습니다." },
            { "demo.save_pending", "저장 (pending)" },
            { "demo.hint.save_pending", "Main+Meta 저장을 pending에 넣습니다. 호스트가 ProcessPendingSave를 틱해야 합니다." },
            { "demo.flush_now", "즉시 flush" },
            { "demo.hint.flush_now", "선택 Main + Meta를 쿨다운 없이 즉시 디스크에 씁니다." },
            { "demo.reload", "다시 로드" },
            { "demo.hint.reload", "LoadWithRecovery 후 진단 요약을 표시합니다." },
            { "demo.section_side", "Side 레인 (선택 슬롯)" },
            { "demo.side_save", "Side 저장" },
            { "demo.hint.side_save", "선택 슬롯 Side를 즉시 저장합니다 (valid=true)." },
            { "demo.side_invalidate", "Side 무효" },
            { "demo.hint.side_invalidate", "Side 파일은 두고 valid=false로 표시합니다." },
            { "demo.side_clear", "Side 삭제" },
            { "demo.hint.side_clear", "선택 슬롯의 Side 파일을 삭제합니다." },
            { "demo.side_corrupt", "손상 Side 주입" },
            { "demo.hint.side_corrupt", "손상 Side JSON을 써 백업·격리 복구를 시험합니다." },
            { "demo.status.side_saved", "슬롯 {0} Side를 저장했습니다 (valid=true)." },
            { "demo.status.side_invalidated", "슬롯 {0} Side를 무효화했습니다." },
            { "demo.status.side_cleared", "슬롯 {0} Side를 삭제했습니다." },
            { "demo.status.side_corrupt", "슬롯 {0}에 손상 Side를 주입했습니다. Diagnose / TryGetSide." },
            { "demo.section_scenarios", "실패 시나리오 주입 (이후 Reload)" },
            { "demo.scenario_1", "1 빈/손상 Profile" },
            { "demo.hint.scenario_1", "기준 세이브 후 빈 P0 + 손상 P1. Reload를 누르세요." },
            { "demo.scenario_2", "2 Meta만" },
            { "demo.hint.scenario_2", "디스크에 Meta만 남깁니다. Reload를 누르세요." },
            { "demo.scenario_3", "3 디스크에 없음" },
            { "demo.hint.scenario_3", "정본을 비웁니다. Reload 시 기본 허브." },
            { "demo.open_save_folder", "세이브 폴더 열기" },
            { "demo.hint.open_save_folder", "OS 탐색기에서 persistentDataPath를 엽니다." },
            { "demo.status.open_save_folder", "세이브 폴더를 열었습니다:\n{0}" },
            { "demo.diagnose", "진단" },
            { "demo.hint.diagnose", "허브·경로·유효성 요약을 아래에 표시합니다." },
            { "demo.status.selected_slot", "슬롯 {0}을(를) 선택하고 데모 페이로드를 설정했습니다." },
            { "demo.status.save_pending", "저장 pending — 쿨다운 틱을 기다립니다." },
            { "demo.status.flushed", "선택 프로필과 Meta를 flush했습니다." },
            { "demo.status.scenario_1", "빈 P0 + 손상 P1을 주입했습니다. Reload를 누르세요." },
            { "demo.status.scenario_2", "Meta만 주입했습니다. Reload를 누르세요." },
            { "demo.status.scenario_3", "디스크를 비웠습니다. Reload → 기본 허브." },

            // Title / slot select (Demo playground)
            { "title.logo", "SAVE LAYOUT" },
            { "title.start_game", "게임 시작" },
            { "title.quit_game", "게임 종료" },
            { "title.select_profile", "프로필 선택" },
            { "title.new_game", "새 게임" },
            { "title.back", "뒤로" },
            { "title.delete", "삭제" },
            { "title.delete_confirm_title", "세이브를 삭제할까요?" },
            { "title.delete_confirm_body", "슬롯 {0}이(가) 비워집니다." },
            { "title.yes", "예" },
            { "title.no", "아니오" },
            { "title.entered", "슬롯 {0} 진입" },
            { "title.entered_detail", "{0}\nLv {1}  Gold {2}  플레이 {3}\n최고 스테이지: {4}\nSide: {5}" },
            { "title.run_start", "런 시작" },
            { "title.run_loot", "루트 +100" },
            { "title.run_give_up", "포기" },
            { "title.run_die", "사망" },
            { "title.back_to_title", "타이틀로" },
            { "title.slot_summary", "{0}\nLv {1} · 플레이 {2}" },
            { "title.side_none", "(없음)" },
            { "title.side_invalid", "{0} (무효)" },
            { "title.side_valid", "{0} · 런 골드 {1}" },
            { "title.menu_selected", "« {0} »" },
        };

        public static bool TryGet(string key, out string value) => Table.TryGetValue(key, out value);
    }
}
