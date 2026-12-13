using System;
using System.IO;
using UnityEngine;

[Serializable]
public class Inventory
{
    public bool Sword01, KeyForest, Stone01, Stone02, Stone03;
    public int potions;
    public int Count => (Stone01 ? 1 : 0) + (Stone02 ? 1 : 0) + (Stone03 ? 1 : 0);
    public bool Add(string id)
    {
        switch (id)
        {
            case "Potion01": potions++; break;
            case "Sword01" when !Sword01: Sword01 = true; break;
            case "KeyForest" when !KeyForest: KeyForest = true; break;
            case "Stone01" when !Stone01: Stone01 = true; break;
            case "Stone02" when !Stone02: Stone02 = true; break;
            case "Stone03" when !Stone03: Stone03 = true; break;
            default: return false;
        }
        return true;
    }
}

[Serializable]
public class SaveData
{
    public int version = 1, hp = 5;
    public string scene = "Village";
    public Inventory bag = new Inventory();
    public bool forestOpen, puzzleSolved, miniDefeated, bossDefeated, sealedTemple;

    // Only the entrance of a level can be saved. Never retain references to a live bag.
    public SaveData Copy() => JsonUtility.FromJson<SaveData>(JsonUtility.ToJson(this));
    public static string PathName => Path.Combine(Application.persistentDataPath, "temple-checkpoint-v1.json");
    public static SaveData Read()
    {
        try
        {
            if (!File.Exists(PathName)) return null;
            var s = JsonUtility.FromJson<SaveData>(File.ReadAllText(PathName));
            if (s == null || s.version != 1 || s.hp < 1 || s.hp > 5 || s.bag == null ||
                s.bag.potions < 0 || s.bag.potions > 10 || s.bag.KeyForest || s.bossDefeated || s.sealedTemple) return null;
            int i = Array.IndexOf(new[]{"Village","Forest","Ruins","Temple"}, s.scene);
            if (i < 0 || s.bag.Sword01 != (i >= 1) || s.bag.Stone01 != (i >= 2) ||
                s.forestOpen != (i >= 2) || s.puzzleSolved != (i == 3) || s.miniDefeated != (i == 3) ||
                s.bag.Stone02 != (i == 3) || s.bag.Stone03 != (i == 3)) return null;
            return s;
        }
        catch (Exception) { return null; }
    }
    public bool Write()
    {
        try
        {
            string tmp = PathName + ".tmp";
            File.WriteAllText(tmp, JsonUtility.ToJson(this, true));
            if (File.Exists(PathName)) File.Replace(tmp, PathName, null);
            else File.Move(tmp, PathName);
            return true;
        }
        catch (Exception) { return false; }
    }
}
