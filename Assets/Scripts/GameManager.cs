using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [NonSerialized] public float score = 0f;
    [NonSerialized] public bool isGameOver = false;

    [Header("Об'єкти")]
    [SerializeField] public GameObject player;
    [SerializeField] public GameObject pipePrefab;      // префаб труби (верхня + нижня)
    [SerializeField] public GameObject gameOverCanvas;
    [SerializeField] public GameObject uiCanvas;
    [SerializeField] private Sprite[] pipeUpSprite;
    [SerializeField] private Sprite[] pipeDownSprite;

    [SerializeField] private TextMeshProUGUI text;
    [SerializeField] private Records records;
    [SerializeField] private TextMeshProUGUI deadText;

    [Header("Налаштування труб")]
    private float pipeSpawnInterval = 3f;   // секунд між трубами
    [SerializeField] private float pipeSpeed = 3f;   // швидкість руху труб
    private float pipeSpawnX = 12f;   // де спавниться труба
    private float pipeDestroyX = -14f;  // де знищується труба
    private float gapSize = 5f;   // розмір дірки між трубами
    private float gapYMin = -2f;  // мін позиція центру дірки
    private float gapYMax = 2f;  // макс позиція центру дірки

    private float spawnTimer = 0f;

    // ──────────────────────────────────────────────
    private void Start()
    {
        if (gameOverCanvas != null) gameOverCanvas.SetActive(false);
        Time.timeScale = 1f;
        SpawnPipe();
    }

    private void Update()
    {
        if (isGameOver) return;

        // Рахунок = час виживання
        score += Time.deltaTime;

        text.text = Mathf.FloorToInt(score).ToString();

        // Спавн труб
        spawnTimer += Time.deltaTime;
        if (spawnTimer >= pipeSpawnInterval)
        {
            spawnTimer = 0f;
            SpawnPipe();
        }

        // Рухаємо всі труби зліва
        MovePipes();
    }

    // ──────────────────────────────────────────────
    //  Труби
    // ──────────────────────────────────────────────

    private void SpawnPipe()
    {
        float gapY = UnityEngine.Random.Range(gapYMin, gapYMax);

        GameObject pipe = Instantiate(pipePrefab,
            new Vector3(pipeSpawnX, gapY, 0f), Quaternion.identity);


        Sprite upSprite = pipeUpSprite[UnityEngine.Random.Range(0, pipeUpSprite.Length)];
        Sprite downSprite = pipeDownSprite[UnityEngine.Random.Range(0, pipeDownSprite.Length)];

        pipe.GetComponent<Pipe>().Init(pipeSpeed, pipeDestroyX, gapSize, upSprite, downSprite);
    }

    private void MovePipes()
    {
        foreach (var pipe in FindObjectsOfType<Pipe>())
            pipe.Move();
    }

    // ──────────────────────────────────────────────
    //  Кінець гри
    // ──────────────────────────────────────────────

    public void GameOver()
    {
        if (isGameOver) return;
        isGameOver = true;

        Time.timeScale = 0f;
        deadText.text = Mathf.FloorToInt(score).ToString();
        if (gameOverCanvas != null) gameOverCanvas.SetActive(true);
        uiCanvas.SetActive(false);


    }

    public void RestartGame()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
    }
}