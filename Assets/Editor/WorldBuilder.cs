using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.Tilemaps;

// All map positions are integer cell centres. The source coordinates start
// at the top left of each sheet and refer to 16 x 16 regions.
public static class WorldBuilder
{
    class Plan
    {
        public Dictionary<(int layer,int x,int y),(string sheet,int u,int v)> cells = new Dictionary<(int,int,int),(string,int,int)>();
        readonly System.Random random = new System.Random(77);
        const string F="Floor", N="Nature", H="House", T="Temple", R="VillageAbandoned", V="Volcano";
        const int Ground=-100, Detail=-80, Decor=-60, Walls=-200;
        readonly HashSet<(int,int)> road = new HashSet<(int,int)>();
        readonly int[] sides = {-1,1};
        int Roll(int max) => random.Next(max);

        public Plan(string scene)
        {
            switch (scene)
            {
                case "Forest": Forest(); break;
                case "Ruins": Ruins(); break;
                case "Temple": Temple(); break;
                default: Village(); break;
            }
        }

        void Cell(int x,int y,string sheet,int u,int v,int layer=Ground)
        {
            cells[(layer,x,y)]=(sheet,u,v);
        }

        void Block(int x,int y,int w=1,int h=1)
        {
            for(int i=x;i<x+w;i++) for(int j=y;j<y+h;j++)
                Cell(i,j,"Solid",0,0,Walls);
        }

        void Bounds(int w,int h)
        {
            Block(-w-1,-h-1,2*w+3);
            Block(-w-1,h+1,2*w+3);
            Block(-w-1,-h,1,2*h+1);
            Block(w+1,-h,1,2*h+1);
        }

        // Multi-tile scenery is sorted by its foot, just like moving actors.
        // Solid rows start at the bottom to let actors walk behind a canopy.
        void Stamp(int x,int y,string sheet,int u,int v,int w,int h,int solid=0,int layer=0)
        {
            if(layer==0) layer=1000-y*10;
            for(int i=0;i<w;i++) for(int j=0;j<h;j++)
                Cell(x+i,y+j,sheet,u+i,v+h-1-j,layer);
            if(solid>0) Block(x,y,w,solid);
        }

        void Trail(int x,int y,int w,int h)
        {
            for(int i=x;i<x+w;i++) for(int j=y;j<y+h;j++) road.Add((i,j));
        }

        void Meadow(int w,int h,bool forest)
        {
            Bounds(w,h);
            int shift = forest?11:0;
            for(int x=-w-17;x<=w+17;x++) for(int y=-h-10;y<=h+10;y++)
            {
                if(road.Contains((x,y)))
                {
                    int u=!road.Contains((x-1,y))?0:!road.Contains((x+1,y))?2:1;
                    int v=!road.Contains((x,y+1))?7:!road.Contains((x,y-1))?9:8;
                    if(u==1 && v==8 && Roll(8)==0) { u=Roll(2); v=11; }
                    Cell(x,y,F,shift+u,v);
                    continue;
                }
                Cell(x,y,F,shift+(Roll(3)==0?1+Roll(4):0),12);
                if(Roll(7)==0) Cell(x,y,"FloorDetail",Roll(8),2,Detail);
                else if(Roll(19)==0) Cell(x,y,N,Roll(2)==0?6:Roll(4),11,Detail);
            }
            // Layered forest fringe runs past all four camera limits.
            for(int y=-h-11;y<=h+10;y+=2)
            {
                for(int x=-w-18+Roll(3);x<=w+17;x+=3)
                {
                    if(x>=-w-2 && x<=w && y>=-h-2 && y<=h) continue;
                    int variety=Roll(5);
                    Stamp(x,y,N,forest?(variety<3?0:20):(variety<2?4:16),2,4,3);
                }
            }
        }

        void Grove(int x,int y,bool pine=false)
        {
            Stamp(x-1,y,N,pine?0:4,2,4,3);
            Block(x,y,2);
        }

