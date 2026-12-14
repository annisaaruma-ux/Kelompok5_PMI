using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace FIVEFUN.MainMenu
{
    public class FIVEFUN_MainMenuBuilder : MonoBehaviour
    {
        [System.Serializable]
        public struct GameButtonConfig
        {
            public string title;
            public string sceneName;
            public Sprite customOvalSprite;
            public Color tintColor;
        }

        [Header("Judul & Background Milik Sendiri")]
        [SerializeField] private string menuTitle = "FIVE-FUN";
        [SerializeField] private Sprite customBackgroundSprite;
        [SerializeField] private Color backgroundColor = Color.white;
        [SerializeField] private bool preserveBackgroundAspect = false;

        [Header("Pengaturan Tombol Oval")]
        [SerializeField] private Sprite sharedOvalSprite;
        [SerializeField] private Vector2 ovalButtonSize = new Vector2(460f, 105f);
        [SerializeField] private float buttonSpacing = 24f;
        [SerializeField] private Color defaultOvalColor = new Color(0.96f, 0.96f, 0.98f, 1f);
        [SerializeField] private Color labelTextColor = new Color(0.14f, 0.14f, 0.20f, 1f);

        [Header("Daftar 4 Game")]
        [SerializeField]
        private List<GameButtonConfig> fourGames = new List<GameButtonConfig>
        {
            new GameButtonConfig { title = "Poppy's World", sceneName = "PoppysWorld_Annisa", tintColor = new Color(1f, 0.92f, 0.95f, 1f) },
            new GameButtonConfig { title = "Forensic Room", sceneName = "ForensicRoom", tintColor = new Color(0.90f, 0.94f, 1f, 1f) },
            new GameButtonConfig { title = "Petak Umpet Stealth 2D", sceneName = "PetakUmpetStealth2D", tintColor = new Color(0.91f, 0.98f, 0.93f, 1f) },
            new GameButtonConfig { title = "Tile Flip", sceneName = "TileFlip", tintColor = new Color(1f, 0.96f, 0.86f, 1f) }
        };

        [Header("Tombol Keluar")]
        [SerializeField] private string exitButtonText = "Keluar";
        [SerializeField] private Vector2 exitButtonSize = new Vector2(260f, 76f);
        [SerializeField] private Color exitButtonColor = new Color(0.88f, 0.28f, 0.34f, 1f);

        [Header("Opsi Build")]
        [SerializeField] private bool buildOnAwakeIfMissing = false;
        [SerializeField] private bool rebuildExistingRoot = true;

        private const string MenuRootName = "FIVEFUN_MainMenu_UI";

        private void Awake()
        {
            if (buildOnAwakeIfMissing && transform.Find(MenuRootName) == null)
            {
                BuildMainMenu();
            }
        }

        [ContextMenu("Build FIVE-FUN Main Menu UI")]
        public void BuildMainMenu()
        {
            EnsureEventSystem();

            Canvas canvas = GetOrCreateCanvas();

            Transform existingRoot = canvas.transform.Find(MenuRootName);
            if (existingRoot != null)
            {
                if (rebuildExistingRoot)
                {
#if UNITY_EDITOR
                    if (!Application.isPlaying)
                        Undo.DestroyObjectImmediate(existingRoot.gameObject);
                    else
                        Destroy(existingRoot.gameObject);
#else
                    Destroy(existingRoot.gameObject);
#endif
                }
                else
                {
                    Debug.LogWarning($"'{MenuRootName}' sudah ada. Aktifkan 'Rebuild Existing Root' untuk membuat ulang.");
                    return;
                }
            }

            GameObject menuRoot = new GameObject(MenuRootName, typeof(RectTransform));
            menuRoot.transform.SetParent(canvas.transform, false);
            RectTransform rootRect = menuRoot.GetComponent<RectTransform>();
            StretchFull(rootRect);

            // 1. Background gambar milik sendiri
            GameObject bgObj = new GameObject("Background_Custom", typeof(RectTransform), typeof(Image));
            bgObj.transform.SetParent(menuRoot.transform, false);
            RectTransform bgRect = bgObj.GetComponent<RectTransform>();
            StretchFull(bgRect);
            Image bgImage = bgObj.GetComponent<Image>();
            bgImage.sprite = customBackgroundSprite;
            bgImage.color = customBackgroundSprite != null ? backgroundColor : new Color(0.16f, 0.18f, 0.26f, 1f);
            bgImage.preserveAspect = preserveBackgroundAspect;
            bgImage.raycastTarget = true;

            // 2. Judul FIVE-FUN
            GameObject titleObj = new GameObject("Title_FIVE_FUN", typeof(RectTransform));
            titleObj.transform.SetParent(menuRoot.transform, false);
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchorMin = new Vector2(0.5f, 1f);
            titleRect.anchorMax = new Vector2(0.5f, 1f);
            titleRect.pivot = new Vector2(0.5f, 1f);
            titleRect.anchoredPosition = new Vector2(0f, -70f);
            titleRect.sizeDelta = new Vector2(1000f, 110f);

            TextMeshProUGUI titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
            titleTmp.text = menuTitle;
            titleTmp.fontSize = 68f;
            titleTmp.fontStyle = FontStyles.Bold;
            titleTmp.alignment = TextAlignmentOptions.Center;
            titleTmp.color = Color.white;
            titleTmp.raycastTarget = false;

            // 3. Container 4 tombol oval pilihan game
            GameObject gamesContainer = new GameObject("FourGames_OvalContainer", typeof(RectTransform), typeof(VerticalLayoutGroup));
            gamesContainer.transform.SetParent(menuRoot.transform, false);
            RectTransform gamesRect = gamesContainer.GetComponent<RectTransform>();
            gamesRect.anchorMin = new Vector2(0.5f, 0.5f);
            gamesRect.anchorMax = new Vector2(0.5f, 0.5f);
            gamesRect.pivot = new Vector2(0.5f, 0.5f);
            gamesRect.anchoredPosition = new Vector2(0f, 15f);

            float totalHeight = (fourGames.Count * ovalButtonSize.y) + (Mathf.Max(0, fourGames.Count - 1) * buttonSpacing);
            gamesRect.sizeDelta = new Vector2(ovalButtonSize.x + 40f, totalHeight + 20f);

            VerticalLayoutGroup layout = gamesContainer.GetComponent<VerticalLayoutGroup>();
            layout.spacing = buttonSpacing;
            layout.childAlignment = TextAnchor.MiddleCenter;
            layout.childControlWidth = false;
            layout.childControlHeight = false;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = false;

            Sprite fallbackOval = sharedOvalSprite != null ? sharedOvalSprite : CreateProceduralOvalSprite();
            List<GameLaunchEntry> builtEntries = new List<GameLaunchEntry>();

            for (int i = 0; i < fourGames.Count; i++)
            {
                GameButtonConfig cfg = fourGames[i];
                Sprite spriteToUse = cfg.customOvalSprite != null ? cfg.customOvalSprite : fallbackOval;
                Color tintToUse = cfg.tintColor.a > 0f ? cfg.tintColor : defaultOvalColor;

                CreateOvalButton(
                    parent: gamesContainer.transform,
                    objectName: $"Btn_Oval_{SanitizeName(cfg.title)}",
                    labelText: cfg.title,
                    size: ovalButtonSize,
                    sprite: spriteToUse,
                    buttonColor: tintToUse,
                    textColor: labelTextColor,
                    fontSize: 28f,
                    out Button createdBtn,
                    out Image createdImg,
                    out TMP_Text createdLabel
                );

                builtEntries.Add(new GameLaunchEntry
                {
                    displayTitle = cfg.title,
                    sceneName = cfg.sceneName,
                    customButtonSprite = cfg.customOvalSprite,
                    buttonTint = tintToUse,
                    boundButton = createdBtn,
                    boundImage = createdImg,
                    boundLabel = createdLabel
                });
            }

            // 4. Tombol Keluar di bagian bawah
            CreateOvalButton(
                parent: menuRoot.transform,
                objectName: "Btn_Exit_FIVEFUN",
                labelText: exitButtonText,
                size: exitButtonSize,
                sprite: fallbackOval,
                buttonColor: exitButtonColor,
                textColor: Color.white,
                fontSize: 26f,
                out Button exitBtn,
                out _,
                out TMP_Text exitLabel
            );

            RectTransform exitRect = exitBtn.GetComponent<RectTransform>();
            exitRect.anchorMin = new Vector2(0.5f, 0f);
            exitRect.anchorMax = new Vector2(0.5f, 0f);
            exitRect.pivot = new Vector2(0.5f, 0f);
            exitRect.anchoredPosition = new Vector2(0f, 55f);

            // 5. Status info kecil di atas tombol keluar
            GameObject statusObj = new GameObject("Status_Text", typeof(RectTransform));
            statusObj.transform.SetParent(menuRoot.transform, false);
            RectTransform statusRect = statusObj.GetComponent<RectTransform>();
            statusRect.anchorMin = new Vector2(0.5f, 0f);
            statusRect.anchorMax = new Vector2(0.5f, 0f);
            statusRect.pivot = new Vector2(0.5f, 0f);
            statusRect.anchoredPosition = new Vector2(0f, 142f);
            statusRect.sizeDelta = new Vector2(900f, 40f);

            TextMeshProUGUI statusTmp = statusObj.AddComponent<TextMeshProUGUI>();
            statusTmp.text = string.Empty;
            statusTmp.fontSize = 20f;
            statusTmp.alignment = TextAlignmentOptions.Center;
            statusTmp.color = new Color(1f, 0.95f, 0.65f, 1f);
            statusTmp.raycastTarget = false;

            // 6. Hubungkan ke FIVEFUN_MainMenuController
            FIVEFUN_MainMenuController controller = GetComponent<FIVEFUN_MainMenuController>();
            if (controller == null)
            {
                controller = gameObject.AddComponent<FIVEFUN_MainMenuController>();
            }

            controller.RegisterRuntimeUI(
                headerTitle: titleTmp,
                bgImage: bgImage,
                builtEntries: builtEntries,
                quitBtn: exitBtn,
                quitLabel: exitLabel,
                infoText: statusTmp
            );

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                EditorUtility.SetDirty(menuRoot);
                EditorUtility.SetDirty(controller);
                EditorUtility.SetDirty(this);
            }
#endif
        }

        private Canvas GetOrCreateCanvas()
        {
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas != null) return canvas;

            GameObject canvasObj = new GameObject("FIVEFUN_Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvas = canvasObj.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            CanvasScaler scaler = canvasObj.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            return canvas;
        }

        private void EnsureEventSystem()
        {
            if (FindObjectOfType<EventSystem>() != null) return;

            GameObject eventSystemObj = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                Undo.RegisterCreatedObjectUndo(eventSystemObj, "Create EventSystem");
            }
#endif
        }

        private void CreateOvalButton(
            Transform parent,
            string objectName,
            string labelText,
            Vector2 size,
            Sprite sprite,
            Color buttonColor,
            Color textColor,
            float fontSize,
            out Button button,
            out Image image,
            out TMP_Text labelTmp)
        {
            GameObject btnObj = new GameObject(objectName, typeof(RectTransform), typeof(Image), typeof(Button));
            btnObj.transform.SetParent(parent, false);

            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.sizeDelta = size;

            image = btnObj.GetComponent<Image>();
            image.sprite = sprite;
            image.color = buttonColor;
            image.type = Image.Type.Simple;
            image.preserveAspect = false;

            button = btnObj.GetComponent<Button>();
            button.targetGraphic = image;

            GameObject textObj = new GameObject("Label", typeof(RectTransform));
            textObj.transform.SetParent(btnObj.transform, false);
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            StretchFull(textRect);

            TextMeshProUGUI tmp = textObj.AddComponent<TextMeshProUGUI>();
            tmp.text = labelText;
            tmp.fontSize = fontSize;
            tmp.fontStyle = FontStyles.Bold;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = textColor;
            tmp.enableWordWrapping = true;
            tmp.raycastTarget = false;

            labelTmp = tmp;
        }

        private Sprite CreateProceduralOvalSprite()
        {
            const int width = 256;
            const int height = 128;

            Texture2D tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.name = "FIVEFUN_OvalSprite_Runtime";
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            float rx = width * 0.48f;
            float ry = height * 0.48f;
            float cx = width * 0.5f;
            float cy = height * 0.5f;

            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    float nx = (x - cx) / rx;
                    float ny = (y - cy) / ry;
                    float dist = Mathf.Sqrt((nx * nx) + (ny * ny));

                    float alpha = Mathf.Clamp01((1.02f - dist) / 0.04f);
                    tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
                }
            }

            tex.Apply();
            return Sprite.Create(tex, new Rect(0f, 0f, width, height), new Vector2(0.5f, 0.5f), 100f);
        }

        private void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private string SanitizeName(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "Game";
            return raw.Replace("'", string.Empty).Replace(" ", "_");
        }
    }
}