using UnityEngine;
using UnityEngine.UI;
using Sikat.Core;
using Sikat.Gameplay;

namespace Sikat.UI
{
    /// <summary>
    /// Antarmuka heads-up: skor, sisa waktu, bar kebersihan gigi,
    /// tombol pasta gigi, panel menu awal, dan panel hasil akhir.
    /// Referensi UI diisi otomatis oleh Editor/SceneBuilder.cs.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Teks & Angka")]
        public Text scoreText;
        public Text timerText;

        [Header("Bar Kebersihan")]
        public RectTransform cleanlinessFill;
        public float cleanlinessFullWidth = 360f;

        [Header("Tombol Pasta")]
        public Button pasteButton;
        public Text pasteButtonText;

        [Header("Panel")]
        public GameObject menuPanel;
        public GameObject finishPanel;
        public Text resultText;
        public Text bestText;
        public Button startButton;
        public Button restartButton;

        private void OnEnable()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.OnScoreChanged += RefreshScore;
            GameManager.Instance.OnTimeChanged += RefreshTime;
            GameManager.Instance.OnStateChanged += RefreshState;
            GameManager.Instance.OnPasteChanged += RefreshPaste;
            GameManager.Instance.OnCleanlinessChanged += RefreshCleanliness;
        }

        private void OnDisable()
        {
            if (GameManager.Instance == null) return;
            GameManager.Instance.OnScoreChanged -= RefreshScore;
            GameManager.Instance.OnTimeChanged -= RefreshTime;
            GameManager.Instance.OnStateChanged -= RefreshState;
            GameManager.Instance.OnPasteChanged -= RefreshPaste;
            GameManager.Instance.OnCleanlinessChanged -= RefreshCleanliness;
        }

        private void Start()
        {
            if (startButton != null)
                startButton.onClick.AddListener(() => GameManager.Instance?.StartGame());

            if (restartButton != null)
                restartButton.onClick.AddListener(() => GameManager.Instance?.RestartScene());

            if (pasteButton != null)
                pasteButton.onClick.AddListener(() =>
                {
                    var paste = Object.FindFirstObjectByType<ToothpasteController>();
                    paste?.TrySqueeze();
                });

            RefreshState();
            RefreshScore();
            RefreshTime();
            RefreshPaste();
            RefreshCleanliness(0f);
        }

        private void RefreshScore()
        {
            if (scoreText != null)
                scoreText.text = $"Skor: {GameManager.Instance != null ? GameManager.Instance.Score : 0}";
        }

        private void RefreshTime()
        {
            if (timerText != null && GameManager.Instance != null)
                timerText.text = $"Waktu: {Mathf.CeilToInt(GameManager.Instance.TimeLeft)}";
        }

        private void RefreshPaste()
        {
            if (GameManager.Instance == null) return;
            if (pasteButtonText != null)
                pasteButtonText.text = $"Pasta ({GameManager.Instance.PasteCharges})";
            if (pasteButton != null)
                pasteButton.interactable = GameManager.Instance.PasteCharges > 0
                                            && GameManager.Instance.State == GameState.Playing;
        }

        private void RefreshCleanliness()
        {
            float value = GameManager.Instance != null ? GameManager.Instance.AverageCleanliness() : 0f;
            RefreshCleanliness(value);
        }

        private void RefreshCleanliness(float value)
        {
            if (cleanlinessFill != null)
            {
                var size = cleanlinessFill.sizeDelta;
                size.x = cleanlinessFullWidth * Mathf.Clamp01(value);
                cleanlinessFill.sizeDelta = size;
            }
        }

        private void RefreshState()
        {
            if (GameManager.Instance == null) return;
            bool playing = GameManager.Instance.State == GameState.Playing;

            if (menuPanel != null) menuPanel.SetActive(GameManager.Instance.State == GameState.Menu);
            if (finishPanel != null) finishPanel.SetActive(GameManager.Instance.State == GameState.Finished);
            if (pasteButton != null) pasteButton.gameObject.SetActive(playing);

            if (GameManager.Instance.State == GameState.Finished)
            {
                if (resultText != null)
                    resultText.text = $"Skor Akhir: {GameManager.Instance.Score}";
                if (bestText != null)
                    bestText.text = $"Skor Terbaik: {GameManager.Instance.GetBestScore()}";
            }
        }
    }
}