        void Blossom(int x,int y,bool pink)
        {
            Stamp(x-1,y,N,pink?0:3,18,3,3);
            Block(x,y);
            Cell(x-1,y,N,Roll(4),11,Detail);
            Cell(x+1,y,N,6,11,Detail);
        }

        void Pond(int x,int y,int width,int height,bool bridge)
        {
            for(int i=0;i<width;i++) for(int j=0;j<height;j++)
            {
                int a=x+i,b=y+j;
                if(bridge && Math.Abs(a)<=1)
                {
                    Cell(a,b,"Water",a+3,13);
                    if(Math.Abs(a)==1) Block(a,b);
                }
                else
                {
                    Cell(a,b,"Water",i==0?0:i==width-1?2:1,j==0?8:j==height-1?6:7);
                    Block(a,b);
                }
                cells.Remove((Detail,a,b));
            }
        }

        void Fence(int left,int right,int y)
        {
            for(int x=left;x<=right;x++)
                Cell(x,y,H,x==left?10:x==right?13:11,5,1000-y*10);
            Block(left,y,right-left+1);
        }

        void Village()
        {
            Trail(-1,-11,3,21);
            Trail(-10,-2,21,3);
            Trail(-8,-1,3,5);
            Trail(5,-1,3,5);
            Trail(-2,-2,5,6);
            Meadow(12,7,false);
            Pond(-14,-7,29,3,true);
            foreach(int side in sides)
            {
                Fence(side<0?-12:2,side<0?-2:12,7);
                Fence(side<0?-9:3,side<0?-3:9,-4);
                Blossom(3*side,3,true);
                Blossom(11*side,-3,true);
                Blossom(10*side,5,false);
                Stamp(side<0?-13:10,1,H,25,14,4,5,2);
                Stamp(side<0?-9:5,2,H,side<0?12:0,0,4,3,2);
                Stamp(side<0?-6:4,1,H,17,13,1,1,1);
                Stamp(side<0?-10:9,1,H,18,13,1,1,1);
                Stamp(side<0?-8:6,5,N,16,2,4,3,1);
                Stamp(side<0?-3:2,6,"Towers",0,0,2,2,1);
                
                Cell(2*side,5,N,1,11,Detail);
                Cell(3*side,-3,N,6,11,Detail);
                Cell(4*side,-3,N,1,11,Detail);
                Stamp(side<0?-7:4,-9,N,16,2,4,3);
            }
            Stamp(-1,-7,H,0,5,3,2);
            Stamp(-8,-3,H,17,19,1,2,1);
            Stamp(-7,-3,H,18,19,1,2,1);
            Stamp(-6,-3,H,16,13,3,1,1);
            Stamp(8,-3,H,17,19,1,2,1);
            Stamp(5,-3,H,16,13,2,1,1);
        }

        void Forest()
        {
            Trail(-1,-13,3,27);
            Trail(-12,-2,25,4);
            Trail(-12,-1,3,7);
            Trail(10,-1,3,7);
            Trail(-5,-8,5,3);
            Meadow(15,11,true);
            foreach(int side in sides)
            {
                for(int i=3;i<16;i+=3)
                {
                    Grove(side*i,10,true);
                    Grove(side*i,-12,true);
                }
                for(int y=-9;y<10;y+=3) Grove(side<0?-16:14,y,true);
                Grove(side<0?-8:8,-6,true);
                Grove(side<0?-11:10,-7);
                Grove(side<0?-7:6,4,true);
                Grove(side<0?-4:3,6);
                Blossom(side*12,7,false);
                Stamp(side<0?-9:7,3,N,15,16,2,2,1);
                Stamp(side<0?-4:3,3,N,15,16,2,2,1);
                Stamp(side<0?-11:10,-4,N,0,8,2,2,1);
                Stamp(side<0?-8:5,8,N,17,14,4,3,2);
                Stamp(side<0?-4:2,9,"Towers",0,2,2,2,1);
                Stamp(side<0?-13:12,3,N,1,11,1,1);
            }
            Pond(3,-9,4,5,false);
            Pond(-7,-10,5,2,false);
            Stamp(-5,-5,N,19,17,1,1,1);
            Stamp(-7,-4,N,0,0,2,2,1);
        }

