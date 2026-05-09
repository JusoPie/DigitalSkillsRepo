using TMPro;
using UnityEngine;
using UnityEngine.UI;


// NOTE: This is a controller class for the Options view.
// We define callbacks for toggles and sliders and bind them
// when a scene is instantiated.
// This controller communicates with the AudioManager class
// that stores the changes (toggles, volume control) into the global state:
public class OptionsController : MonoBehaviour
{
    [SerializeField] Slider   _master,        _music,        _sfx;
    [SerializeField] Toggle   _masterEnabled, _musicEnabled, _sfxEnabled;
    [SerializeField] TMP_Text _masterText,    _musicText,    _sfxText;


    public void OnToggleMaster(bool enabled)
    {
        _master.interactable = enabled;
        _masterText.text 
            = enabled 
            ? Mathf.RoundToInt(100 * _master.value).ToString() 
            : "0";
        AudioManager.Instance.ToggleMaster(enabled);
    }
    public void OnToggleMusic(bool enabled)
    {
        _music.interactable = enabled;
        _musicText.text 
            = enabled 
            ? Mathf.RoundToInt(100 * _music.value).ToString() 
            : "0";
        AudioManager.Instance.ToggleMusic(enabled);
    }
    public void OnToggleSfx(bool enabled)
    {
        _sfx.interactable = enabled;
        _sfxText.text 
            = enabled 
            ? Mathf.RoundToInt(100 * _sfx.value).ToString() 
            : "0";
        AudioManager.Instance.ToggleSfx(enabled);
    }

    public void OnChangeMaster(float val)
    {
        _masterText.text = Mathf.RoundToInt(100 * val).ToString();
        AudioManager.Instance.SetMasterVol(val);
    }
    public void OnChangeMusic(float val)
    {
        _musicText.text = Mathf.RoundToInt(100 * val).ToString();
        AudioManager.Instance.SetMusicVol(val);
    }
    public void OnChangeSfx(float val)
    {
        _sfxText.text = Mathf.RoundToInt(100 * val).ToString();
        AudioManager.Instance.SetSfxVol(val);
    }

    void OnEnable()
    {
        _master.value       = AudioManager.Instance.MasterVol;
        _music.value        = AudioManager.Instance.MusicVol;
        _sfx.value          = AudioManager.Instance.SfxVol;
        _masterEnabled.isOn = _master.interactable = AudioManager.Instance.MasterEnabled;
        _musicEnabled.isOn  = _music.interactable  = AudioManager.Instance.MusicEnabled;
        _sfxEnabled.isOn    = _sfx.interactable    = AudioManager.Instance.SfxEnabled;

        _masterText.text 
            = _masterEnabled.isOn
            ? Mathf.RoundToInt(100 * _master.value).ToString() 
            : "0";
        _musicText.text 
            = _musicEnabled.isOn
            ? Mathf.RoundToInt(100 * _music.value).ToString() 
            : "0";
        _sfxText.text 
            = _sfxEnabled.isOn
            ? Mathf.RoundToInt(100 * _sfx.value).ToString() 
            : "0";

        _master.onValueChanged.AddListener(OnChangeMaster);
        _music.onValueChanged.AddListener(OnChangeMusic);
        _sfx.onValueChanged.AddListener(OnChangeSfx);
        _masterEnabled.onValueChanged.AddListener(OnToggleMaster);
        _musicEnabled.onValueChanged.AddListener(OnToggleMusic);
        _sfxEnabled.onValueChanged.AddListener(OnToggleSfx);
    }

    void OnDisable()
    {
        _master.onValueChanged.RemoveListener(OnChangeMaster);
        _music.onValueChanged.RemoveListener(OnChangeMusic);
        _sfx.onValueChanged.RemoveListener(OnChangeSfx);
        _masterEnabled.onValueChanged.RemoveListener(OnToggleMaster);
        _musicEnabled.onValueChanged.RemoveListener(OnToggleMusic);
        _sfxEnabled.onValueChanged.RemoveListener(OnToggleSfx);
    }
}
