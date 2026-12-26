using System.Collections;
using UnityEngine;
using Sikat.Core;

namespace Sikat.Gameplay
{
    /// <summary>
    /// Maskot pasta gigi. Saat tombol "Pasta" ditekan:
    /// 1) mengeluarkan biaya satu isi pasta,
    /// 2) maskot meluncur masuk,
    /// 3) status PasteActive menyala beberapa detik sehingga gigi bisa dibersihkan.
    /// </summary>
    public class ToothpasteController : MonoBehaviour
    {
        [Header("Gerak Maskot")]
        public Vector3 hiddenOffset = new Vector3(4.2f, 1.2f, 0f);
        public float slideSpeed = 5f;

        private Vector3 restPos;
        private Vector3 hiddenPos;
        private Coroutine slideRoutine;
        private bool subscribed;

        private void Awake()
        {
            restPos = transform.localPosition;
            hiddenPos = restPos + hiddenOffset;
            transform.localPosition = hiddenPos;
        }

        private void Start()
        {
            Subscribe();
        }

        private void OnDestroy() => Unsubscribe();

        private void Subscribe()
        {
            if (subscribed || GameManager.Instance == null) return;
            GameManager.Instance.OnPasteChanged += HandlePasteChanged;
            subscribed = true;
        }

        private void Unsubscribe()
        {
            if (!subscribed || GameManager.Instance == null) return;
            GameManager.Instance.OnPasteChanged -= HandlePasteChanged;
            subscribed = false;
        }

        public void TrySqueeze()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.State != GameState.Playing) return;
            if (!GameManager.Instance.ConsumePasteCharge()) return;

            GameManager.Instance.SetPasteActive(true);
        }

        private void HandlePasteChanged()
        {
            if (GameManager.Instance == null) return;
            if (slideRoutine != null) StopCoroutine(slideRoutine);
            slideRoutine = StartCoroutine(
                GameManager.Instance.PasteActive ? SlideIn() : SlideOut());
        }

        private IEnumerator SlideIn()
        {
            while (Vector3.Distance(transform.localPosition, restPos) > 0.03f)
            {
                transform.localPosition =
                    Vector3.MoveTowards(transform.localPosition, restPos, slideSpeed * Time.deltaTime);
                yield return null;
            }
            transform.localPosition = restPos;
        }

        private IEnumerator SlideOut()
        {
            while (Vector3.Distance(transform.localPosition, hiddenPos) > 0.03f)
            {
                transform.localPosition =
                    Vector3.MoveTowards(transform.localPosition, hiddenPos, slideSpeed * Time.deltaTime);
                yield return null;
            }
            transform.localPosition = hiddenPos;
        }
    }
}
