using UnityEngine;
using UnityEngine.Audio;


// NOTE: This is a singleton that gets instantiated in the MainMenu scene.
// Its purpose is to house the state of the audio state (levels, on/off)
// and load/save the current state into the user preferences.
// the state is automatically saved on change:
[RequireComponent(typeof(AudioMixer))]
public class AudioManager : MonoBehaviour
{
    // NOTE: Defining a global variable for static singleton instance:
    public static AudioManager Instance { get; private set; }

    public float MasterVol { get; private set; }
    public float MusicVol  { get; private set; }
    public float SfxVol    { get; private set; }

    public bool MasterEnabled { get; private set; }
    public bool MusicEnabled  { get; private set; }
    public bool SfxEnabled    { get; private set; }

    // NOTE: Keys for storing user preferences:
    const string _MasterVolKey     = "MasterVol";
    const string _MusicVolKey      = "MusicVol";
    const string _SfxVolKey        = "SfxVol";
    const string _MasterEnabledKey = "MasterEnabled";
    const string _MusicEnabledKey  = "MusicEnabled";
    const string _SfxEnabledKey    = "SfxEnabled";

    const float _defaultMasterVol = 0.6f;
    const float _defaultMusicVol  = 0.8f;
    const float _defaultSfxVol    = 1;

    [SerializeField] AudioMixer _audioMixer;


    public void SetMasterVol(float val)
    {
        MasterVol = val;
        PlayerPrefs.SetFloat(_MasterVolKey, val);
        ToggleMaster(MasterEnabled);
    }

    public void SetMusicVol(float val)
    {
        MusicVol = val;
        PlayerPrefs.SetFloat(_MusicVolKey, val);
        ToggleMusic(MusicEnabled);
    }

    public void SetSfxVol(float val)
    {
        SfxVol = val;
        PlayerPrefs.SetFloat(_SfxVolKey, val);
        ToggleSfx(SfxEnabled);
    }

    public void ToggleMaster(bool enabled)
    {
        MasterEnabled = enabled;
        var val       = enabled ? 20 * Mathf.Log10(MasterVol) : -80f;
        _audioMixer.SetFloat("Master", val);
        PlayerPrefs.SetInt(_MasterEnabledKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ToggleMusic(bool enabled)
    {
        MusicEnabled = enabled;
        var val      = enabled ? 20 * Mathf.Log10(MusicVol) : -80f;
        _audioMixer.SetFloat("Music", val);
        PlayerPrefs.SetInt(_MusicEnabledKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    public void ToggleSfx(bool enabled)
    {
        SfxEnabled = enabled;
        var val    = enabled ? 20 * Mathf.Log10(SfxVol) : -80f;
        _audioMixer.SetFloat("SFX", val);
        PlayerPrefs.SetInt(_SfxEnabledKey, enabled ? 1 : 0);
        PlayerPrefs.Save();
    }

    void Awake()
    {
        // NOTE: This is the common way of creating a singleton
        // in Unity. We check that if a static instance is not
        // assigned. If it already is, we do nothing and let the already
        // existing instance handle the work. If we don't have one,
        // we will assign the current instance as the static instance
        // and make it not be destroyed as a new scene is loaded:
        if (Instance != null) { Destroy(gameObject); return; } 

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    // NOTE: We always load the current user settings when a new scene starts:
    void Start() => LoadUserSettings();

    void LoadUserSettings()
    {
        MasterVol = PlayerPrefs.GetFloat(_MasterVolKey, _defaultMasterVol);
        MusicVol  = PlayerPrefs.GetFloat(_MusicVolKey,  _defaultMusicVol);
        SfxVol    = PlayerPrefs.GetFloat(_SfxVolKey,    _defaultSfxVol);

        ToggleMaster(PlayerPrefs.GetInt(_MasterEnabledKey, 1) == 1);
        ToggleMusic(PlayerPrefs.GetInt(_MusicEnabledKey,   1) == 1);
        ToggleSfx(PlayerPrefs.GetInt(_SfxEnabledKey,       1) == 1);
    }
}
