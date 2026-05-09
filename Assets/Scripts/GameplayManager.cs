using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


// NOTE: The main manager class for gameplay state:
// Controls:
//   - current game speed
//   - player's state (alive/dead)
//   - pause state
//   - player's powered up state
//   - score
//   - difficulty
//   - currently active menu panels
public class GameplayManager : MonoBehaviour
{
    static readonly float _defaultStartingSpeed  = 24;
    static readonly float _speedIncreasePerLevel = 2;

    public float Speed         = _defaultStartingSpeed;
    public bool  IsPlayerAlive = true, IsPaused = false;

    [SerializeField] PlayerController _player;
    [SerializeField] TMP_Text         _scoreText, _powerUpIndicator, _warningIndicator;
    [SerializeField] GameObject       _pauseMenu, _gameOver;
    [SerializeField] SubMenuPanel     _opts;

    bool _isPoweredUp;

    int _score = 0, _difficulty = 0;

    enum ParentMenuType { None, Pause, GameOver };

    ParentMenuType _activeMenuType = ParentMenuType.None;

    public void OnPause(InputValue val)
    {
        if (_opts.isActiveAndEnabled) return;
        if (!val.isPressed)           return;
        if (IsPaused)                 Resume();
        else                          Pause();
    }

    public void Pause()
    {
        // NOTE: Set flags, stop time and go to the pause menu:
        IsPaused        = true;
        _activeMenuType = ParentMenuType.Pause;
        _pauseMenu.SetActive(true);
        Time.timeScale = 0;
    }

    public void Resume()
    {
        IsPaused        = false;
        _activeMenuType = ParentMenuType.None;
        _pauseMenu.SetActive(false);
        Time.timeScale = 1;
    }

    public void Restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("Gameplay");
    }

    public void OpenOptions()
    { 
        switch (_activeMenuType)
        {
            case ParentMenuType.Pause:    _opts.Open(_pauseMenu); break;
            case ParentMenuType.GameOver: _opts.Open(_gameOver);  break;
            default:
                Debug.LogError("Unexpected menu state. This should never happen.");
                break;
        }
    }
    public void GoToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }

    public void TriggerGameOver()
    {
        // NOTE: set the flags and open the game over panel.
        // Also set the speed to half as an effect!
        // It would be cool to actually also slow down the
        // music if it is play too! Maybe in the future?
        _activeMenuType = ParentMenuType.GameOver;
        Time.timeScale  = 0.5f;
        IsPlayerAlive   = false;
        _gameOver.SetActive(true);
    }

    public void TriggerPickupCoin()
    { 
        _score          += 100;
        _scoreText.text  = _score.ToString();
    }

    public void SetPowerUpState(bool flag = false)
    {
        _isPoweredUp = flag;
        _powerUpIndicator.gameObject.SetActive(flag);
    }
    public int TriggerLevelUp() 
    {
        Speed += _speedIncreasePerLevel;
        _player.Anim.SetFloat("Speed_f", Speed / _defaultStartingSpeed);
        return _difficulty++;
    }

    void Start()
    {
        Debug.Log("Starting GamePlay");
        Speed                   = _defaultStartingSpeed;
        _scoreText.text         = 0.ToString();
        _warningIndicator.alpha = 0;
        IsPlayerAlive           = true;
        _isPoweredUp            = false;
        _powerUpIndicator.gameObject.SetActive(false);
    }

#if DEVELOPMENT_BUILD || UNITY_EDITOR
    // NOTE: Dynamic timescale for debugging needs:
    [SerializeField, Range(0f, 2f)] float _timeScale = 1;
#endif

    // NOTE: We animate HUD-indicators here:
    void Update() 
    {
        if (IsPaused || !IsPlayerAlive) return;
#if DEVELOPMENT_BUILD || UNITY_EDITOR
        // NOTE: Dynamically adjust the timeScale when debugging:
        Time.timeScale = _timeScale;
#endif
        // NOTE: Animating the HUD with the global time counter:
        _warningIndicator.alpha = 0;
        if (Obstacle.ActiveCount != 0)
        {
            var t = Mathf.Sin(20 * Time.time);
            _warningIndicator.alpha = t;
        }
        if (_isPoweredUp)
        {
            var t = 2 * Mathf.Cos(10 * Time.time);
            _powerUpIndicator.fontSize = 80 + t;
        }
    }
}
