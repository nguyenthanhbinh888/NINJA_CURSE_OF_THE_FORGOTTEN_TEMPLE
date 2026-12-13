using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public enum ScreenState { Menu, Guide, Playing, Dialogue, Inventory, Paused, GameOver, Victory, Loading }

[DefaultExecutionOrder(-100)]
public class GameManager : MonoBehaviour
{
    public static GameManager Current {get; private set;}
    public static bool Playing => Current && Current.State == ScreenState.Playing;
    public static bool HasSword => Current && Current.data != null && Current.data.bag.Sword01;
    public static void Sound(string id)
    {
        GameAudio.Play(id);
        if (Current && Current.cam && (id=="hurt" || id=="hit"))
            Current.cam.kick = id=="hurt" ? .15f : .065f;
    }
    public UIController ui;
    public Health hero;
    public FollowCamera cam;
    public WorldPoint drop;
    public SaveData data;
    public ScreenState State {get; private set;}
    public WorldPoint near {get; private set;}
    public EnemyAI boss {get; private set;}
    public bool CanContinue => checkpoint != null;
    readonly PuzzleManager puzzle = new PuzzleManager();
    static SaveData checkpoint;
    WorldPoint[] points;
    WorldPoint puzzleDoor, battleDoor;
    string[] dialogue;
    int line;
    bool grant;
    bool arenaClosed, loading;
    string area;
    public string Speaker {get; private set;}
    public string Sentence => dialogue[line];

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSession() { checkpoint = null; Current = null; Time.timeScale = 1; }

    void Awake()
    {
        Current = this;
        area = gameObject.scene.name;
        points = FindObjectsByType<WorldPoint>();
        foreach (var p in points)
        {
            if (p.id=="PuzzleDoor") puzzleDoor=p;
            if (p.id=="Arena") battleDoor=p;
        }
    }
    void Start()
    {
        ui.Init(this);
        GameAudio.Music(area);
        if (area == "MainMenu")
        {
            checkpoint ??= SaveData.Read();
            Change(ScreenState.Menu);
            return;
        }
        if (checkpoint == null || checkpoint.scene != area)
        {
            // Opening a level directly for editing never overwrites the disk save.
            checkpoint = new SaveData {scene=area};
            checkpoint.bag.Sword01 = area!="Village";
            checkpoint.forestOpen = checkpoint.bag.Stone01 = area=="Ruins" || area=="Temple";
            checkpoint.bag.Stone02 = checkpoint.bag.Stone03 = checkpoint.miniDefeated =
                checkpoint.puzzleSolved = area=="Temple";
        }
        data = checkpoint.Copy();
        hero.SetHP(data.hp);
        hero.Changed += (hp, max)=>data.hp=hp;
        if (battleDoor) battleDoor.Activate(true);
        Change(ScreenState.Playing);

    }

    public void Change(ScreenState state)
    {
        State = state;
        Time.timeScale = state == ScreenState.Playing || state == ScreenState.Menu || state == ScreenState.Loading ? 1 : 0;
        ui.Render();
    }

    public void NewGame() => Load(new SaveData(), true);
    public void Retry() => Load(checkpoint,false);
    public void MainMenu() => Load(null,false);
    void Load(SaveData incoming, bool save)
    {
        if (loading) return;
        loading = true;
        if (incoming != null)
        {
            checkpoint = incoming.Copy();
            if (save && !checkpoint.Write()) ui.Toast("Không ghi được tệp. Điểm lưu chỉ có trong phiên này.");
        }
        Change(ScreenState.Loading);
        SceneManager.LoadSceneAsync(incoming == null ? "MainMenu" : incoming.scene);
    }
    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Update()
    {
        if (loading) return;
        var k = Keyboard.current;
        if (Playing)
        {
            if (battleDoor && !arenaClosed && !data.bossDefeated && hero.transform.position.y > -4.5f)
            {
                battleDoor.Activate(false);
                arenaClosed = true;
            }
            near = null;
            float best = float.PositiveInfinity;
            foreach (var p in points)
            {
                if (!p || !p.isActiveAndEnabled || string.IsNullOrEmpty(p.prompt) || p.pickup) continue;
                float d = (p.transform.position - hero.transform.position).sqrMagnitude;
                if (d <= p.radius * p.radius && d < best) { near=p; best=d; }
            }
            if (k == null) return;
            if (k.escapeKey.wasPressedThisFrame) { Sound("menu"); Change(ScreenState.Paused); }
            else if (k.iKey.wasPressedThisFrame) { Sound("bag"); Change(ScreenState.Inventory); }
            else if (k.qKey.wasPressedThisFrame) UsePotion();
            else if (k.eKey.wasPressedThisFrame && near) Interact(near);
            else if (k.spaceKey.wasPressedThisFrame && !HasSword) ui.Toast("Hãy nhận kiếm từ trưởng làng.");
            return;
        }
        if (k == null) return;
        bool esc = k.escapeKey.wasPressedThisFrame;
        if (State == ScreenState.Dialogue)
        {
            if (k.eKey.wasPressedThisFrame || k.enterKey.wasPressedThisFrame) NextLine();
        }
        else if (State == ScreenState.Inventory)
        {
            if (esc || k.iKey.wasPressedThisFrame) Change(ScreenState.Playing);
            else if (k.qKey.wasPressedThisFrame) UsePotion();
        }
        else if (esc && State == ScreenState.Guide) Change(ScreenState.Menu);
        else if (esc && State == ScreenState.Paused) Change(ScreenState.Playing);
        else if (State == ScreenState.GameOver && k.rKey.wasPressedThisFrame) Retry();
    }

