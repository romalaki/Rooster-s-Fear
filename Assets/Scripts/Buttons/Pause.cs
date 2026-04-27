using UnityEngine;

public class Pause : MonoBehaviour
{
    [SerializeField] private GameObject pauseMenu;
    [SerializeField] private GameObject uiCanvas;
    [SerializeField] private GameManager manager;
    [SerializeField] private Records rec;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !manager.isGameOver)
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        pauseMenu.SetActive(true);
        uiCanvas.SetActive(false);
    }

    void OnApplicationPause(bool paused)
    {
        if (paused && !manager.isGameOver)
        {
            PauseGame();
        }
    }

    void OnApplicationQuit()
    {
        rec.SaveScores();
    }
}
