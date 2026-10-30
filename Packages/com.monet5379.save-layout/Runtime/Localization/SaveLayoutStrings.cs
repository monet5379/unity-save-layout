using System.Collections.Generic;

namespace SaveLayout
{
    /// <summary>
    /// Package / demo UI display strings (English).
    /// Optional Korean: <c>SaveLayoutStrings.Ko.cs</c>.
    /// </summary>
    public static class SaveLayoutStrings
    {
        static readonly Dictionary<string, string> En = new Dictionary<string, string>
        {
            // Shared
            { "common.yes", "Yes (_Dev)" },
            { "common.no", "No (Release paths)" },
            { "common.delete", "Delete" },
            { "common.cancel", "Cancel" },
            { "common.null", "(null)" },

            // Editor window
            { "editor.window_title", "Save Layout" },
            { "editor.language", "Language" },
            { "editor.lang.english", "English" },
            { "editor.lang.korean", "Korean" },
            { "editor.config", "Config" },
            { "editor.product_name", "Product Name" },
            { "editor.cooldown", "Save Cooldown (s)" },
            { "editor.environment", "Environment" },
            { "editor.dev_suffix", "Dev suffix active" },
            { "editor.root", "Root" },
            { "editor.canonical_paths", "Canonical paths" },
            { "editor.reveal", "Reveal" },
            { "editor.delete_file_title", "Delete file?" },
            { "editor.open_persistent", "Open persistentDataPath" },
            { "editor.open_backup", "Open Backup/" },
            { "editor.delete_canonical", "Delete all canonical" },
            { "editor.delete_canonical_title", "Delete canonical saves?" },
            { "editor.delete_canonical_body", "Deletes Meta + Profile0..N + Side (not Backup/)." },
            { "editor.delete_canonical_backup", "Delete canonical + Backup" },
            { "editor.delete_canonical_backup_title", "Delete saves and Backup?" },
            { "editor.delete_canonical_backup_body", "Deletes Meta, Profiles, Side, and Backup/." },
            { "editor.load_diagnose", "LoadWithRecovery + Diagnose" },
            { "editor.canonical_deleted", "Canonical files deleted." },
            { "editor.canonical_backup_deleted", "Canonical + Backup deleted." },
            { "editor.hub_selected", "Hub selected={0}\n{1}" },

            // Runtime logs
            { "log.no_disk_data", "[SaveLayout] No disk data; created default hub." },
            { "log.meta_empty", "[SaveLayout] Meta file empty; rewriting defaults (profiles untouched)." },
            { "log.meta_null_deserialize", "[SaveLayout] Meta deserialize null; rewriting defaults." },
            { "log.meta_corrupt", "[SaveLayout] Meta corrupt ({0}); rewriting defaults." },
            { "log.meta_rewrite_failed", "[SaveLayout] Failed to rewrite Meta defaults: {0}" },
            { "log.profile_bad", "[SaveLayout] Profile {0} {1}; backing up and nulling slot." },
            { "log.profile_backup_failed", "[SaveLayout] Backup failed for profile {0}: {1}" },
            { "log.side_bad", "[SaveLayout] Side {0} {1}; backing up and clearing side." },
            { "log.side_backup_failed", "[SaveLayout] Backup failed for side {0}: {1}" },
            { "log.backup_profile_delete_failed", "[SaveLayout] Backed up profile {0} but failed to delete source: {1}" },
            { "log.backup_side_delete_failed", "[SaveLayout] Backed up side {0} but failed to delete source: {1}" },
            { "log.atomic_delete_temp_failed", "[SaveLayout] Failed to delete replace backup temp: {0}" },
            { "log.editor_prefix", "[SaveLayout Editor]" },

            { "reason.empty", "empty" },
            { "reason.corrupt_generic", "corrupt" },
            { "reason.empty_content", "empty content" },
            { "reason.null_deserialize", "null deserialize" },
            { "reason.read_failed", "read failed: {0}" },
            { "reason.corrupt_detail", "corrupt: {0}" },
            { "reason.unknown", "unknown" },

            { "status.Missing", "Missing" },
            { "status.Ok", "Ok" },
            { "status.Empty", "Empty" },
            { "status.Corrupt", "Corrupt" },
            { "status.NullInMemory", "NullInMemory" },

            { "diagnose.summary_meta", "Meta={0} selected={1}" },
            { "diagnose.summary_slot", " | P{0}={1} {2}" },
            { "diagnose.side_ok", "side={0}(v={1})" },
            { "diagnose.side_other", "side={0}" },

            // Demo overlay
            { "demo.title", "Save Layout Demo (F1 toggle)" },
            { "demo.product_line", "Product: {0}  DevSuffix: {1}" },
            { "demo.selected_line", "Selected: {0}  Pending: {1}" },
            { "demo.slot_line", "  Slot {0}: {1}" },
            { "demo.section_slots", "Slots / Save" },
            { "demo.tab_slots", "Slots / Save" },
            { "demo.tab_side", "Side lane" },
            { "demo.tab_scenarios", "Failure scenarios" },
            { "demo.select", "Select {0}" },
            { "demo.hint.select", "Select slot and seed a demo payload (in memory)." },
            { "demo.save_pending", "Save (pending)" },
            { "demo.hint.save_pending", "Queue Main+Meta save; host must tick ProcessPendingSave." },
            { "demo.flush_now", "FlushNow" },
            { "demo.hint.flush_now", "Write selected Main + Meta to disk now (no cooldown)." },
            { "demo.reload", "Reload" },
            { "demo.hint.reload", "LoadWithRecovery, then show Diagnose summary." },
            { "demo.section_side", "Side lane (selected slot)" },
            { "demo.side_save", "SaveSide" },
            { "demo.hint.side_save", "Write Side for the selected slot (valid=true, immediate)." },
            { "demo.side_invalidate", "InvalidateSide" },
            { "demo.hint.side_invalidate", "Keep Side file but set valid=false." },
            { "demo.side_clear", "ClearSide" },
            { "demo.hint.side_clear", "Delete the Side file for the selected slot." },
            { "demo.side_corrupt", "Inject corrupt Side" },
            { "demo.hint.side_corrupt", "Write bad Side JSON to test backup/isolation." },
            { "demo.status.side_saved", "Saved Side for slot {0} (valid=true)." },
            { "demo.status.side_invalidated", "Invalidated Side for slot {0}." },
            { "demo.status.side_cleared", "Cleared Side for slot {0}." },
            { "demo.status.side_corrupt", "Injected corrupt Side on slot {0}. Diagnose / TryGetSide." },
            { "demo.section_scenarios", "Inject failure scenarios (then Reload)" },
            { "demo.scenario_1", "1 Empty/Corrupt Profile" },
            { "demo.hint.scenario_1", "Seed baseline, then empty P0 + corrupt P1. Press Reload." },
            { "demo.scenario_2", "2 Meta only" },
            { "demo.hint.scenario_2", "Leave Meta only on disk. Press Reload." },
            { "demo.scenario_3", "3 Nothing on disk" },
            { "demo.hint.scenario_3", "Clear canonical files → default hub on Reload." },
            { "demo.open_save_folder", "Open save folder" },
            { "demo.hint.open_save_folder", "Reveal persistentDataPath in the OS file browser." },
            { "demo.status.open_save_folder", "Opened save folder:\n{0}" },
            { "demo.diagnose", "Diagnose" },
            { "demo.hint.diagnose", "Print hub / path / validity summary below." },
            { "demo.status.selected_slot", "Selected slot {0} and set demo payload." },
            { "demo.status.save_pending", "Save pending — waiting for cooldown tick." },
            { "demo.status.flushed", "Flushed selected profile + meta." },
            { "demo.status.scenario_1", "Injected empty P0 + corrupt P1. Press Reload." },
            { "demo.status.scenario_2", "Injected Meta only. Press Reload." },
            { "demo.status.scenario_3", "Cleared disk. Press Reload → default hub." },

            // Title / slot select (Demo playground)
            { "title.logo", "SAVE LAYOUT" },
            { "title.start_game", "START GAME" },
            { "title.quit_game", "QUIT GAME" },
            { "title.select_profile", "SELECT PROFILE" },
            { "title.new_game", "NEW GAME" },
            { "title.back", "BACK" },
            { "title.delete", "DELETE" },
            { "title.delete_confirm_title", "DELETE SAVE?" },
            { "title.delete_confirm_body", "Slot {0} will be cleared." },
            { "title.yes", "YES" },
            { "title.no", "NO" },
            { "title.entered", "ENTERED SLOT {0}" },
            { "title.entered_detail", "{0}\nLv {1}  Gold {2}  Plays {3}\nHighest: {4}\nSide: {5}" },
            { "title.run_start", "START RUN" },
            { "title.run_loot", "LOOT +100" },
            { "title.run_give_up", "GIVE UP" },
            { "title.run_die", "DIE" },
            { "title.back_to_title", "BACK TO TITLE" },
            { "title.slot_summary", "{0}\nLv {1} · Plays {2}" },
            { "title.side_none", "(none)" },
            { "title.side_invalid", "{0} (invalid)" },
            { "title.side_valid", "{0} · run gold {1}" },
            { "title.menu_selected", "« {0} »" },
        };

        public static string Get(string key, SaveLayoutLang lang)
        {
            if (string.IsNullOrEmpty(key))
                return string.Empty;

            // Remove this branch if you delete SaveLayoutStrings.Ko.cs
            if (lang == SaveLayoutLang.Korean
                && SaveLayoutStringsKo.TryGet(key, out var ko))
                return ko;

            if (En.TryGetValue(key, out var en))
                return en;

            return key;
        }
    }
}
