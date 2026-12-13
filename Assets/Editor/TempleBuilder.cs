using System;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using static TempleArt;

public static class TempleBuilder
{
    static readonly string[] Levels={"MainMenu","Village","Forest","Ruins","Temple"};
    static string PathFor(string s) => "Assets/Scenes/"+s+".unity";

    [MenuItem("Temple/Rebuild all five scenes")]
    public static void Generate()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || SceneManager.GetActiveScene().isDirty)
            throw new InvalidOperationException("Stop Play Mode and save the open scene first.");
        foreach(string level in Levels)
        {
            File.WriteAllText("Temp/temple-progress.txt",level);
            var scene=EditorSceneManager.OpenScene(PathFor("SampleScene"),OpenSceneMode.Single);
            var camera=Camera.main;
            camera.orthographic=true;
            camera.orthographicSize=7;
            camera.backgroundColor=new Color32(7,15,29,255);
            camera.clearFlags=CameraClearFlags.SolidColor;
            var manager=new GameObject("GameManager").AddComponent<GameManager>();
            var canvas=new GameObject("Canvas",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
            canvas.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scale=canvas.GetComponent<CanvasScaler>();
            scale.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scale.referenceResolution=new Vector2(1920,1080);
            scale.screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
            var ui=manager.ui=canvas.AddComponent<UIController>();
            ui.icons=new[]{"Heart","Potion01","Stone01","Stone02","Stone03","KeyForest","Sword","Face"}.Select(Icon).ToArray();
            var events=new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
            if(level=="MainMenu")
            {
                GameObject.Find("Global Light 2D").SetActive(false);
                AudioBuilder.Create();
                ui.landscape=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/TempleArt/Moonrise.png");
                ui.title=Icon("Title").texture;
                var backdrop=new GameObject("Menu Preview",typeof(RectTransform),typeof(RawImage)).GetComponent<RawImage>();
                backdrop.transform.SetParent(canvas.transform,false);
                backdrop.texture=ui.landscape;
                backdrop.rectTransform.anchorMin=Vector2.zero;
                backdrop.rectTransform.anchorMax=Vector2.one;
                backdrop.rectTransform.sizeDelta=Vector2.zero;
                backdrop.raycastTarget=false;
            }
            else
            {
                WorldBuilder.Build(level);
                Populate(level,manager,camera);
            }
            AssetDatabase.SaveAssets();
            if(!EditorSceneManager.SaveScene(scene,PathFor(level),true)) throw new IOException(level);
        }
        EditorBuildSettings.scenes=Levels.Select(s=>new EditorBuildSettingsScene(PathFor(s),true)).ToArray();
        EditorSceneManager.OpenScene(PathFor("MainMenu"));
        File.WriteAllText("Temp/temple-progress.txt","Complete");
    }

    static void Populate(string level,GameManager gm,Camera cam)
    {
        Vector2 at=new Vector2(0,level=="Village"?-3:level=="Ruins"?-12:-9);
        new GameObject(level+(level=="Village"?"Start":"Entrance")).transform.position=at;
        gm.hero=CombatBuilder.Create("Player",at).GetComponent<Health>();
        gm.cam=cam.gameObject.AddComponent<FollowCamera>();
        gm.cam.target=gm.hero.transform;
        gm.cam.bounds=level switch
        {
            "Village"=>new Vector2(3,4),"Ruins"=>new Vector2(7,10),"Temple"=>new Vector2(3,7),_=>new Vector2(7,7)
        };
        cam.transform.position=new Vector3(0,Mathf.Max(-gm.cam.bounds.y,at.y),-10);
        if(level=="Village")
        {
            var elder=CombatBuilder.Create("Elder",new Vector2(0,1));
            var p=Point("Elder",0,1,"Nói chuyện với trưởng làng",false,elder);
            p.marker=Art(p,"Marker",1.05f).gameObject;
            Potion(7,-3);
            Point("Exit",0,6,"Vào rừng");
        }
        else if(level=="Forest")
        {
            Potion(-4,-7);
            Point("KeyForest",-11,3,"Đã nhặt chìa khóa cổng rừng",true);
            Point("Stone01",11,3,"Đã nhận linh thạch rừng",true);
            foreach(var pos in new Vector2[]{new(-7,0),new(7,0),new(-10,5),new(10,5),new(0,6)})
                CombatBuilder.Create("Enemy",pos);
            Point("Exit",0,10,"Mở cổng tàn tích");
        }
        else if(level=="Ruins")
        {
            Potion(-4,-10);
            Point("Sign",0,-9,"Đọc bia đá");
            for(int i=1;i<=3;i++)
            {
                var p=Point("Switch",(i-2)*10,i==2?-4:-6,"Bật công tắc "+i,false,null,i);
                p.on=Icon("Lit"+i);
            }
            Point("Trap",5,-6,""); Point("Trap",-5,-6,"");
            Point("PuzzleDoor",0,0,"Kiểm tra cửa đá");
            Point("Stone02",0,3,"Đã nhận linh thạch cổ",true);
            gm.drop=Point("Stone03",0,8,"Đã nhận linh thạch quỷ",true);
            gm.drop.gameObject.SetActive(false);
            CombatBuilder.Create("MiniBoss",new Vector2(0,8));
            Point("Exit",0,13,"Vào đền cổ");
        }
        else
        {
            Potion(-3,-8);
            Point("Arena",0,-6,"").Activate(true);
            CombatBuilder.Create("Boss",new Vector2(0,3));
            Point("Seal",0,9,"Khôi phục phong ấn");
        }
    }
    static void Potion(int x,int y)=>Point("Potion01",x,y,"Thuốc hồi máu  +1    •    Dùng phím Q",true);
    static SpriteRenderer Art(WorldPoint p,string sprite,float y)
    {
        var a=new GameObject(sprite+" Art").AddComponent<SpriteRenderer>();
        a.transform.SetParent(p.transform,false);
        a.transform.localPosition=Vector3.up*y;
        a.sprite=Icon(sprite);
        a.sortingOrder=1001-Mathf.RoundToInt(p.transform.position.y*10);
        return a;
    }
    static WorldPoint Point(string id,int x,int y,string prompt,bool pickup=false,GameObject existing=null,int number=0)
    {
        var go=existing?existing:new GameObject(id+(number>0?number.ToString():""));
        go.transform.position=new Vector2(x,y);
        var p=go.AddComponent<WorldPoint>();
        p.id=id; p.prompt=prompt; p.pickup=pickup; p.number=number;
        bool gate=id=="Exit"||id=="PuzzleDoor"||id=="Arena";
        if(!existing)
        {
            p.art=Art(p,number>0?id+number:id,gate?.6f:0);
            p.off=p.art.sprite;
            if (id=="Seal") p.art.transform.localScale=Vector3.one*1.6f;
            if (pickup) p.art.transform.localScale=Vector3.one*1.3f;
            if (id=="Trap") p.on=Icon("Spikes");
        }
        if(gate)
        {
            p.radius=2.15f;
            p.on=Icon("Opened");
            p.barrier=new GameObject("Barrier").AddComponent<BoxCollider2D>();
            p.barrier.transform.SetParent(go.transform,false);
            p.barrier.gameObject.layer=8;
            p.barrier.size=new Vector2(3,1);
        }
        var trigger=go.AddComponent<CircleCollider2D>();
        trigger.isTrigger=true;
        trigger.radius=pickup||id=="Trap"?.46f:p.radius;
        return p;
    }

    [MenuItem("Temple/Build Windows x64")]
    public static void Windows()
    {
        Directory.CreateDirectory("Build/Windows");
        File.WriteAllText("Temp/windows-result.txt","Building");
        var report=BuildPipeline.BuildPlayer(Levels.Select(PathFor).ToArray(),"Build/Windows/NinjaTemple.exe",
            BuildTarget.StandaloneWindows64,BuildOptions.None);
        File.WriteAllText("Temp/windows-result.txt", report.summary.result+" "+report.summary.totalErrors+" errors");
    }
}


