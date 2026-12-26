using UnityEngine;
using Sikat.Core;

namespace Sikat.Gameplay
{
    /// <summary>
    /// Satu buah gigi yang bisa disikat. Kebersihan naik saat ujung sikat
    /// (BrushTipMarker) menyentuh gigi, tombol menyikat ditekan, dan
    /// status pasta aktif. Warna berubah dari kuning kotor menjadi putih bersih.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer), typeof(BoxCollider2D))]
    public class BrushableTooth : MonoBehaviour
    {
        public float Clean { get; private set; }
        public bool IsClean => Clean >= 0.999f;

        [Header("Warna & Kecepatan")]
        public Color dirtyColor = new Color(0.93f, 0.85f, 0.52f, 1f);
        public Color cleanColor = Color.white;
        public float cleanRatePerSecond = 0.35f;

        private SpriteRenderer sr;
        private bool wasClean;

        private void Awake()
        {
            sr = GetComponent<SpriteRenderer>();
            var col = GetComponent<BoxCollider2D>();
            col.isTrigger = false;
        }

        private void Start()
        {
            if (GameManager.Instance != null) GameManager.Instance.RegisterTooth(this);
            if (sr.sprite == null) sr.sprite = ToothSpriteFactory.CreateToothSprite();
            ApplyColor();
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (GameManager.Instance == null) return;
            if (!GameManager.Instance.PasteActive) return;
            if (other.GetComponent<BrushTipMarker>() == null) return;

            var follower = other.GetComponentInParent<PointerFollower>();
            if (follower == null || !follower.IsBrushing) return;

            Clean = Mathf.MoveTowards(Clean, 1f, cleanRatePerSecond * Time.deltaTime);
            ApplyColor();
            GameManager.Instance.NotifyToothCleanliness();

            if (!wasClean && IsClean)
            {
                wasClean = true;
                GameManager.Instance.AddScore(GameManager.Instance.pointsPerTooth);
                if (BubbleSpawner.Instance != null) BubbleSpawner.Instance.Burst(transform.position);
            }
        }

        private void ApplyColor()
        {
            if (sr != null) sr.color = Color.Lerp(dirtyColor, cleanColor, Clean);
        }

        public void ResetTooth()
        {
            Clean = 0f;
            wasClean = false;
            ApplyColor();
            if (GameManager.Instance != null) GameManager.Instance.NotifyToothCleanliness();
        }
    }
}
