using UnityEngine;

namespace Sikat.Gameplay
{
    /// <summary>
    /// Membuat sprite gigi dan gelembung busa secara prosedural saat runtime,
    /// sehingga game tidak butuh file gambar tambahan untuk objek kecil.
    /// </summary>
    public static class ToothSpriteFactory
    {
        public static Sprite CreateToothSprite()
        {
            const int w = 160;
            const int h = 200;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear
            };

            Color outline = new Color(0.55f, 0.72f, 0.88f, 1f);
            Color fill = Color.white;
            Color shade = new Color(0.85f, 0.92f, 0.99f, 1f);

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float cx = x - w * 0.5f;
                    float cy = y - h * 0.5f;
                    float d = ToothDistance(cx, cy);

                    if (d < 1f)
                    {
                        Color c = cx < -w * 0.08f ? shade : fill;
                        tex.SetPixel(x, y, c);
                    }
                    else if (d < 1.14f)
                    {
                        tex.SetPixel(x, y, outline);
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 100f);
        }

        public static Sprite CreateBubbleSprite()
        {
            const int s = 64;
            var tex = new Texture2D(s, s, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear
            };

            for (int y = 0; y < s; y++)
            {
                for (int x = 0; x < s; x++)
                {
                    float dx = x - s * 0.5f;
                    float dy = y - s * 0.5f;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / (s * 0.40f);

                    if (d < 1f)
                    {
                        float alpha = Mathf.Lerp(0.55f, 0.12f, d);
                        tex.SetPixel(x, y, new Color(0.86f, 0.95f, 1f, alpha));
                    }
                    else
                    {
                        tex.SetPixel(x, y, Color.clear);
                    }
                }
            }

            // Titik kilau kecil di bagian atas kiri gelembung.
            for (int y = 0; y < s; y++)
                for (int x = 0; x < s; x++)
                {
                    float dx = x - s * 0.34f;
                    float dy = y - s * 0.66f;
                    if (dx * dx + dy * dy < 18f)
                        tex.SetPixel(x, y, new Color(1f, 1f, 1f, 0.85f));
                }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, s, s), new Vector2(0.5f, 0.5f), 100f);
        }

        private static float ToothDistance(float cx, float cy)
        {
            float crown = Ellipse(cx, cy, 0f, 22f, 44f, 42f);
            float body = Ellipse(cx, cy, 0f, 2f, 30f, 34f);
            float rootL = Ellipse(cx, cy, -16f, -52f, 13f, 26f);
            float rootR = Ellipse(cx, cy, 16f, -52f, 13f, 26f);
            return Mathf.Min(crown, body, rootL, rootR);
        }

        private static float Ellipse(float cx, float cy, float ccx, float ccy, float rx, float ry)
        {
            float nx = (cx - ccx) / rx;
            float ny = (cy - ccy) / ry;
            return Mathf.Sqrt(nx * nx + ny * ny);
        }
    }
}
