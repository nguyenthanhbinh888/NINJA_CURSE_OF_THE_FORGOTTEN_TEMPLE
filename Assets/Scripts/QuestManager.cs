public static class QuestManager
{
    public static string Goal(SaveData s)
    {
        var bag = s.bag;
        switch (s.scene)
        {
            case "Village": return bag.Sword01 ? "Qua cổng phía bắc để vào rừng" : "Gặp trưởng làng ở sân giữa";
            case "Forest":
                if (!bag.KeyForest) return "Tìm chìa khóa ở phía tây";
                if (!bag.Stone01) return "Lấy linh thạch ở phía đông";
                return "Mở cổng phía bắc vào tàn tích";
            case "Ruins":
                if (!s.puzzleSolved) return "Đọc bia đá và bật ba công tắc";
                if (!bag.Stone02) return "Lấy linh thạch sau cửa đá";
                if (!s.miniDefeated) return "Hạ Quỷ Một Mắt";
                if (!bag.Stone03) return "Nhặt linh thạch của Quỷ Một Mắt";
                return "Qua cổng phía bắc vào đền";
            default: return s.bossDefeated ? "Kích hoạt bệ phong ấn ở phía bắc" : "Đánh bại Huyết Võ Sĩ";
        }
    }
    public static string Area(string scene) => scene switch
    {
        "Village" => "LÀNG TRÚC", "Forest" => "RỪNG SƯƠNG", "Ruins" => "TÀN TÍCH", _ => "ĐỀN CỔ"
    };
}

public class PuzzleManager
{
    readonly int[] sequence = {2,1,3};
    public int Step {get; private set;}
    public bool Press(int number)
    {
        if (Step >= sequence.Length) return false;
        if (number != sequence[Step]) { Step = 0; return false; }
        Step++;
        return true;
    }
    public bool Lit(int number)
    {
        for (int i = 0; i < Step; ++i) if (sequence[i] == number) return true;
        return false;
    }
}
