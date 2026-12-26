using UnityEngine;

namespace Sikat.Gameplay
{
    /// <summary>
    /// Menggerakkan karakter sikat gigi mengikuti sentuhan / mouse (drag).
    /// Sikat dianggap "menyikat" selama tombol ditekan.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PointerFollower : MonoBehaviour
    {
        [Header("Referensi")]
        public Transform brushTip;

        [Header("Gerakan")]
        public float smooth = 12f;
        public float tiltStrength = 16f;
        public Vector2 viewPadding = new Vector2(0.08f, 0.16f);

        public bool IsBrushing { get; private set; }

        private Camera cam;
        private Vector3 lastPos;

        private void Awake()
        {
            var rb = GetComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;

            cam = Camera.main;
            lastPos = transform.position;
        }

        private void LateUpdate()
        {
            if (cam == null) cam = Camera.main;
            if (cam == null) return;

            IsBrushing = Input.GetMouseButton(0) || Input.touchCount > 0;
            if (!IsBrushing) return;

            Vector3 pointer = Input.touchCount > 0
                ? (Vector3)Input.GetTouch(0).position
                : Input.mousePosition;

            Vector3 target = cam.ScreenToWorldPoint(pointer);
            target.z = 0f;
            target = ClampToCamera(target);

            transform.position = Vector3.Lerp(transform.position, target, smooth * Time.deltaTime);

            // Miringkan sedikit mengikuti arah gerak agar terasa menyikat.
            Vector3 velocity = (transform.position - lastPos) / Mathf.Max(Time.deltaTime, 0.0001f);
            float tilt = Mathf.Clamp(-velocity.x * tiltStrength * 0.01f, -12f, 12f);
            transform.rotation = Quaternion.Euler(0f, 0f, tilt);

            lastPos = transform.position;
        }

        private Vector3 ClampToCamera(Vector3 world)
        {
            Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(viewPadding.x, viewPadding.y, 10f));
            Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1f - viewPadding.x, 1f - viewPadding.y, 10f));
            world.x = Mathf.Clamp(world.x, bottomLeft.x, topRight.x);
            world.y = Mathf.Clamp(world.y, bottomLeft.y, topRight.y);
            return world;
        }
    }
}
