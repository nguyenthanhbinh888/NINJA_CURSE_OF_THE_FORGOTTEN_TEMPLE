using UnityEngine;

/// <summary>One persistent 2D mix with independent music and sound effect levels.</summary>
[DefaultExecutionOrder(-500)]
public sealed class GameAudio : MonoBehaviour
{
    [System.Serializable]
    public struct Cue
    {
        public string id;
        public AudioClip clip;
        [Range(0, 1)] public float gain;
    }

    public AudioSource musicA, musicB, ambience, effects;
    public Cue[] tracks, sounds;
    public AudioClip river, wind;
    [Range(0, 1)] public float musicVolume = .45f;
    [Range(0, 1)] public float sfxVolume = .8f;

    static GameAudio instance;
    AudioSource current, previous;
    float gain, previousGain, ambienceGain, fade, duckTime, duck = 1;

    void Awake()
    {
        if (instance && instance != this)
        {
            Destroy(gameObject);
            Music("MainMenu");
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        current = musicB;
        previous = musicA;
        Music("MainMenu");
    }

    void OnDestroy()
    {
        if (instance == this) instance = null;
    }

    public static void SetVolume(float music, float sfx)
    {
        if (!instance) return;
        instance.musicVolume = Mathf.Clamp01(music);
        instance.sfxVolume = Mathf.Clamp01(sfx);
        instance.ApplyMix();
    }

    public static void Music(string id)
    {
        if (!instance) return;
        foreach (var cue in instance.tracks)
        {
            if (cue.id != id || !cue.clip) continue;
            if (instance.current.clip != cue.clip)
                instance.SwitchTrack(cue);
            return;
        }
    }

    public static void Play(string id)
    {
        if (!instance || instance.sfxVolume <= 0) return;
        foreach (var cue in instance.sounds)
        {
            if (cue.id != id || !cue.clip) continue;
            instance.effects.PlayOneShot(cue.clip, cue.gain);
            if (id == "stone" || id == "seal" || id == "charge")
                instance.duckTime = cue.clip.length;
            return;
        }
    }

    void SwitchTrack(Cue cue)
    {
        // Crossfade in real time so a paused or finished game still has audio.
        Release(previous);
        (current, previous) = (previous, current);
        previousGain = gain * fade;
        gain = cue.gain;
        fade = 0;
        current.loop = cue.id != "GameOver";
        current.volume = 0;
        StartClip(current, cue.clip);

        Release(ambience);
        if (cue.id == "Village" || cue.id == "Forest")
        {
            ambienceGain = cue.id == "Village" ? .65f : .12f;
            ambience.volume = 0;
            StartClip(ambience, cue.id == "Village" ? river : wind);
        }
        ApplyMix();
    }

    static void StartClip(AudioSource source, AudioClip clip)
    {
        if (!clip) return;
        if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
        source.clip = clip;
        source.Play();
    }

    // Pack music is set to decompress on load. Release inactive PCM buffers.
    static void Release(AudioSource source)
    {
        var clip = source.clip;
        if (!clip) return;
        source.Stop();
        source.clip = null;
        if (!clip.preloadAudioData) clip.UnloadAudioData();
    }

    void Update()
    {
        if (fade >= 1 && duckTime <= 0 && duck >= 1) return;
        var dt = Time.unscaledDeltaTime;
        fade = Mathf.MoveTowards(fade, 1, dt * 1.7f);
        duckTime -= dt;
        duck = Mathf.MoveTowards(duck, duckTime > 0 ? .57f : 1f, dt * (duckTime > 0 ? 6 : 1.4f));
        ApplyMix();
        if (fade >= 1) Release(previous);
    }

    void ApplyMix()
    {
        current.volume = musicVolume * gain * fade * duck;
        previous.volume = musicVolume * previousGain * (1 - fade) * duck;
        effects.volume = sfxVolume;
        ambience.volume = sfxVolume * ambienceGain * fade;
    }
}
