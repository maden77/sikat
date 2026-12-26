using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using Sikat.Core;
using Sikat.Gameplay;
using Sikat.UI;

namespace Sikat.EditorTools
{
    /// <summary>
    /// Menu editor: "Sikat/Build Main Scene".
    /// Merakit seluruh scene permainan dari tiga gambar yang sudah ada di Assets/Art:
    /// background kamar mandi, maskot pasta gigi, dan maskot sikat gigi.
    /// Tidak perlu menyusun GameObject satu per satu secara manual.
    /// </summary>
    public static class SceneBuilder
    {
        private const string ArtBg = "Assets/Art/bg_bathroom.jpg";
        private const string ArtPaste = "Assets/Art/mascot_toothpaste.png";
        private const string ArtBrush = "Assets/Art/mascot_toothbrush.png";

        [MenuItem("Sikat/Build Main Scene")]
        public static void BuildMainScene()
        {
            EnsureSpriteImport(ArtBg);
            EnsureSpriteImport(ArtPaste);
            EnsureSpriteImport(ArtBrush);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var cam = BuildCamera();
            BuildBackground(cam);
            BuildTeeth();
            Transform tip = BuildPlayer();
            BuildPasteMascot();
            BuildBubbleSpawner(tip);
            BuildGameManager();
            BuildHud();

            EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true)
            };
            AssetDatabase.SaveAssets();
            Debug.Log("[Sikat] Scene Assets/Scenes/Main.unity berhasil dibuat. Buka scene tersebut lalu tekan Play.");
        }

        // ---------- World objects ----------

        private static Camera BuildCamera()
        {
            var go = new GameObject("Main Camera");
            go.tag = "MainCamera";
            var cam = go.AddComponent<Camera>();
            cam.orthographic = true;
            cam.orthographicSize = 6f;
            cam.transform.position = new Vector3(0f, 0f, -10f);
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.86f, 0.88f, 1.0f);
            go.AddComponent<AudioListener>();
            return cam;
        }

        private static void BuildBackground(Camera cam)
        {
            var go = new GameObject("Background");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtBg);
            sr.sortingOrder = -10;

            if (sr.sprite != null)
            {
                float height = cam.orthographicSize * 2f;
                float width = height * cam.aspect;
                var size = sr.sprite.bounds.size;
                float s = Mathf.Max(width / size.x, height / size.y);
                go.transform.localScale = new Vector3(s, s, 1f);
            }
        }

        private static void BuildTeeth()
        {
            var parent = new GameObject("Teeth");
            const int count = 5;
            for (int i = 0; i < count; i++)
            {
                var tooth = new GameObject($"Tooth_{i + 1}");
                tooth.transform.parent = parent.transform;
                tooth.transform.localPosition = new Vector3((i - (count - 1) / 2f) * 1.5f, 0.7f, 0f);

                var sr = tooth.AddComponent<SpriteRenderer>();
                sr.sprite = ToothSpriteFactory.CreateToothSprite();
                sr.sortingOrder = 1;

                var col = tooth.AddComponent<BoxCollider2D>();
                col.size = new Vector2(1.2f, 1.7f);
                col.offset = new Vector2(0f, -0.05f);

                tooth.AddComponent<BrushableTooth>();
            }
        }

        private static Transform BuildPlayer()
        {
            var player = new GameObject("ToothbrushPlayer");
            var sr = player.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtBrush);
            sr.sortingOrder = 5;
            player.transform.localScale = Vector3.one * 0.22f;
            player.transform.position = new Vector3(0f, -2.8f, 0f);

            var rb = player.AddComponent<Rigidbody2D>();
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.simulated = true;

            var follower = player.AddComponent<PointerFollower>();
            player.AddComponent<MascotBob>();

            var tip = new GameObject("BrushTip");
            tip.transform.parent = player.transform;
            tip.transform.localPosition = new Vector3(0f, 1.5f, 0f);
            var tipCol = tip.AddComponent<CircleCollider2D>();
            tipCol.radius = 0.45f;
            tipCol.isTrigger = true;
            tip.AddComponent<BrushTipMarker>();

            follower.brushTip = tip.transform;
            return tip.transform;
        }

        private static void BuildPasteMascot()
        {
            var paste = new GameObject("ToothpasteMascot");
            var sr = paste.AddComponent<SpriteRenderer>();
            sr.sprite = AssetDatabase.LoadAssetAtPath<Sprite>(ArtPaste);
            sr.sortingOrder = 5;
            paste.transform.localScale = Vector3.one * 0.22f;
            paste.transform.localPosition = new Vector3(3.0f, 2.8f, 0f);
            paste.AddComponent<ToothpasteController>();
            paste.AddComponent<MascotBob>();
        }

        private static void BuildBubbleSpawner(Transform tip)
        {
            var go = new GameObject("BubbleSpawner");
            var bs = go.AddComponent<BubbleSpawner>();
            bs.tip = tip;
        }

        private static void BuildGameManager()
        {
            var go = new GameObject("GameManager");
            go.AddComponent<GameManager>();
        }

        // ---------- HUD ----------

        private static void BuildHud()
        {
            var canvasGo = new GameObject("HUDCanvas");
            var canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();

            var esGo = new GameObject("EventSystem");
            esGo.AddComponent<EventSystem>();
            esGo.AddComponent<StandaloneInputModule>();

            Font font = LoadFont();
            var hud = canvasGo.AddComponent<HUDController>();

            // Teks skor & waktu
            hud.scoreText = MakeText("ScoreText", canvasGo.transform, "Skor: 0", 44,
                TextAnchor.UpperLeft, new Color(0.15f, 0.25f, 0.55f, 1f), font);
            SetRect(hud.scoreText.rectTransform,
                new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(0f, 1f),
                new Vector2(-40f, -50f), new Vector2(380f, 80f));

            hud.timerText = MakeText("TimerText", canvasGo.transform, "Waktu: 60", 44,
                TextAnchor.UpperCenter, new Color(0.15f, 0.25f, 0.55f, 1f), font);
            SetRect(hud.timerText.rectTransform,
                new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0.5f, 1f),
                new Vector2(0f, -50f), new Vector2(380f, 80f));

            // Bar kebersihan
            var barBg = new GameObject("CleanlinessBar", typeof(RectTransform), typeof(Image));
            barBg.transform.SetParent(canvasGo.transform, false);
            barBg.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.65f);
            SetRect(barBg.GetComponent<RectTransform>(),
                new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f),
                new Vector2(-40f, -150f), new Vector2(400f, 64f));

            var fillGo = new GameObject("CleanlinessFill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(barBg.transform, false);
            fillGo.GetComponent<Image>().color = new Color(0.45f, 0.85f, 0.7f, 1f);
            hud.cleanlinessFill = fillGo.GetComponent<RectTransform>();
            hud.cleanlinessFullWidth = 380f;
            SetRect(hud.cleanlinessFill,
                new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(0f, 0.5f),
                new Vector2(10f, 0f), new Vector2(0f, 34f));

            var label = MakeText("CleanlinessLabel", barBg.transform, "Kebersihan Gigi", 26,
                TextAnchor.UpperLeft, new Color(0.15f, 0.35f, 0.45f, 1f), font);
            SetRect(label.rectTransform,
                new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f),
                new Vector2(10f, 8f), new Vector2(380f, 28f));

            // Tombol pasta
            hud.pasteButton = MakeButton("PasteButton", canvasGo.transform, "Pasta (3)", 40,
                new Color(0.36f, 0.62f, 0.95f, 1f), font, out hud.pasteButtonText);
            SetRect(hud.pasteButton.GetComponent<RectTransform>(),
                new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(1f, 0f),
                new Vector2(-60f, 240f), new Vector2(340f, 140f));

            // Panel menu
            hud.menuPanel = MakePanel("MenuPanel", canvasGo.transform, new Color(1f, 1f, 1f, 0.88f));
            var title = MakeText("TitleText", hud.menuPanel.transform, "SIKAT!", 96,
                TextAnchor.MiddleCenter, new Color(0.25f, 0.45f, 0.85f, 1f), font);
            SetRect(title.rectTransform,
                new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.66f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(900f, 160f));
            var subtitle = MakeText("SubtitleText", hud.menuPanel.transform,
                "Bantu sikat gigi sampai putih bersih!\nTekan dan geser sikat ke gigi.\nPakai pasta dulu agar gigi cepat bersih.",
                36, TextAnchor.MiddleCenter, new Color(0.35f, 0.42f, 0.62f, 1f), font);
            SetRect(subtitle.rectTransform,
                new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.50f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(900f, 220f));
            hud.startButton = MakeButton("StartButton", hud.menuPanel.transform, "Mulai", 48,
                new Color(0.36f, 0.78f, 0.55f, 1f), font, out _);
            SetRect(hud.startButton.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.28f), new Vector2(0.5f, 0.28f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(420f, 140f));

            // Panel hasil
            hud.finishPanel = MakePanel("FinishPanel", canvasGo.transform, new Color(1f, 1f, 1f, 0.92f));
            hud.finishPanel.SetActive(false);
            hud.resultText = MakeText("ResultText", hud.finishPanel.transform, "Skor Akhir: 0", 56,
                TextAnchor.MiddleCenter, new Color(0.25f, 0.45f, 0.85f, 1f), font);
            SetRect(hud.resultText.rectTransform,
                new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.62f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(900f, 120f));
            hud.bestText = MakeText("BestText", hud.finishPanel.transform, "Skor Terbaik: 0", 38,
                TextAnchor.MiddleCenter, new Color(0.45f, 0.45f, 0.55f, 1f), font);
            SetRect(hud.bestText.rectTransform,
                new Vector2(0.5f, 0.52f), new Vector2(0.5f, 0.52f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(900f, 80f));
            hud.restartButton = MakeButton("RestartButton", hud.finishPanel.transform, "Main Lagi", 44,
                new Color(0.36f, 0.62f, 0.95f, 1f), font, out _);
            SetRect(hud.restartButton.GetComponent<RectTransform>(),
                new Vector2(0.5f, 0.32f), new Vector2(0.5f, 0.32f), new Vector2(0.5f, 0.5f),
                Vector2.zero, new Vector2(420f, 140f));
        }

        // ---------- UI helpers ----------

        private static Font LoadFont()
        {
            Font f = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (f == null) f = Resources.GetBuiltinResource<Font>("Arial.ttf");
            return f;
        }

        private static Text MakeText(string name, Transform parent, string content, int size,
            TextAnchor anchor, Color color, Font font)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var txt = go.GetComponent<Text>();
            txt.font = font;
            txt.fontSize = size;
            txt.alignment = anchor;
            txt.color = color;
            txt.text = content;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;
            return txt;
        }

        private static Button MakeButton(string name, Transform parent, string label, int size,
            Color bgColor, Font font, out Text labelText)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = bgColor;
            var btn = go.GetComponent<Button>();
            labelText = MakeText("Label", go.transform, label, size,
                TextAnchor.MiddleCenter, Color.white, font);
            StretchFull(labelText.rectTransform);
            return btn;
        }

        private static GameObject MakePanel(string name, Transform parent, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = color;
            StretchFull(go.GetComponent<RectTransform>());
            return go;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static void SetRect(RectTransform rt, Vector2 min, Vector2 max, Vector2 pivot,
            Vector2 anchoredPos, Vector2 size)
        {
            rt.anchorMin = min;
            rt.anchorMax = max;
            rt.pivot = pivot;
            rt.anchoredPosition = anchoredPos;
            rt.sizeDelta = size;
        }

        // ---------- Import helper ----------

        private static void EnsureSpriteImport(string path)
        {
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return;
            if (importer.textureType != TextureImporterType.Sprite ||
                importer.spriteImportMode != SpriteImportMode.Single)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.SaveAndReimport();
            }
        }
    }
}
