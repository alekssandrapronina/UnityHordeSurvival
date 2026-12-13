using UnityEngine;

public class InGameUIManager : MonoBehaviour
{
    [SerializeField] CanvasGroup _gameOverPanelCG;
    CanvasGroup _cg; // the whole in-game UI

    void Awake()
    {
        _cg = GetComponent<CanvasGroup>();
    }

    public void ShowInGameUI()      { Show(_cg); }
    public void ShowGameOverPanel() { Show(_gameOverPanelCG); }

    public void ReturnToMainMenu()
    {
        GameManager.Instance.ResetGame();
    }

    void Show(CanvasGroup group)
    {
        group.alpha = 1f;
        group.interactable = true;
        group.blocksRaycasts = true;
    }
}