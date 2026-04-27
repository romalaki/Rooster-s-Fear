using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenScene : MonoBehaviour
{
    [SerializeField] Records rec;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            ExitGame();
        }
    }

    public void ExitGame()
    {
        if (SceneManager.GetActiveScene().name == "Game")
        {
            return;
        }

        if (SceneManager.GetActiveScene().name != "MainMenu")
        {
            SceneManager.LoadScene("MainMenu");
            return;
        }

        Debug.Log("Minimize");
        if (Application.platform == RuntimePlatform.Android)
        {
            AndroidJavaObject activity = new AndroidJavaClass("com.unity3d.player.UnityPlayer")
                .GetStatic<AndroidJavaObject>("currentActivity");

            activity.Call<bool>("moveTaskToBack", true);
        }
    }

    public void OpenSceneByName(string sceneName)
    {
        if (SceneManager.GetActiveScene().name == "Game")
        {
            rec.SaveScores();
        }

        SceneManager.LoadScene(sceneName);
    }

}
