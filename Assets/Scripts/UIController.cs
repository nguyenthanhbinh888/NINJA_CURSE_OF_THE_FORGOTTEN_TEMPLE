using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UIController : MonoBehaviour
{
    public Sprite[] icons;
    public Texture2D landscape, title;
    GameManager g;
    Font font;
    RectTransform root, bar;
    Text objective, count, tip, toast, bossLabel, potionText;
    Image[] hearts;
    GameObject notice, hint, bossPlate;
    float toastUntil;
    string lastGoal;
    int lastCount, lastPotions;
    RectTransform[] fireflies;
    static Color C(string rgb) { ColorUtility.TryParseHtmlString("#"+rgb,out var c); return c; }
    static readonly Color Ink=C("081327F6"), Gold=C("FFD380"), Cream=C("FFF2CD"), Mint=C("75E3C4"), Red=C("CF413D");
    public void Init(GameManager owner)
    {
        g=owner;
        font=Font.CreateDynamicFontFromOSFont(new[]{"Arial","Segoe UI","DejaVu Sans"},32);
        if (!font) font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
    }

    RectTransform Place(Transform parent, string id, float x,float y,float w,float h)
    {
        var rt=new GameObject(id,typeof(RectTransform)).GetComponent<RectTransform>();
        rt.SetParent(parent,false);
        rt.sizeDelta=new Vector2(w,h);
        rt.anchoredPosition=new Vector2(x,y);
        return rt;
    }
    Image Box(Transform parent,float x,float y,float w,float h,Color c,Sprite icon=null)
    {
        var i=Place(parent,icon?icon.name:"Line",x,y,w,h).gameObject.AddComponent<Image>();
        i.color=c; i.raycastTarget=false;
        if(icon) { i.sprite=icon; i.preserveAspect=true; }
        return i;
    }
    Text Label(Transform parent,string s,float x,float y,float w,int size,Color c,TextAnchor align=TextAnchor.MiddleCenter,float h=0)
    {
        var t=Place(parent,"Label",x,y,w,h>0?h:size*1.65f).gameObject.AddComponent<Text>();
        t.font=font; t.fontSize=size; t.fontStyle=FontStyle.Bold;
        t.alignment=align; t.color=c; t.text=s; t.raycastTarget=false;
        t.verticalOverflow=VerticalWrapMode.Overflow;
        return t;
    }
    RectTransform Panel(float x,float y,float w,float h)
    {
        var p=Place(root,"Panel",x,y,w,h);
        Box(p,0,-6,w+8,h+8,C("060C19D4"));
        Box(p,0,0,w,h,C("947556"));
        Box(p,0,0,w-6,h-6,Ink);
        Box(p,-w/2+3,h/2-3,17,6,Gold);
        Box(p,w/2-3,-h/2+3,17,6,Gold);
        return p;
    }
    void Diamond(Transform p,float x,float y,int side,Color color)
    {
        Box(p,x,y,side,side,color).transform.localRotation=Quaternion.Euler(0,0,45);
    }
    Button Choice(string label,float x,float y,UnityAction action,bool first=false,float w=430,bool enabled=true)
    {
        var bg=Box(root,x,y,w,78,Color.white);
        bg.raycastTarget=true;
        var b=bg.gameObject.AddComponent<Button>();
        b.name=label; b.targetGraphic=bg;
        var colors=b.colors;
        colors.normalColor=C("142640EF"); colors.selectedColor=C("BC3437"); colors.highlightedColor=C("A1383F");
        colors.pressedColor=C("802730"); colors.disabledColor=C("1B2941"); colors.fadeDuration=.09f;
        b.colors=colors;
        Box(bg.transform,-w/2+3,0,6,78,enabled?Gold:C("536077"));
        Box(bg.transform,0,-38,w,2,C("FFEBA95A"));
        Diamond(bg.transform,-w/2+40,0,12,enabled?Gold:C("536077"));
        Label(bg.transform,label,12,1,w-74,33,enabled?Cream:C("7B8A9E"));
        b.interactable=enabled;
        b.onClick.AddListener(()=>{GameManager.Sound("menu"); action();});
        if(first && enabled) EventSystem.current.SetSelectedGameObject(b.gameObject);
        return b;
    }
    void Picture(Texture2D image, float x,float y,float w,float h)
    {
        var pic=Place(root,image.name,x,y,w,h).gameObject.AddComponent<RawImage>();
        pic.texture=image; pic.raycastTarget=false;
    }
    void Backdrop()
    {
        var canvas=(RectTransform)transform;
        float w=Mathf.Max(1920,canvas.rect.width),h=Mathf.Max(1080,canvas.rect.height);
        Picture(landscape,0,0,w,h);
        fireflies=new RectTransform[22];
        for(int i=0;i<fireflies.Length;++i)
        {
            int r=3+(i%4);
            fireflies[i]=Box(root,0,0,r,r,C("FFB154CC")).rectTransform;
        }
    }
    void Title()
    {
        Picture(title,-476,265,666,204);
        Label(root,"CURSE OF THE FORGOTTEN TEMPLE",-476,115,800,32,Gold);
        Box(root,-641,50,260,3,C("BA905D")); Box(root,-311,50,260,3,C("BA905D"));
        Diamond(root,-476,50,20,Red); Diamond(root,-476,50,8,Gold);
        int y=-58;
        if(g.CanContinue)
        {
            Choice("TIẾP TỤC",-476,y,g.Retry,true,490);
            y-=98;
        }
        Choice(g.CanContinue?"CHƠI MỚI":"BẮT ĐẦU",-476,y,g.NewGame,!g.CanContinue,490);
        Choice("HƯỚNG DẪN",-476,y-98,()=>g.Change(ScreenState.Guide),false,490);
        Choice("THOÁT",-476,y-196,g.Quit,false,490);
    }
    void Head(string s,float y)
    {
        Label(root,s,0,y,1040,56,Cream);
        Box(root,0,y-59,430,3,C("8A7358"));
        Diamond(root,0,y-59,14,Gold);
    }
    void Guide()
    {
        Panel(0,0,1120,868);
        Head("HƯỚNG DẪN",320);
        string[] keys={"W A S D   /   Mũi tên","Space","E","I","Q","Esc"};
        string[] acts={"Di chuyển","Chém theo hướng nhìn","Tương tác, tiếp lời thoại","Mở hoặc đóng túi đồ","Dùng thuốc hồi 2 máu","Tạm dừng hoặc tiếp tục"};
        for(int i=0;i<keys.Length;i++)
        {
            Label(root,keys[i],-242,181-i*66,390,33,Gold,TextAnchor.MiddleLeft);
            Label(root,acts[i],199,181-i*66,508,33,Cream,TextAnchor.MiddleLeft);
        }
        Label(root,"Tránh vùng đỏ trước khi kẻ địch ra đòn.",0,-223,960,31,Mint);
        Choice("QUAY LẠI",0,-335,()=>g.Change(ScreenState.Menu),true);
    }
    void Inventory()
    {
        Panel(0,0,1120,786);
        Head("TÚI ĐỒ",274);
        var b=g.data.bag;
        int[] order={6,1,5,2,3,4};
        bool[] owned={b.Sword01,b.potions>0,b.KeyForest,b.Stone01,b.Stone02,b.Stone03};
        string[] names={"Kiếm","Thuốc  × "+b.potions,"Chìa khóa","Đá rừng","Đá cổ","Đá quỷ"};
        for(int i=0;i<6;i++)
        {
            int x=-414+i*166;
            Box(root,x,66,138,138,C("384963"));
            Box(root,x,66,132,132,C("15253C"));
            Box(root,x,66,92,92,owned[i]?Color.white:C("52637A"),icons[order[i]]);
            Label(root,names[i],x,-48,165,27,owned[i]?Cream:C("758398"));
        }
        Label(root,$"Máu  {g.hero.HP} / 5      •      Linh thạch  {b.Count} / 3",0,-152,980,33,Mint);
        bool can=b.potions>0 && g.hero.HP<5;
        Choice("DÙNG THUỐC  [Q]",-235,-282,g.UsePotion,can,430,can);
        Choice("ĐÓNG  [I]",235,-282,Resume,!can);
    }
    void Resume() => g.Change(ScreenState.Playing);
    void HUD()
    {
        var left=Panel(-741,451,376,112);
        hearts=new Image[5];
        for(int i=0;i<5;i++) hearts[i]=Box(left,-145+i*49,21,43,40,Color.white,icons[0]);
        Box(left,87,21,40,38,Color.white,icons[1]);
        potionText=Label(left,"",138,19,70,30,Cream);
        Box(left,-144,-26,36,36,Color.white,icons[2]);
        count=Label(left,"",-55,-26,120,28,Cream,TextAnchor.MiddleLeft);
        Label(left,"[I]  Túi đồ",95,-26,151,26,Gold);
        var right=Panel(591,451,676,112);
        Label(right,QuestManager.Area(g.data.scene),0,23,624,25,Gold,TextAnchor.MiddleRight);
        objective=Label(right,"",0,-20,624,31,Cream,TextAnchor.MiddleRight);
        var t=Panel(0,-397,575,72);
        hint=t.gameObject; tip=Label(t,"",0,0,550,32,Gold);
        var boss=Panel(0,-460,740,99);
        bossPlate=boss.gameObject;
        bossLabel=Label(boss,"",0,17,710,28,Cream);
        Box(boss,0,-20,660,17,C("3F2635"));
        bar=Box(boss,0,-20,660,17,Red).rectTransform;
        bar.pivot=new Vector2(0,.5f); bar.anchoredPosition=new Vector2(-330,-20);
        lastCount=lastPotions=-1; lastGoal=null;
    }
    public void Render()
    {
        if (root) { root.gameObject.SetActive(false); Destroy(root.gameObject); }
        root=Place(transform,g.State.ToString(),0,0,1920,1080);
        fireflies=null; notice=null; lastPrompt=null;
        if (g.State==ScreenState.Loading) { Box(root,0,0,5600,4400,Ink); return; }
        if (g.State==ScreenState.Menu || g.State==ScreenState.Guide) Backdrop();
        if (g.State!=ScreenState.Menu && g.State!=ScreenState.Playing && g.State!=ScreenState.Dialogue)
            Box(root,0,0,5600,4400,C("040A1DBB"));
        switch(g.State)
        {
            case ScreenState.Menu: Title(); break;
            case ScreenState.Guide: Guide(); break;
            case ScreenState.Playing: HUD(); break;
            case ScreenState.Inventory: Inventory(); break;
            case ScreenState.Paused:
                Panel(0,0,780,564); Head("TẠM DỪNG",164);
                Choice("TIẾP TỤC",0,6,Resume,true);
                Choice("VỀ MENU",0,-110,g.MainMenu);
                Label(root,"Tiến độ được lưu ở đầu mỗi khu vực.",0,-212,740,27,Gold);
                break;
            case ScreenState.Dialogue:
                var p=Panel(0,-326,1450,312);
                if(g.Speaker=="Trưởng làng") Box(p,-585,0,184,184,Color.white,icons[7]);
                Label(p,g.Speaker,80,90,1110,38,Gold,TextAnchor.MiddleLeft);
                Label(p,g.Sentence,80,-1,1110,34,Cream,TextAnchor.MiddleLeft,150);
                Label(p,"[E]   Tiếp theo",80,-104,1110,29,Mint,TextAnchor.MiddleRight);
                break;
            case ScreenState.Victory:
            case ScreenState.GameOver:
                bool victory=g.State==ScreenState.Victory;
                Panel(0,0,1080,670);
                Head(victory?"PHONG ẤN ĐÃ HỒI SINH":"BẠN ĐÃ GỤC NGÃ",212);
                Label(root,victory?"Lời nguyền đã tan. Làng Trúc lại bình yên.":"Trở lại điểm lưu đầu khu vực để thử lần nữa.",0,61,1010,34,Gold);
                if(victory) Choice("CHƠI LẠI",0,-84,g.NewGame,true);
                else Choice("THỬ LẠI  [R]",0,-84,g.Retry,true);
                Choice("VỀ MENU",0,-201,g.MainMenu);
                break;
        }
    }
    public void Toast(string message,float seconds=2.2f)
    {
        if (!notice)
        {
            bool bag=g.State==ScreenState.Inventory;
            var n=Panel(bag?0:-149,bag?465:451,748,86);
            notice=n.gameObject; toast=Label(n,"",0,0,720,30,Gold);
        }
        notice.SetActive(true); toast.text=message; toastUntil=Time.unscaledTime+seconds;
    }
    void LateUpdate()
    {
        if (!g) return;
        if (notice && Time.unscaledTime>toastUntil) notice.SetActive(false);
        if (fireflies!=null)
        {
            float t=Time.unscaledTime;
            for(int i=0;i<fireflies.Length;i++)
                fireflies[i].anchoredPosition=new Vector2(-90+(i*169)%1030+Mathf.Sin(t+i)*26,
                    Mathf.Repeat(i*211+t*(21+i),1010)-520);
        }
        if (!GameManager.Playing) return;
        var bag=g.data.bag;
        string goal=QuestManager.Goal(g.data);
        if(lastGoal!=goal) objective.text=lastGoal=goal;
        if(lastCount!=bag.Count) count.text=(lastCount=bag.Count)+" / 3";
        if(lastPotions!=bag.potions) potionText.text=(lastPotions=bag.potions).ToString();
        for(int i=0;i<5;i++) hearts[i].color=i<g.hero.HP?Color.white:emptyHeart;
        bool show=g.near && !string.IsNullOrEmpty(g.near.prompt);
        hint.SetActive(show);
        if(show) ((RectTransform)hint.transform).anchoredPosition=new Vector2(0,g.boss?-326:-397);
        if(show && lastPrompt!=g.near.prompt) tip.text="[E]    "+(lastPrompt=g.near.prompt);
        if(!show) lastPrompt=null;
        bossPlate.SetActive(g.boss);
        if(g.boss)
        {
            var h=g.boss.GetComponent<Health>();
            bossLabel.text=g.boss.Kind=="MiniBoss"?"QUỶ MỘT MẮT":g.boss.PhaseTwo?"HUYẾT VÕ SĨ    /    II":"HUYẾT VÕ SĨ    /    I";
            bar.sizeDelta=new Vector2(660f*h.HP/h.MaxHP,17);
        }
    }
    string lastPrompt;
    readonly Color emptyHeart=C("574E69");
}


