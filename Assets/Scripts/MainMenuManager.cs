using UnityEngine;
using UnityEngine.SceneManagement;


// NOTE: Houses all the callbacks for the main menu's buttons:
public class MainMenuManager : MonoBehaviour
{
    // NOTE: We have two subpanels (How To Play -screen and the Options -screen):
    [SerializeField] SubMenuPanel _howToPlay, _opts;

    public void StartGame()     => SceneManager.LoadScene("Gameplay");
    public void OpenHowToPlay() => _howToPlay.Open(gameObject);
    public void OpenOptions()   => _opts.Open(gameObject);
    public void ExitGame()      => Utils.ExitApp();
}
