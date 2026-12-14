using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] CanvasGroup _mainMenuButtonsCG;
    [SerializeField] CanvasGroup _quitConfirmationCG;
    [SerializeField] CanvasGroup _settingsMenuCG;
    CanvasGroup _mainMenuCG; // the whole menu

    void Awake()
    {
        _mainMenuCG = GetComponent<CanvasGroup>();
        OpenMainMenu(); // show the menu when the game starts
        CloseSettingsMenu(); // settings are hidden at the start
    }

    public void OpenMainMenu()  { CanvasGroupSetState(_mainMenuCG, true); }
    public void CloseMainMenu() { CanvasGroupSetState(_mainMenuCG, false); }

    public void Play()
    {
        CloseMainMenu();
        GameManager.Instance.StartGame();
    }

    public void OpenSettingsMenu()
    {
        CanvasGroupSetState(_mainMenuButtonsCG, false);
        CanvasGroupSetState(_settingsMenuCG, true);
    }

    public void CloseSettingsMenu()
    {
        CanvasGroupSetState(_settingsMenuCG, false);
        CanvasGroupSetState(_mainMenuButtonsCG, true);
    }

    public void OpenQuitConfirmation()
    {
        CanvasGroupSetState(_mainMenuButtonsCG, false);
        CanvasGroupSetState(_quitConfirmationCG, true);
    }

    public void CloseQuitConfirmation()
    {
        CanvasGroupSetState(_quitConfirmationCG, false);
        CanvasGroupSetState(_mainMenuButtonsCG, true);
    }

    public void Quit()
    {
        Application.Quit(); // works only in the built game
        Debug.Log("Quit!");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false; // stop Play mode in the editor
#endif
    }

    // show or hide a group: visibility, clicks, mouse blocking
    void CanvasGroupSetState(CanvasGroup canvasGroup, bool state)
    {
        canvasGroup.alpha = state ? 1f : 0f;
        canvasGroup.interactable = state;
        canvasGroup.blocksRaycasts = state;
    }
}