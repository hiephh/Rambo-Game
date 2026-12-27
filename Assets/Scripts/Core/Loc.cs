using System.Collections.Generic;

namespace DoiLacHong.Core
{
    public enum Lang { Vi, En }

    /// <summary>Every word the player sees, in Vietnamese and English.</summary>
    public static class Loc
    {
        public static Lang Current = Lang.Vi;

        public static readonly Dictionary<string, string[]> Table = new Dictionary<string, string[]>
        {
            // title and map
            { "tap_start", new[] { "CHẠM ĐỂ BẮT ĐẦU", "TAP TO START" } },
            { "choose_level", new[] { "CHỌN MÀN", "CHOOSE A LEVEL" } },
            { "level", new[] { "Màn", "Level" } },
            { "level1", new[] { "Cổng làng", "Village Gate" } },
            { "level2", new[] { "Đồng lúa chín", "Golden Fields" } },
            { "level3", new[] { "Lũy tre", "Bamboo Grove" } },
            { "level4", new[] { "Trâu máy xung trận", "Iron Buffalo" } },
            { "gear", new[] { "TRANG BỊ", "GEAR" } },
            { "back", new[] { "VỀ", "BACK" } },
            // settings
            { "settings", new[] { "CÀI ĐẶT", "SETTINGS" } },
            { "language", new[] { "Ngôn ngữ", "Language" } },
            { "lang_name", new[] { "Tiếng Việt", "English" } },
            { "music", new[] { "Nhạc", "Music" } },
            { "sound", new[] { "Âm thanh", "Sound" } },
            { "shake", new[] { "Rung màn hình", "Screen shake" } },
            { "hold_time", new[] { "Thời gian giữ để núp", "Hold time to duck" } },
            { "hold0", new[] { "Ngắn", "Short" } },
            { "hold1", new[] { "Vừa", "Medium" } },
            { "hold2", new[] { "Dài", "Long" } },
            { "on", new[] { "Bật", "On" } },
            { "off", new[] { "Tắt", "Off" } },
            { "close", new[] { "XONG", "DONE" } },
            // in a level
            { "infinite", new[] { "VÔ HẠN", "NO LIMIT" } },
            { "hint_jump", new[] { "CHẠM ĐỂ NHẢY QUA HỐ", "TAP TO JUMP THE GAP" } },
            { "hint_auto", new[] { "TÍ TỰ CHẠY, TỰ NGẮM VÀ TỰ BẮN", "TÍ RUNS, AIMS AND SHOOTS ON HIS OWN" } },
            { "hint_duck", new[] { "GIỮ ĐỂ DỪNG VÀ NÚP ĐẠN", "HOLD TO STOP AND DUCK" } },
            { "hint_bomb", new[] { "GIỮ ĐỂ CHỜ BOM RƠI XONG", "HOLD UNTIL THE BOMBS HAVE FALLEN" } },
            { "hint_double", new[] { "CHẠM 2 LẦN: NHẢY ĐÔI", "TAP TWICE: DOUBLE JUMP" } },
            { "hint_shield", new[] { "NHẢY QUA ĐẦU LÍNH KHIÊN", "JUMP OVER THE SHIELD GUARD" } },
            { "hint_mount", new[] { "CHẠM: TRÂU NHẢY. GIỮ: TRÂU DỪNG", "TAP: BUFFALO JUMPS. HOLD: IT STOPS" } },
            { "arena", new[] { "HẠ HẾT ĐỊCH ĐỂ ĐI TIẾP!", "DEFEAT THEM ALL TO MOVE ON!" } },
            { "go", new[] { "ĐI TIẾP!", "GO!" } },
            { "help", new[] { "CỨU VỚI", "HELP" } },
            { "thanks", new[] { "CẢM ƠN!", "THANK YOU!" } },
            { "checkpoint", new[] { "ĐÃ LƯU", "CHECKPOINT" } },
            { "blocked", new[] { "ĐỠ!", "BLOCKED!" } },
            { "paused", new[] { "TẠM DỪNG", "PAUSED" } },
            { "resume", new[] { "CHƠI TIẾP", "RESUME" } },
            { "restart", new[] { "CHƠI LẠI MÀN", "RESTART LEVEL" } },
            { "to_map", new[] { "VỀ BẢN ĐỒ", "BACK TO MAP" } },
            // end of a level
            { "over", new[] { "HẾT TIM RỒI!", "OUT OF HEARTS!" } },
            { "revive", new[] { "CHƠI TIẾP TỪ ĐIỂM LƯU", "CONTINUE FROM CHECKPOINT" } },
            { "revives_left", new[] { "Còn {0} lượt chơi tiếp", "Continues left: {0}" } },
            { "no_revives", new[] { "Đã dùng hết lượt chơi tiếp", "No continues left" } },
            { "clear", new[] { "QUA MÀN!", "LEVEL CLEAR!" } },
            { "star_clear", new[] { "Qua màn", "Level clear" } },
            { "star_villagers", new[] { "Cứu đủ 3 dân làng", "All 3 villagers saved" } },
            { "star_revive", new[] { "Không dùng lượt chơi tiếp", "No continue used" } },
            { "coins_won", new[] { "Xu nhận được", "Coins earned" } },
            { "next", new[] { "MÀN TIẾP", "NEXT LEVEL" } },
            { "demo_end", new[] { "Bạn đã qua cả 4 màn chơi thử!", "You cleared all 4 trial levels!" } },
            // weapons
            { "w_basic", new[] { "Súng cơ bản", "Basic Gun" } },
            { "w_rapid", new[] { "Liên thanh", "Rapid Gun" } },
            { "w_shot", new[] { "Súng hoa cải", "Scatter Gun" } },
            { "w_tube", new[] { "Ống phóng tre", "Bamboo Launcher" } },
            { "w_bow", new[] { "Nỏ liên châu", "Repeating Crossbow" } },
            { "w_fire", new[] { "Súng phun lửa", "Flame Gun" } },
            { "w_phao", new[] { "Súng pháo hoa", "Firework Gun" } },
            { "w_sam", new[] { "Súng sấm Trống Đồng", "Bronze Drum Thunder" } },
            // gear and upgrades
            { "g_non", new[] { "Nón lá thép", "Steel Leaf Hat" } },
            { "g_non_d", new[] { "Đỡ một quả bom rơi trúng đầu mỗi màn", "Stops one falling bomb per level" } },
            { "g_giap", new[] { "Áo giáp tre", "Bamboo Armor" } },
            { "g_giap_d", new[] { "Thêm 1 tim", "One more heart" } },
            { "g_khien", new[] { "Khiên trống đồng", "Bronze Drum Shield" } },
            { "g_khien_d", new[] { "Tự đỡ 1 viên đạn, 10 giây hồi lại", "Blocks 1 bullet every 10 seconds" } },
            { "g_gang", new[] { "Găng đồng", "Bronze Gloves" } },
            { "g_gang_d", new[] { "Chém mạnh hơn", "Stronger slash" } },
            { "g_giay", new[] { "Giày gió", "Wind Shoes" } },
            { "g_giay_d", new[] { "Nhảy cao hơn", "Higher jumps" } },
            { "g_gui", new[] { "Gùi tre", "Bamboo Basket" } },
            { "g_gui_d", new[] { "Mang thêm 2 lựu đạn", "Carry 2 more grenades" } },
            { "g_dh", new[] { "Đồng hồ nam châm", "Magnet Watch" } },
            { "g_dh_d", new[] { "Tự hút xu ở gần", "Pulls in nearby coins" } },
            { "g_dieu", new[] { "Cánh diều", "Kite Wings" } },
            { "g_dieu_d", new[] { "Rơi chậm sau cú nhảy đôi", "Slow fall after a double jump" } },
            { "u_gun", new[] { "Súng cơ bản", "Basic Gun" } },
            { "u_gun_d", new[] { "Mỗi bậc bắn mạnh hơn 8%", "8% more damage per rank" } },
            { "u_nade", new[] { "Lựu đạn quả lựu", "Pomegranate Grenade" } },
            { "u_nade_d", new[] { "Mỗi bậc nổ mạnh hơn 8%", "8% bigger blast per rank" } },
            { "u_skill", new[] { "Nỏ Thần", "Magic Crossbow" } },
            { "u_skill_d", new[] { "Mỗi bậc bắn mạnh hơn 8%", "8% more damage per rank" } },
            { "buy", new[] { "MUA", "BUY" } },
            { "upgrade", new[] { "NÂNG CẤP", "UPGRADE" } },
            { "wear", new[] { "MẶC VÀO", "PUT ON" } },
            { "take_off", new[] { "CỞI RA", "TAKE OFF" } },
            { "worn", new[] { "Đang mặc", "Worn" } },
            { "owned", new[] { "Đã có", "Owned" } },
            { "rank", new[] { "Bậc", "Rank" } },
            { "max_rank", new[] { "ĐÃ TỐI ĐA", "MAX RANK" } },
        };

        public static string T(string key) => Table[key][(int)Current];
    }
}