        void Rampart(int halfWidth,int y)
        {
            for(int i=2;i<=halfWidth;i++)
            foreach(int side in sides)
            {
                int x=i*side;
                Stamp(x,y,T,(i==2 || i%6==0)?11:4,6,1,3,1);
                if(i%6==0) Stamp(x,y+3,T,0,0,1,1);
            }
        }

        void Ruins()
        {
            Meadow(15,14,true);
            for(int x=-15;x<=15;x++) for(int y=-14;y<=14;y++)
            {
                if(Math.Abs(x)<=1 || Math.Abs(y+6)<=1 && Math.Abs(x)<=11 ||
                   y>2 && y<13 && Math.Abs(x)<10 && Roll(12)!=0)
                {
                    Cell(x,y,T,Roll(2)+8,Roll(6)==0?2:1);
                    cells.Remove((Detail,x,y));
                    if(Roll(19)==0) Cell(x,y,T,15,11,Detail);
                }
                else if(Roll(6)==0) Cell(x,y,R,Roll(5)+6,Roll(2)+3,Detail);
            }

            Stamp(-1,-12,T,5,3,3,3,0,Decor);
            Stamp(-1,2,T,5,3,3,3,0,Decor);
            Stamp(-1,7,T,8,3,3,3,0,Decor);
            Rampart(15,0);
            Rampart(15,14);
            foreach(int side in sides)
            {
                int a=side<0?-14:11;
                Stamp(a,-3,R,12,6,4,5,2);
                Stamp(side<0?-14:12,-12,R,0,0,4,3,2);
                Stamp(side<0?-7:6,-12,R,0,3,2,3,2);
                Stamp(side<0?-8:5,-4,R,8,0,3,3,1);
                Stamp(side<0?-11:9,-7,T,5,3,3,3,0,Decor);
                Stamp(side<0?-6:5,-9,T,0,0,1,3,1);
                Stamp(side<0?-13:11,4,R,0,3,2,3,2);
                Stamp(side<0?-14:11,10,R,0,6,4,3,2);
                Stamp(side<0?-6:5,11,T,1,12,2,3,1);
                for(int y=-14;y<=13;y+=4)
                {
                    if(y== -2) continue;
                    Stamp(15*side,y,T,0,0,1,3,1);
                }
                for(int y=3;y<=11;y+=4)
                    Stamp(9*side,y,T,0,0,1,3,1);
            }
            Stamp(-1,-5,T,5,3,3,3,0,Decor);
        }

