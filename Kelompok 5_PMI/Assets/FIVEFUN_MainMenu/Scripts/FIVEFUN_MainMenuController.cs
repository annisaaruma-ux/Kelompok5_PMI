using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace FIVEFUN.MainMenu
{
    [System.Serializable]
    public class GameLaunchEntry
    {
        [Tooltip("Label tampilan pada tombol oval di menu FIVE-FUN")]
        public string displayTitle;

        [Tooltip("Nama exact scene di Build Settings (kosongkan jika belum ada scene-nya)")]
        public string sceneName;

        [Tooltip("Opsional: sprite khusus untuk tombol oval ini")]
        public Sprite customButtonSprite;

        [Tooltip("Opsional: warna tint khusus untuk tombol oval ini")]
        public Color buttonTint = Color.white;

        [HideInInspector] public Button boundButton;
        [HideInInspector] public Image boundImage;
        [HideInInspector] public TMP_Text boundLabel;
    }

    public class FIVEFUN_MainMenuController : MonoBehaviour
    {
        [Header("Identitas Hub")]
        [SerializeField] private string hubTitle = "FIVE-FUN";
        [SerializeField] private TMP_Text titleText;

        [Header("Background Custom")]
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Sprite customBackgroundSprite;
        [SerializeField] private Color backgroundTint = Color.white;
        [SerializeField] private bool preserveBackgroundAspect = false;

        [Header("4 Tombol Oval Pilihan Game")]
        [SerializeField]
        private List<GameLaunchEntry> gameEntries = new List<GameLaunchEntry>
        {
            new GameLaunchEntry { displayTitle = "Poppy's World", sceneName = "PoppysWorld_Annisa", buttonTint = Color.white },
            new GameLaunchEntry { displayTitle = "Forensic Room", sceneName = "ForensicRoom", buttonTint = Color.white },
            new GameLaunchEntry { displayTitle = "Petak Umpet Stealth 2D", sceneName = "PetakUmpetStealth2D", buttonTint = Color.white },
            new GameLaunchEntry { displayTitle = "Tile Flip", sceneName = "TileFlip", buttonTint = Color.white }
        };

        [Header("Tombol Keluar")]
        [SerializeField] private Button exitButton;
        [SerializeField] private TMP_Text exitButtonLabel;
        [SerializeField] private string exitLabelText = "Keluar";

        [Header("Feedback Status / Info")]
        [SerializeField] private TMP_Text statusText;

        private void Awake()
        {
            ApplyHubVisuals();
            BindButtons();
        }

        public void ApplyHubVisuals()
        {
            if (titleText != null)
            {
                titleText.text = hubTitle;
            }

            if (backgroundImage != null)
            {
                if (customBackgroundSprite != null)
                {
                    backgroundImage.sprite = customBackgroundSprite;
                }

                backgroundImage.color = backgroundTint;
                backgroundImage.preserveAspect = preserveBackgroundAspect;
            }

            if (exitButtonLabel != null && !string.IsNullOrWhiteSpace(exitLabelText))
            {
                exitButtonLabel.text = exitLabelText;
            }

            foreach (GameLaunchEntry entry in gameEntries)
            {
                if (entry == null) continue;

                if (entry.boundLabel != null && !string.IsNullOrWhiteSpace(entry.displayTitle))
                {
                    entry.boundLabel.text = entry.displayTitle;
                }

                if (entry.boundImage != null)
                {
                    if (entry.customButtonSprite != null)
                    {
                        entry.boundImage.sprite = entry.customButtonSprite;
                    }

                    entry.boundImage.color = entry.buttonTint;
                }
            }
        }

        public void RegisterRuntimeUI(
            TMP_Text headerTitle,
            Image bgImage,
            List<GameLaunchEntry> builtEntries,
            Button quitBtn,
            TMP_Text quitLabel,
            TMP_Text infoText)
        {
            titleText = headerTitle;
            backgroundImage = bgImage;
            exitButton = quitBtn;
            exitButtonLabel = quitLabel;
            statusText = infoText;

            if (builtEntries != null && builtEntries.Count > 0)
            {
                gameEntries = builtEntries;
            }

            ApplyHubVisuals();
            BindButtons();
        }

        private void BindButtons()
        {
            for (int i = 0; i < gameEntries.Count; i++)
            {
                GameLaunchEntry entry = gameEntries[i];
                if (entry == null || entry.boundButton == null) continue;

                int capturedIndex = i;
                entry.boundButton.onClick.RemoveAllListeners();
                entry.boundButton.onClick.AddListener(() => LaunchGameByIndex(capturedIndex));
            }

            if (exitButton != null)
            {
                exitButton.onClick.RemoveAllListeners();
                exitButton.onClick.AddListener(ExitApplication);
            }
        }

        public void LaunchGameByIndex(int index)
        {
            if (index < 0 || index >= gameEntries.Count)
            {
                SetStatus("Index game tidak valid.");
                return;
            }

            LaunchGameBySceneName(gameEntries[index].sceneName, gameEntries[index].displayTitle);
        }

        public void LaunchGameBySceneName(string targetSceneName, string gameTitleForLog = "")
        {
            if (string.IsNullOrWhiteSpace(targetSceneName))
            {
                string msg = $"Scene untuk '{gameTitleForLog}' belum diisi di Main Menu Controller.";
                Debug.LogWarning(msg);
                SetStatus(msg);
                return;
            }

            if (!Application.CanStreamedLevelBeLoaded(targetSceneName))
            {
                string msg = $"Scene '{targetSceneName}' belum terdaftar di File -> Build Settings (Scenes In Build).";
                Debug.LogWarning(msg);
                SetStatus(msg);
                return;
            }

            Time.timeScale = 1f;
            SceneManager.LoadScene(targetSceneName);
        }

        public void ExitApplication()
        {
            Debug.Log("FIVE-FUN: Keluar dari aplikasi.");
            SetStatus("Keluar dari FIVE-FUN...");

#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void SetStatus(string message)
        {
            if (statusText != null)
            {
                statusText.text = message;
            }
        }
    }
}