    public void UsePotion()
    {
        if (State != ScreenState.Inventory && !Playing) return;
        if (data.bag.potions == 0) { ui.Toast("Bạn đã hết thuốc."); return; }
        if (!hero.Heal(2)) { ui.Toast("Máu đã đầy."); return; }
        data.bag.potions--;
        Sound("potion");
        if (!Playing) ui.Render();
        ui.Toast("Đã dùng một bình thuốc.");
    }
    public void Collect(WorldPoint p)
    {
        if (!Playing || !p.gameObject.activeInHierarchy || !data.bag.Add(p.id)) return;
        p.gameObject.SetActive(false);
        Sound(p.id=="Potion01" ? "potion" : p.id=="KeyForest" ? "key" : "stone");
        ui.Toast(p.prompt);
    }

    void Talk(string speaker, bool reward, params string[] text)
    {
        Speaker=speaker;
        grant=reward;
        dialogue=text;
        line=0;
        Sound("dialogue");
        Change(ScreenState.Dialogue);
    }
    public void NextLine()
    {
        if (State != ScreenState.Dialogue) return;
        if (++line < dialogue.Length) { Sound("dialogue"); ui.Render(); return; }
        Change(ScreenState.Playing);
        if (grant && data.bag.Add("Sword01"))
        {
            Sound("key");
            ui.Toast("Đã nhận kiếm   •   Giữ Space để chém");
            if (near && near.marker) near.marker.SetActive(false);
        }
    }

    public void Interact(WorldPoint p)
    {
        if (!Playing || !p || !p.isActiveAndEnabled) return;
        var bag = data.bag;
        switch (p.id)
        {
            case "Elder":
                if (!bag.Sword01) Talk("Trưởng làng", true,
                    "Phong ấn đền cổ đã vỡ. Chỉ có ba viên linh thạch mới ngăn được lời nguyền.",
                    "Hãy cầm lấy thanh kiếm này. Qua cổng phía bắc, tìm chìa khóa bên trái và viên đá đầu tiên bên phải khu rừng.");
                else Talk("Trưởng làng", false, "Theo đường lên phía bắc. Nhớ mang theo bình thuốc ở phía đông làng.");
                break;
            case "Sign":
                Talk("Bia đá",false,"Đọc các ấn từ trái sang phải là 1, 2, 3. Hãy đánh thức ấn giữa trước, rồi ấn trái, cuối cùng mới đến ấn phải.");
                break;
            case "Switch":
                if (data.puzzleSolved) { ui.Toast("Cửa đá đã mở."); return; }
                bool ok = puzzle.Press(p.number);
                foreach (var q in points) if (q && q.id=="Switch") q.Activate(puzzle.Lit(q.number));
                if (puzzle.Step == 3)
                {
                    data.puzzleSolved=true;
                    puzzleDoor.Activate(true);
                    puzzleDoor.prompt="";
                    Sound("door"); ui.Toast("Ba ấn đã sáng. Cửa đá mở!");
                }
                else
                {
                    Sound(ok ? "switch" : "wrong");
                    ui.Toast(ok ? $"Đã bật {puzzle.Step} / 3 công tắc" : "Sai thứ tự. Các công tắc đã tắt.");
                }
                break;
            case "PuzzleDoor": Denied("Hãy đọc bia đá và bật ba công tắc."); break;
            case "Exit":
                if (!bag.Sword01) { Denied("Hãy nhận kiếm từ trưởng làng trước."); return; }
                if (area=="Forest")
                {
                    if (!bag.KeyForest) { Denied("Thiếu chìa khóa ở phía tây."); return; }
                    if (!bag.Stone01) { Denied("Còn thiếu linh thạch ở phía đông."); return; }
                    data.forestOpen = true;
                    bag.KeyForest=false;
                }
                if (area=="Ruins" && (bag.Count!=3 || !data.miniDefeated || !data.puzzleSolved))
                { Denied("Cần đủ ba linh thạch để vào đền."); return; }
                p.Activate(true);
                Sound("door");
                data.scene=area=="Village" ? "Forest" : area=="Forest" ? "Ruins" : "Temple";
                Load(data,true);
                break;
            case "Seal":
                if (!data.bossDefeated || bag.Count!=3) { Denied("Cần hạ Huyết Võ Sĩ và có đủ ba linh thạch."); return; }
                data.sealedTemple=true;
                Sound("seal"); GameAudio.Music("Victory");
                Change(ScreenState.Victory);
                break;
        }
    }
    void Denied(string message) { Sound("wrong"); ui.Toast(message); }
    public static void BossStarted(EnemyAI enemy)
    {
        if (!Playing) return;
        Current.boss=enemy;
        GameAudio.Music("Battle");
    }
    public static void EnemyKilled(EnemyAI enemy)
    {
        if (!Current || enemy.Kind=="Enemy") return;
        var g=Current;
        g.boss=null;
        if (enemy.Kind=="MiniBoss")
        {
            g.data.miniDefeated=true;
            g.drop.transform.position=enemy.transform.position;
            g.drop.gameObject.SetActive(true);
            g.ui.Toast("Quỷ Một Mắt đã đánh rơi linh thạch!");
        }
        else
        {
            g.data.bossDefeated=true;
            g.battleDoor.Activate(true);
            g.ui.Toast("Tiến đến bệ đá để khôi phục phong ấn.");
        }
        GameAudio.Music(g.area);
    }
    public static void PlayerDied()
    {
        if (!Playing) return;
        Current.Change(ScreenState.GameOver);
        GameAudio.Music("GameOver");
    }
}


