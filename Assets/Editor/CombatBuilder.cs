using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class CombatBuilder
{
    const string Root = "Assets/Combat/";
    const string Pack = "Assets/Ninja Adventure - Asset Pack/";
    const string Hero = "Actor/CharacterAnimated/NinjaDark/Separate/";
    const string Giant = "Actor/Boss/GiantRedSamurai/";
    const string Cyclop = "Actor/Boss/DemonCyclop/";

    public static GameObject Create(string type, Vector2 position)
    {
        if (!AssetDatabase.IsValidFolder(Root + "Art")) AssetDatabase.CreateFolder("Assets/Combat", "Art");
        string path = Root + "PF_" + type + ".prefab";
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (!prefab)
        {
            var source = new GameObject(type);
            try
            {
                Build(source, type);
                AssetDatabase.SaveAssets();
                prefab = PrefabUtility.SaveAsPrefabAsset(source, path);
            }
            finally { Object.DestroyImmediate(source); }
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(prefab);
        go.name = type;
        go.transform.position = position;
        var order = 1000 - Mathf.RoundToInt(position.y * 10);
        var body = go.GetComponent<SpriteRenderer>();
        var shadow = go.transform.Find("Shadow").GetComponent<SpriteRenderer>();
        body.sortingOrder = order;
        shadow.sortingOrder = order - 2;
        PrefabUtility.RecordPrefabInstancePropertyModifications(go);
        PrefabUtility.RecordPrefabInstancePropertyModifications(go.transform);
        PrefabUtility.RecordPrefabInstancePropertyModifications(body);
        PrefabUtility.RecordPrefabInstancePropertyModifications(shadow);
        return go;
    }

    static SpriteRenderer Child(GameObject parent, string name)
    {
        var child = new GameObject(name);
        child.transform.SetParent(parent.transform, false);
        return child.AddComponent<SpriteRenderer>();
    }

    static void Build(GameObject go, string type)
    {
        bool player = type == "Player";
        bool boss = type == "Boss";
        bool mini = type == "MiniBoss";
        float radius = boss ? .9f : mini ? .75f : player ? .32f : .36f;
        var renderer = go.AddComponent<SpriteRenderer>();
        var shadow = Child(go, "Shadow");
        shadow.sprite = Marker("Shadow");
        shadow.transform.localPosition = Vector3.down * (boss ? 1f : mini ? .8f : .4f);
        shadow.transform.localScale = new Vector3(radius * 3f, radius * 1.22f, 1);
        if (type == "Elder")
        {
            renderer.sprite = Frames("Actor/Character/Master/SeparateAnim/Idle", 16)[0];
            return;
        }
        go.layer = player ? 10 : 9;
        if (player) go.tag = "Player";
        var body = go.AddComponent<Rigidbody2D>();
        body.gravityScale = 0;
        body.freezeRotation = true;
        body.mass = boss || mini ? 12 : 1;
        body.interpolation = RigidbodyInterpolation2D.Interpolate;
        body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        go.AddComponent<CircleCollider2D>().radius = radius;
        var animator = go.AddComponent<Animator>();
        var motion = go.AddComponent<ActorMotion>();
        motion.shadow = shadow;
        motion.cut = Frames("FX/Attack/CutX/SpriteSheet", 32);
        motion.smoke = Frames("FX/Smoke/Smoke/SpriteSheet", 32);
        go.AddComponent<Health>().Configure(player ? 5 : boss ? 16 : mini ? 8 : 3, player ? .8f : 0f);

        string path = Root + type + ".controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (!controller) controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        animator.runtimeAnimatorController = controller;
        var machine = controller.layers[0].stateMachine;
        bool bake = machine.states.Length == 0;

        void Pose(string name, Sprite[] frames, float fps, bool loop = false, Sprite[] sword = null)
        {
            if (!renderer.sprite) renderer.sprite = frames[0];
            if (!bake) return;
            var clip = new AnimationClip { name = name, frameRate = fps };
            Bind(clip, "", frames);
            if (sword != null) Bind(clip, "Katana", sword);
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);
            AssetDatabase.AddObjectToAsset(clip, controller);
            int index = machine.states.Length;
            var state = machine.AddState(name, new Vector3(260 + index % 4 * 220, 20 + index / 4 * 70));
            state.motion = clip;
            if (index == 0) machine.defaultState = state;
            EditorUtility.SetDirty(state);
            EditorUtility.SetDirty(machine);
            EditorUtility.SetDirty(controller);
        }

        if (player)
        {
            motion.style = ActorMotion.Style.Ninja;
            motion.weapon = Child(go, "Katana");
            motion.weapon.enabled = false;
            var blade = Frames("Actor/CharacterAnimated/Weapon/Katana", 64);
            var idle = Frames(Hero + "Idle", 32);
            var walk = Frames(Hero + "Walk", 32);
            var attack = Frames(Hero + "Attack", 32);
            var hurt = Frames(Hero + "Hit", 32);
            for (int i = 0; i < 4; i++)
            {
                Pose("Idle" + i, Column(idle, i), 4, true);
                Pose("Walk" + i, Column(walk, i), 10, true);
                Pose("Attack" + i, Column(attack, i), 15, false, Column(blade, i));
                Pose("Hurt" + i, Column(hurt, i), 14);
            }
            Pose("Dead", Frames(Hero + "Dead", 32), 8);
            go.AddComponent<PlayerCombat>();
            go.AddComponent<PlayerController>();
            return;
        }

        if (boss || mini)
        {
            motion.style = ActorMotion.Style.Giant;
            var idle = Frames(boss ? Giant + "Idle" : Cyclop + "Idle", boss ? 96 : 50, boss ? 48 : 50);
            var walk = Frames(boss ? Giant + "Walk" : Cyclop + "Walk", boss ? 96 : 50, boss ? 48 : 50);
            var hurt = Frames(boss ? Giant + "Hit" : Cyclop + "Hit", boss ? 96 : 50, boss ? 48 : 50);
            Pose("Idle", idle, 7, true);
            Pose("Walk", walk, 10, true);
            Pose("Charge", boss ? Frames(Giant + "ChargeRight", 96) : idle, 6);
            Pose("Attack", boss ? Frames(Giant + "AttackRight", 96) : walk, 14);
            Pose("Hurt", hurt, 20);
        }
        else
        {
            motion.style = ActorMotion.Style.Mushroom;
            var sheet = Frames("Actor/Monster/Mushroom/mushroom", 16);
            for (int i = 0; i < 4; i++)
            {
                var row = sheet.Skip(i * 4).Take(4).ToArray();
                Pose("Idle" + i, row, 4, true);
                Pose("Walk" + i, row, 9, true);
                Pose("Attack" + i, row, 15);
                Pose("Hurt" + i, row, 20);
            }
        }
        Pose("Dead", motion.smoke, 22);
        var circle = Child(go, "Danger");
        var echo = Child(go, "Aftershock");
        circle.enabled = echo.enabled = false;
        circle.sortingOrder = echo.sortingOrder = 600;
        go.AddComponent<EnemyAI>().Configure(type, circle, echo, Marker("Ring"), Marker("Lane"));
    }

    static Sprite[] Column(Sprite[] all, int x) => all.Where((s, i) => i % 4 == x).ToArray();

    static void Bind(AnimationClip clip, string path, Sprite[] frames)
    {
        var keys = new ObjectReferenceKeyframe[frames.Length + 1];
        for (int i = 0; i < keys.Length; i++)
            keys[i] = new ObjectReferenceKeyframe
            {
                time = i / clip.frameRate,
                value = frames[Mathf.Min(i, frames.Length - 1)]
            };
        AnimationUtility.SetObjectReferenceCurve(clip, EditorCurveBinding.PPtrCurve(
            path, typeof(SpriteRenderer), "m_Sprite"), keys);
    }

    // Keep the package's original import settings intact. Persist slices as ordered subassets.
    static Sprite[] Frames(string input, int width, int height = 0)
    {
        if (height == 0) height = width;
        string path = Root + "Art/" + input.Replace('/', '_') + ".asset";
        if (File.Exists(path))
            return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().OrderBy(s => s.name).ToArray();

        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.LoadImage(File.ReadAllBytes(Pack + input + ".png"));
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        AssetDatabase.CreateAsset(tex, path);
        int cols = tex.width / width;
        var result = new Sprite[cols * (tex.height / height)];
        for (int i = 0; i < result.Length; i++)
        {
            var rect = new Rect(i % cols * width, tex.height - (1 + i / cols) * height, width, height);
            var sprite = Sprite.Create(tex, rect, Vector2.one * .5f, 16, 0, SpriteMeshType.FullRect);
            sprite.name = "Frame" + i.ToString("D3");
            AssetDatabase.AddObjectToAsset(sprite, tex);
            result[i] = sprite;
        }
        return result;
    }

    static Sprite Marker(string name)
    {
        string path = Root + "Art/" + name + ".asset";
        if (File.Exists(path)) return AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().First();
        const int n = 80;
        var texture = new Texture2D(n, n, TextureFormat.RGBA32, false);
        texture.filterMode = FilterMode.Point;
        texture.wrapMode = TextureWrapMode.Clamp;
        for (int y = 0; y < n; y++)
        for (int x = 0; x < n; x++)
        {
            var p = new Vector2((x + .5f) / n, (y + .5f) / n) * 2f - Vector2.one;
            float d = name == "Lane" ? Mathf.Max(Mathf.Abs(p.x), Mathf.Abs(p.y)) : p.magnitude;
            bool arrow = name == "Lane" && (x + Mathf.Abs(y - n / 2) * .4f) % 19 < 2;
            Color32 color = d > 1 ? new Color32(0, 0, 0, 0) :
                name == "Shadow" ? new Color32(18, 9, 36, 97) :
                d > .96f ? new Color32(255, 221, 139, 255) :
                d > .9f || arrow ? new Color32(255, 60, 32, 255) : new Color32(229, 37, 46, 105);
            texture.SetPixel(x, y, color);
        }
        texture.Apply();
        AssetDatabase.CreateAsset(texture, path);
        var marker = Sprite.Create(texture, new Rect(0, 0, n, n), Vector2.one * .5f, n, 0, SpriteMeshType.FullRect);
        marker.name = name;
        AssetDatabase.AddObjectToAsset(marker, texture);
        return marker;
    }
}
