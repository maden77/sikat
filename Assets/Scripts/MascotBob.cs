using UnityEngine;

namespace Sikat.Gameplay
{
    /// <summary>
    /// Animasi idle sederhana: naik-turun kecil dan sedikit squash-stretch
    /// agar maskot terasa hidup tanpa animator.
    /// </summary>
    public class MascotBob : MonoBehaviour
    {
        public float amplitudeY = 0.08f;
        public float frequency = 2f;
        public float squashAmount = 0.04f;

        private Vector3 basePos;
        private Vector3 baseScale;

        private void Awake()
        {
            basePos = transform.localPosition;
            baseScale = transform.localScale;
        }

        private void Update()
        {
            float s = Mathf.Sin(Time.time * frequency);
            transform.localPosition = basePos + Vector3.up * (s * amplitudeY);

            float squash = 1f + s * squashAmount;
            transform.localScale = baseScale * new Vector3(1f / Mathf.Sqrt(squash), squash, 1f);
        }
    }
}
