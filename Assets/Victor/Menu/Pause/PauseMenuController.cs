using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenuController : MonoBehaviour
{
    [Header("Painéis do Menu de Pause")]
    [SerializeField] private GameObject pauseRootPanel;
    [SerializeField] private GameObject pauseButtonsPanel;
    [SerializeField] private GameObject configPanel;

    [Header("Navegação de Cena")]
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Tecla de Atalho (Legado / Fallback)")]
    [SerializeField] private KeyCode pauseKey = KeyCode.Escape;

    private bool _isPaused;
    private bool _isInConfig;

    private void Start()
    {
        Time.timeScale = 1f;
        _isPaused = false;
        _isInConfig = false;

        if (pauseRootPanel != null) pauseRootPanel.SetActive(false);
        if (pauseButtonsPanel != null) pauseButtonsPanel.SetActive(false);
        if (configPanel != null) configPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(pauseKey))
        {
            if (!_isPaused)
            {
                PauseGame();
            }
            else if (_isInConfig)
            {
                CloseConfig();
            }
            else
            {
                ResumeGame();
            }
        }
    }

    public void PauseGame()
    {
        if (_isPaused) return;

        _isPaused = true;
        _isInConfig = false;
        Time.timeScale = 0f;

        if (pauseRootPanel != null) pauseRootPanel.SetActive(true);
        if (pauseButtonsPanel != null) pauseButtonsPanel.SetActive(true);
        if (configPanel != null) configPanel.SetActive(false);
    }

    public void ResumeGame()
    {
        if (!_isPaused) return;

        _isPaused = false;
        _isInConfig = false;
        Time.timeScale = 1f;

        if (configPanel != null) configPanel.SetActive(false);
        if (pauseButtonsPanel != null) pauseButtonsPanel.SetActive(false);
        if (pauseRootPanel != null) pauseRootPanel.SetActive(false);
    }

    public void OpenConfig()
    {
        if (!_isPaused) return;

        _isInConfig = true;
        if (pauseButtonsPanel != null) pauseButtonsPanel.SetActive(false);
        if (configPanel != null) configPanel.SetActive(true);
    }

    public void CloseConfig()
    {
        if (!_isPaused) return;

        _isInConfig = false;
        if (configPanel != null) configPanel.SetActive(false);
        if (pauseButtonsPanel != null) pauseButtonsPanel.SetActive(true);
    }

    public void QuitToMainMenu()
    {
        Time.timeScale = 1f;
        _isPaused = false;
        _isInConfig = false;

        if (!string.IsNullOrWhiteSpace(mainMenuSceneName))
        {
            SceneManager.LoadScene(mainMenuSceneName);
        }
    }

    public void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    private void OnDestroy()
    {
        // Garante que o tempo nunca fique preso em 0 caso o objeto seja destruído
        if (Time.timeScale == 0f)
        {
            Time.timeScale = 1f;
        }
    }
}