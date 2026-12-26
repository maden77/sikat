using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using Sikat.Gameplay;

namespace Sikat.Core
{
    /// <summary>
    /// Alur permainan: Menu -> Playing -> Finished.
    /// Menyimpan skor, waktu, isi pasta gigi, dan daftar gigi yang disikat.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Pengaturan Permainan")]
        public float gameDuration = 60f;
        public int pointsPerTooth = 100;
        public int maxPasteCharges = 3;
        public float pasteActiveDuration = 8f;

        public GameState State { get; private set; } = GameState.Menu;
        public int Score { get; private set; }
        public float TimeLeft { get; private set; }
        public int PasteCharges { get; private set; }
        public bool PasteActive { get; private set; }

        public event Action OnStateChanged;
        public event Action OnScoreChanged;
        public event Action OnTimeChanged;
        public event Action OnPasteChanged;
        public event Action OnCleanlinessChanged;

        private readonly List<BrushableTooth> teeth = new List<BrushableTooth>();
        private float pasteTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            PasteCharges = maxPasteCharges;
            TimeLeft = gameDuration;
        }

        private void Update()
        {
            if (State != GameState.Playing) return;

            TimeLeft -= Time.deltaTime;
            OnTimeChanged?.Invoke();
            if (TimeLeft <= 0f)
            {
                TimeLeft = 0f;
                FinishGame();
                return;
            }

            if (PasteActive)
            {
                pasteTimer -= Time.deltaTime;
                if (pasteTimer <= 0f) SetPasteActive(false);
            }
        }

        public void RegisterTooth(BrushableTooth tooth)
        {
            if (tooth != null && !teeth.Contains(tooth)) teeth.Add(tooth);
        }

        public float AverageCleanliness()
        {
            if (teeth.Count == 0) return 0f;
            float sum = 0f;
            foreach (var t in teeth) if (t != null) sum += t.Clean;
            return sum / teeth.Count;
        }

        public void StartGame()
        {
            Score = 0;
            TimeLeft = gameDuration;
            PasteCharges = maxPasteCharges;
            SetPasteActive(false);
            foreach (var t in teeth) if (t != null) t.ResetTooth();

            State = GameState.Playing;
            OnStateChanged?.Invoke();
            OnScoreChanged?.Invoke();
            OnTimeChanged?.Invoke();
            OnPasteChanged?.Invoke();
            OnCleanlinessChanged?.Invoke();
        }

        public void FinishGame()
        {
            State = GameState.Finished;
            SetPasteActive(false);

            int best = PlayerPrefs.GetInt("sikat_best", 0);
            if (Score > best) PlayerPrefs.SetInt("sikat_best", Score);

            OnStateChanged?.Invoke();
        }

        public void AddScore(int amount)
        {
            if (State != GameState.Playing) return;
            Score += amount;
            OnScoreChanged?.Invoke();
        }

        public bool ConsumePasteCharge()
        {
            if (PasteCharges <= 0) return false;
            PasteCharges--;
            OnPasteChanged?.Invoke();
            return true;
        }

        public void SetPasteActive(bool active)
        {
            PasteActive = active;
            if (active) pasteTimer = pasteActiveDuration;
            OnPasteChanged?.Invoke();
        }

        public void NotifyToothCleanliness() => OnCleanlinessChanged?.Invoke();

        public int GetBestScore() => PlayerPrefs.GetInt("sikat_best", 0);

        public void RestartScene()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }

    public enum GameState { Menu, Playing, Finished }
}
