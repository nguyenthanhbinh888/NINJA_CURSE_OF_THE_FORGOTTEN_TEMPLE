using UnityEngine;
using UnityEditor;
using System.Linq;
using System.IO;

public static class TempleArt
{
    const string Folder="Assets/TempleArt/";
    const string Pack="Assets/Ninja Adventure - Asset Pack/";
    static Color32 Hex(string s) {ColorUtility.TryParseHtmlString("#"+s,out var c);return c;}
    static Texture2D Tex(int width,int height)
    {
        var t=new Texture2D(width,height,TextureFormat.RGBA32,false);
        t.SetPixels32(new Color32[width*height]);
        return t;
    }
    static Texture2D Read(string file)
    {
        var t=Tex(2,2);
        t.LoadImage(File.ReadAllBytes(Pack+file+".png"));
        return t;
    }
    public static Sprite Icon(string id)
    {
        string path=Folder+id+".asset";
        if(File.Exists(path))return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().First();
        Texture2D t;
        string file=id switch
        {
            "Heart"=>"Ui/Receptacle/IconHeart", "Potion01"=>"Items/Potion/LifePot",
            "Stone01"=>"Items/Resource/GemGreen","Stone02"=>"Items/Resource/GemPurple","Stone03"=>"Items/Resource/GemRed",
            "KeyForest"=>"Items/Treasure/GoldKey","Sword"=>"Items/Equipment/Weapon/Sword",
            "Face"=>"Actor/Character/Master/Faceset","Seal"=>"Items/Magic/AlchemyCircle",_=>null
        };
        if(file!=null)t=Read(file);
        else if(id=="Title") t=Logo();
        else t=Draw(id);
        t.filterMode=FilterMode.Point; t.wrapMode=TextureWrapMode.Clamp; t.Apply();
        AssetDatabase.CreateAsset(t,path);
        var s=Sprite.Create(t,new Rect(0,0,t.width,t.height),Vector2.one*.5f,16,0,SpriteMeshType.FullRect);
        s.name=id;
        AssetDatabase.AddObjectToAsset(s,t);
        return s;
    }
    static Texture2D Logo()
    {
        string[] letters={
            "1100011/1110011/1111011/1111011/1101111/1101111/1100111/1100011/1100011",
            "1111/1111/0110/0110/0110/0110/0110/1111/1111",
            null,
            "0011111/0011111/0000011/0000011/0000011/1100011/1100011/1111111/0111110",
            "0111110/1111111/1100011/1100011/1111111/1111111/1100011/1100011/1100011"
        };
        var t=Tex(162,50);
        for(int pass=0;pass<3;pass++)
        {
            int offset=3;
            foreach(string glyph in letters)
            {
                var rows=(glyph??letters[0]).Split('/');
                for(int y=0;y<36;y++)
                for(int x=0;x<rows[0].Length*4;x++)
                {
                    if(rows[y/4][x/4]!='1')continue;
                    int u=offset+x+(36-y)/4, v=45-y;
                    var color=Hex(pass==0?"060B18":pass==1?"B92E34":y<25?"FFF3CD":y<33?"FFDD99":"F2AC59");
                    int r=pass==0?2:0;
                    for(int i=-r;i<=r;i++)
                    for(int j=-r;j<=r;j++)t.SetPixel(u+i,v+j-(2-pass)*3,color);
                }
                offset+=rows[0].Length*4+4;
            }
        }
        return t;
    }
    static Texture2D Draw(string id)
    {
        var t=Tex(20,20);
        void Rect(int x,int y,int w,int h,string c)
        {
            Color32 color=Hex(c);
            for(int i=x;i<x+w;i++)for(int j=y;j<y+h;j++)t.SetPixel(i,j,color);
        }
        const string dark="231831", gold="FFCA56", light="FFF4B3", wood="9C4934";
        if(id=="Exit" || id=="Arena" || id=="PuzzleDoor" || id=="Opened")
        {
            t=Tex(48,36);
            bool open=id=="Opened";
            for(int x=3;x<48;x+=6)
            {
                int y=open?22:1;
                Rect(x,y,4,29-y,dark); Rect(x+1,y+2,2,25-y,"62617A");Rect(x+1,y+2,1,23-y,"C6BCAE");
            }
            if(!open)
            {
                Rect(0,5,48,5,dark);Rect(0,6,48,2,"8E7865");
                Rect(18,7,12,12,dark);Rect(20,9,8,8,gold);Rect(22,12,4,3,dark);Rect(23,10,2,3,dark);
            }
            Rect(0,24,48,7,dark);Rect(0,26,48,4,wood); Rect(0,29,48,1,gold);
            for(int x=0;x<48;x+=42)
            {Rect(x,0,6,32,dark);Rect(x+1,2,4,28,wood);Rect(x+1,3,1,25,"F68345");Rect(x,21,6,2,gold);}
            Rect(0,31,48,4,dark);Rect(2,31,44,2,"50516A");
        }
        else if(id.StartsWith("Switch") || id.StartsWith("Lit"))
        {
            bool on=id.StartsWith("Lit");
            Rect(1,1,18,16,dark);Rect(2,3,16,14,"606078");Rect(2,5,16,12,"C7AB89");
            Rect(4,6,12,10,dark);Rect(5,7,10,8,on?"0CCE95":"923440");
            int n=id[id.Length-1]-'0';
            for(int i=0;i<n;i++)Rect(10-n*2+4*i,8,2,6,light);
            if(on)Rect(4,2,12,2,"62FFD0");
        }
        else if(id=="Sign")
        {
            Rect(7,0,6,17,dark);Rect(9,1,3,12,wood);
            Rect(0,6,20,13,dark);Rect(1,8,18,10,"DB874A");Rect(2,16,16,2,gold);
            Rect(4,13,12,1,wood);Rect(4,10,8,1,wood);
        }
        else if(id=="Trap" || id=="Spikes")
        {
            t=Tex(16,16);Rect(0,1,16,10,dark);Rect(1,2,14,8,"675569");
            for(int i=0;i<3;i++)
            {
                int x=i*5+1;
                Rect(x,4,4,4,dark);Rect(x+1,5,2,2,"F95039");
                if(id=="Spikes")
                {
                    Rect(x,5,4,6,"E54836");Rect(x+1,6,2,9,light);Rect(x+2,7,1,6,"FD9326");
                }
            }
        }
        else
        {
            t=Tex(10,14);Rect(2,0,6,5,dark);Rect(1,5,8,9,dark);
            Rect(3,7,4,6,gold);Rect(4,5,2,4,gold);Rect(4,2,2,2,light);
        }
        return t;
    }
}