        void Temple()
        {
            Bounds(11,11);
            // The outer court is surrounded by basalt and molten channels.
            for(int x=-34;x<=34;x++) for(int y=-21;y<=21;y++)
            {
                int a=Math.Abs(x);
                if(a<=11 && Math.Abs(y)<=11)
                {
                    Cell(x,y,T,Roll(2)+5,Roll(10)==0?2:1);
                    if(a==8 || a==2 && y < -3 || y==-4 || y==7)
                        Cell(x,y,T,9,1,Detail);
                    if(a==11)
                    {
                        Cell(x,y,T,5,7,Detail);
                        Block(x,y);
                    }
                }
                else if(a<=15 && Math.Abs(y)<=15)
                    Cell(x,y,V,Roll(4),Roll(2)+8);
                else Cell(x,y,V,2,1);
            }

            for(int x=-15;x<=15;x++)
            {
                Cell(x,-15,V,x==-15?0:x==15?3:1,13);
                Cell(x,15,V,x==-15?0:x==15?3:1,10);
                if(Math.Abs(x)<=11)
                    Cell(x,-11,T,4,8,Detail);
            }
            Block(-11,-11,23);
            for(int y=-14;y<=14;y++)
            {
                Cell(-15,y,V,0,11);
                Cell(15,y,V,3,11);
            }
            Rampart(11,-6);
            Rampart(11,11);
            Stamp(-1,11,T,8,6,3,3,1);
            Stamp(-4,14,T,11,0,9,6);
            Stamp(-1,8,T,5,3,3,3,0,Decor);
            Stamp(-1,-1,T,8,3,3,3,0,Decor);
            Stamp(-1,-10,T,8,3,3,3,0,Decor);
            for(int x=-1;x<=1;x++) for(int y=-6;y<=-4;y++)
                Cell(x,y,T,3,10,Decor);
            foreach(int side in sides)
            {
                Stamp(side<0?-5:4,9,T,1,12,2,3,1);
                Stamp(side<0?-9:8,-10,H,1,15,2,3,1);
                for(int y=-4;y<=8;y+=4)
                {
                    Stamp(side*10,y,T,0,0,1,3,1);
                    Stamp(side<0?-17:15,y,V,5,5,2,3);
                }
                for(int y=-3;y<=6;y+=9)
                    Stamp(side<0?-8:6,y,T,5,3,3,3,0,Decor);
            }
        }
    }

    const string ArtRoot = "Assets/WorldArt";
    const string Atlas = ArtRoot + "/TempleWorld.png";
    const string Source = "Assets/Ninja Adventure - Asset Pack/Backgrounds/Tilesets/Tileset";
    static Dictionary<(string sheet,int u,int v),Tile> tiles;

    // Build an uncompressed point-filtered sheet from the actual used cells.
    // Stable sprite IDs let the four scenes share one library across rebuilds.
    static void MakeAtlas((string sheet,int u,int v)[] regions)
    {
        int size = Mathf.NextPowerOfTwo(Mathf.CeilToInt(Mathf.Sqrt(regions.Length)) * 16);
        var texture = new Texture2D(size,size,TextureFormat.RGBA32,false);
        texture.SetPixels32(new Color32[size * size]);
        var sources = new Dictionary<string,Texture2D>();
        var rects = new List<SpriteRect>();
        try
        {
            for(int i=0;i<regions.Length;i++)
            {
                var (sheet,u,v)=regions[i];
                if(sheet=="Solid") continue;
                if(!sources.TryGetValue(sheet,out var source))
                {
                    source = new Texture2D(2,2,TextureFormat.RGBA32,false);
                    sources.Add(sheet,source);
                    source.LoadImage(File.ReadAllBytes(Source + sheet + ".png"));
                }
                int x=i*16%size, y=i*16/size*16;
                texture.SetPixels(x,y,16,16,source.GetPixels(u*16,source.height-(v+1)*16,16,16));
                string name=sheet+"_"+u+"_"+v;
                rects.Add(new SpriteRect {
                    name=name, rect=new Rect(x,y,16,16),
                    pivot=new Vector2(.5f,.5f), alignment=SpriteAlignment.Center,
                    spriteID=new GUID(Hash128.Compute("NinjaWorld/"+name).ToString())
                });
            }
            texture.Apply();
            File.WriteAllBytes(Atlas,texture.EncodeToPNG());
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(texture);
            foreach(var source in sources.Values) UnityEngine.Object.DestroyImmediate(source);
        }

        AssetDatabase.ImportAsset(Atlas,ImportAssetOptions.ForceSynchronousImport);
        var importer=(TextureImporter)AssetImporter.GetAtPath(Atlas);
        importer.textureType=TextureImporterType.Sprite;
        importer.spriteImportMode=SpriteImportMode.Multiple;
        importer.spritePixelsPerUnit=16;
        importer.filterMode=FilterMode.Point;
        importer.wrapMode=TextureWrapMode.Clamp;
        importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        var settings=new TextureImporterSettings();
        importer.ReadTextureSettings(settings);
        settings.spriteMeshType=SpriteMeshType.FullRect;
        importer.SetTextureSettings(settings);
        var factories=new SpriteDataProviderFactories();
        factories.Init();
        var provider=factories.GetSpriteEditorDataProviderFromObject(importer);
        provider.InitSpriteEditorDataProvider();
        provider.SetSpriteRects(rects.ToArray());
        provider.GetDataProvider<ISpriteNameFileIdDataProvider>().SetNameFileIdPairs(
            rects.Select(r=>new SpriteNameFileIdPair(r.name,r.spriteID)).ToList());
        provider.Apply();
        importer.SaveAndReimport();
    }

