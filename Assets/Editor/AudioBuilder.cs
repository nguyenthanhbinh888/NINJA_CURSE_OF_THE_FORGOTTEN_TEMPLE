using UnityEditor;
using UnityEngine;

public static class AudioBuilder
{
    const string Root = "Assets/Ninja Adventure - Asset Pack/Audio/";

    public static GameObject Create()
    {
        var root = new GameObject("Game Audio");
        var audio = root.AddComponent<GameAudio>();
        audio.musicA = Channel("Music A");
        audio.musicB = Channel("Music B");
        audio.ambience = Channel("Ambience");
        audio.effects = Channel("Sound Effects", false);
        audio.river = Load("Sounds/Ambient/River.wav");
        audio.wind = Load("Sounds/Ambient/Wind2.wav");

        // Compensate for the difference in recorded levels across the pack.
        audio.tracks = new[]
        {
            Cue("MainMenu", "Musics/1 - Adventure Begin.ogg", .31f),
            Cue("Village", "Musics/33 - Calm Village.ogg", .63f),
            Cue("Forest", "Musics/37 - Dark Forest.ogg", .33f),
            Cue("Ruins", "Musics/30 - Ruins.ogg", .94f),
            Cue("Temple", "Musics/12 - Temple.ogg", .45f),
            Cue("Battle", "Musics/17 - Fight.ogg", 1f),
            Cue("Victory", "Musics/8 - End Theme.ogg", .36f),
            Cue("GameOver", "Jingles/GameOver3.wav", 1f)
        };
        audio.sounds = new[]
        {
            Cue("attack", "Sounds/Whoosh & Slash/Slash3.wav", .86f),
            Cue("hit", "Sounds/Hit & Impact/Impact3.wav", .72f),
            Cue("hurt", "Sounds/Hit & Impact/Hit1.wav", .98f),
            Cue("death", "Sounds/Elemental/Explosion2.wav", .46f),
            Cue("charge", "Sounds/Alert/Alert.wav", 1f),
            Cue("potion", "Sounds/Magic & Skill/Heal.wav", .85f),
            Cue("stone", "Jingles/Secret3.wav", .96f),
            Cue("key", "Sounds/Bonus/Gold1.wav", .96f),
            Cue("door", "Sounds/Menu/Accept2.wav", .8f),
            Cue("switch", "Sounds/Menu/Accept4.wav", .74f),
            Cue("wrong", "Sounds/Menu/Cancel.wav", .83f),
            Cue("dialogue", "Sounds/Menu/Move2.wav", .74f),
            Cue("menu", "Sounds/Menu/Move1.wav", .66f),
            Cue("bag", "Sounds/Menu/Menu8.wav", .78f),
            Cue("seal", "Sounds/Magic & Skill/Spirit.wav", 1f)
        };
        return root;

        AudioSource Channel(string name, bool loop = true)
        {
            var go = new GameObject(name);
            go.transform.SetParent(root.transform, false);
            var source = go.AddComponent<AudioSource>();
            source.spatialBlend = 0;
            source.playOnAwake = false;
            source.loop = loop;
            return source;
        }
    }

    static GameAudio.Cue Cue(string id, string path, float gain)
    {
        return new GameAudio.Cue { id = id, clip = Load(path), gain = gain };
    }

    static AudioClip Load(string path)
    {
        var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(Root + path);
        if (!clip) throw new System.IO.FileNotFoundException("Missing Ninja Adventure audio", Root + path);
        return clip;
    }
}
