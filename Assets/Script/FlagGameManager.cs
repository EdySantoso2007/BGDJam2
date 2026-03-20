using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class FlagGameManager : MonoBehaviour
{
    [Header("UI Gameplay (Sketsa Bawah)")]
    public GameObject gamePanel;
    public Image flagDisplay;
    public TMP_InputField answerInput;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;

    [Header("Layar Tambahan (Sketsa Baru)")]
    public GameObject pausePanel;    // Masukkan Panel Pause di sini
    public GameObject gameOverPanel; // Masukkan Panel Game Over di sini
    public TextMeshProUGUI finalScoreText;
    public TextMeshProUGUI highscoreText;

    [Header("Data")]
    public List<FlagData> allFlags;
    private List<FlagData> activePool = new List<FlagData>();
    private FlagData currentFlag;

    private int score = 0;
    public float timeLimit = 60f;
    private float currentTime;
    private bool isPlaying = false;

    void Start()
    {
        // Pastikan semua panel tertutup saat awal
        if(gamePanel) gamePanel.SetActive(false);
        if(pausePanel) pausePanel.SetActive(false);
        if(gameOverPanel) gameOverPanel.SetActive(false);

        // UNTUK TEST: Hapus baris di bawah ini jika sudah ada tombol dari temanmu
        StartGameAsia();
    }

    public void StartGameAsia()
    {
        // Filter bendera berdasarkan region
        activePool = allFlags.FindAll(f => f.region == "Asia");

        if(activePool.Count > 0)
        {
            score = 0;
            currentTime = timeLimit;
            isPlaying = true;
            if(gamePanel) gamePanel.SetActive(true);
            UpdateScoreUI();
            SpawnRandomFlag();
        }
        else
        {
            Debug.LogError("Data bendera Asia tidak ditemukan! Periksa isi FlagData kamu.");
        }
    }

    void Update()
    {
        if (isPlaying)
        {
            currentTime -= Time.deltaTime;
            timerText.text = "Timer: " + Mathf.CeilToInt(currentTime).ToString() + "s";

            if (currentTime <= 0) GameOver();
        }
    }

    void SpawnRandomFlag()
    {
        if (activePool.Count == 0) { GameOver(); return; }

        int index = Random.Range(0, activePool.Count);
        currentFlag = activePool[index];

        // PERBAIKAN: Reset warna ke putih agar gambar bendera tidak tertutup warna placeholder sebelumnya
        //flagDisplay.color = Color.white;

        if (currentFlag.flagSprite != null)
        {
            flagDisplay.sprite = currentFlag.flagSprite;
        }
        else
        {
            // Jika gambar belum ada, gunakan warna placeholder dari data
            flagDisplay.sprite = null;
            //flagDisplay.color = currentFlag.placeholderColor;
        }

        answerInput.text = "";
        answerInput.ActivateInputField();
    }

    public void CheckAnswer()
    {
        // Cek jawaban tanpa peduli huruf besar/kecil
        if (answerInput.text.ToLower().Trim() == currentFlag.countryName.ToLower().Trim())
        {
            score += 10;
            activePool.Remove(currentFlag);
            UpdateScoreUI();
            SpawnRandomFlag();
        }
    }

    // FUNGSI PAUSE (Sesuai Sketsa Pause)
    public void TogglePause(bool pause)
    {
        isPlaying = !pause;
        Time.timeScale = pause ? 0f : 1f; // Berhentikan waktu Unity
        if(pausePanel) pausePanel.SetActive(pause);
    }

    void UpdateScoreUI() => scoreText.text = "Score: " + score;

    void GameOver()
    {
        isPlaying = false;
        if(gamePanel) gamePanel.SetActive(false);
        if(gameOverPanel)
        {
            gameOverPanel.SetActive(true); // Munculkan sketsa Game Over
            finalScoreText.text = "Score: " + score;

            // Logika Highscore sederhana
            int hs = PlayerPrefs.GetInt("HS", 0);
            if(score > hs) PlayerPrefs.SetInt("HS", score);
            highscoreText.text = "Highscore: " + PlayerPrefs.GetInt("HS");
        }
    }
}