    static void PrepareTiles()
    {
        if(tiles!=null && tiles.Count>0 && tiles.Values.First()) return;
        if(!AssetDatabase.IsValidFolder(ArtRoot)) AssetDatabase.CreateFolder("Assets","WorldArt");
        var regions = new[]{"Village","Forest","Ruins","Temple"}
            .SelectMany(name=>new Plan(name).cells.Values).Distinct()
            .OrderBy(k=>k.sheet,StringComparer.Ordinal).ThenBy(k=>k.v).ThenBy(k=>k.u).ToArray();
        MakeAtlas(regions);
        var sprites = AssetDatabase.LoadAllAssetsAtPath(Atlas).OfType<Sprite>().ToDictionary(s=>s.name);
        var library = new Dictionary<(string,int,int),Tile>();
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach(var key in regions)
            {
                string name=key.sheet+"_"+key.u+"_"+key.v;
                string path=ArtRoot+"/"+name+".asset";
                var tile=AssetDatabase.LoadAssetAtPath<Tile>(path);
                bool create=!tile;
                if(create) tile=ScriptableObject.CreateInstance<Tile>();
                bool solid=key.sheet=="Solid";
                tile.sprite=solid ? sprites["Temple_4_6"] : sprites[name];
                tile.colliderType=solid ? Tile.ColliderType.Grid : Tile.ColliderType.None;
                if(create) AssetDatabase.CreateAsset(tile,path);
                else EditorUtility.SetDirty(tile);
                library.Add(key,tile);
            }
        }
        finally { AssetDatabase.StopAssetEditing(); }
        AssetDatabase.SaveAssets();
        tiles=library;
    }

    public static void Build(string scene)
    {
        PrepareTiles();
        var plan=new Plan(scene);
        var grid=new GameObject("Grid",typeof(Grid));
        grid.transform.position=new Vector3(-.5f,-.5f);
        foreach(var group in plan.cells.GroupBy(c=>c.Key.layer).OrderBy(g=>g.Key))
        {
            int order=group.Key;
            string name=order==-200?"Obstacles":order==-100?"Ground":order==-80?"Floor detail":
                order==-60?"Mosaics":"Scenery • "+(1000-order)/10;
            var child=new GameObject(name);
            child.transform.SetParent(grid.transform,false);
            var map=child.AddComponent<Tilemap>();
            var renderer=child.AddComponent<TilemapRenderer>();
            renderer.sortingOrder=order;
            if(scene=="Forest") map.color=new Color(.74f,.95f,1f);
            if(scene=="Ruins") map.color=new Color(.77f,.88f,1f);
            if(scene=="Temple") map.color=order<0 ? new Color(.88f,.76f,.86f) : new Color(1f,.91f,.95f);
            var cells=group.Select(c=>new Vector3Int(c.Key.x,c.Key.y,0)).ToArray();
            var values=group.Select(c=>(TileBase)tiles[c.Value]).ToArray();
            map.SetTiles(cells,values);
            map.CompressBounds();
            if(order==-200)
            {
                child.layer=8;
                renderer.enabled=false;
                child.AddComponent<TilemapCollider2D>();
            }
        }
    }
}
