using UnityEngine;

public class UnPause : MonoBehaviour
{
    [SerializeField] private GameObject PauseMenu;
    [SerializeField] private GameManager manager;
    [SerializeField] private GameObject uiCanvas;
    [SerializeField] private Records rec;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !manager.isGameOver)
        {
            UnPauseGame();
        }
    }

    public void UnPauseGame()
    {
        Time.timeScale = 1f;
        uiCanvas.SetActive(true);
        PauseMenu.SetActive(false);
    }

    void OnApplicationQuit()
    {
        rec.SaveScores();
    }
}
