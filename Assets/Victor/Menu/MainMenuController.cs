using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Nome da cena do jogo")]
    [SerializeField] private string gameplaySceneName = "Gameplay";

    [Header("Submenus")]
    [SerializeField] private GameObject configPanel;
    [SerializeField] private GameObject creditsPanel;

    private void Start()
    {
        if (configPanel != null) configPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    public void PlayGame()
    {
        if (!string.IsNullOrWhiteSpace(gameplaySceneName))
        {
            SceneManager.LoadScene(gameplaySceneName);
        }
    }

    public void OpenConfig()
    {
        if (configPanel != null) configPanel.SetActive(true);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    public void OpenCredits()
    {
        if (creditsPanel != null) creditsPanel.SetActive(true);
        if (configPanel != null) configPanel.SetActive(false);
    }

    public void CloseSubmenus()
    {
        if (configPanel != null) configPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}