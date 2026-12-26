using System.Collections;
using UnityEngine;
using Sikat.Core;

namespace Sikat.Gameplay
{
    /// <summary>
    /// Menghasilkan gelembung busa di ujung sikat saat menyikat dengan pasta aktif.
    /// Juga menembakkan semburan gelembung ketika satu gigi selesai dibersihkan.
    /// </summary>
    public class BubbleSpawner : MonoBehaviour
    {
        public static BubbleSpawner Instance { get; private set; }

        [Header("Referensi")]
        public Transform tip;

        [Header("Busa")]
        public float spawnInterval = 0.08f;
        public float riseSpeed = 1.6f;
        public float life = 1.3f;
        public int burstCount = 8;

        private Sprite bubbleSprite;
        private float timer;

        private void Awake()
        {
            Instance = this;
            bubbleSprite = ToothSpriteFactory.CreateBubbleSprite();
        }

        private void Update()
        {
            if (GameManager.Instance == null) return;
            if (GameManager.Instance.State != GameState.Playing) return;
            if (!GameManager.Instance.PasteActive) return;
            if (tip == null) return;

            var follower = tip.GetComponentInParent<PointerFollower>();
            if (follower == null || !follower.IsBrushing) return;

            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timer = spawnInterval;
                SpawnOne(tip.position, Random.Range(0.22f, 0.36f), Vector3.up * riseSpeed);
            }
        }

        private GameObject SpawnOne(Vector3 pos, float scale, Vector3 velocity)
        {
            var go = new GameObject("Bubble");
            go.transform.position = pos + new Vector3(Random.Range(-0.2f, 0.2f), Random.Range(-0.1f, 0.1f), 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = bubbleSprite;
            sr.sortingOrder = 3;
            go.transform.localScale = Vector3.one * scale;
            StartCoroutine(BubbleLife(go, velocity));
            return go;
        }

        private IEnumerator BubbleLife(GameObject go, Vector3 velocity)
        {
            float t = 0f;
            while (go != null && t < life)
            {
                t += Time.deltaTime;
                go.transform.position += velocity * Time.deltaTime;
                velocity.y += 0.4f * Time.deltaTime;

                var sr = go.GetComponent<SpriteRenderer>();
                if (sr != null)
                {
                    Color c = sr.color;
                    c.a = Mathf.Lerp(0.75f, 0f, t / life);
                    sr.color = c;
                }
                yield return null;
            }
            if (go != null) Destroy(go);
        }

        public void Burst(Vector3 pos)
        {
            for (int i = 0; i < burstCount; i++)
            {
                Vector3 v = new Vector3(Random.Range(-1.2f, 1.2f), Random.Range(0.6f, 2.2f), 0f);
                SpawnOne(pos, Random.Range(0.25f, 0.55f), v);
            }
        }
    }
}
