#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class MainMenuBuilder
{
    private const string MenuScenePath = "Assets/GameHub/Scenes/MainMenu.unity";
    private const string JudulHub = "GAME HUB KELOMPOK";

    private struct GameEntry
    {
        public string labelTombol;
        public string sceneName;

        public GameEntry(string labelTombol, string sceneName)
        {
            this.labelTombol = labelTombol;
            this.sceneName = sceneName;
        }
    }

    // Isi daftar game seluruh anggota kelompok di sini
    private static readonly GameEntry[] DaftarGame =
    {
        new GameEntry("Poppy's World (Annisa)", "PoppysWorld_Annisa"),
        // new GameEntry("Game Anggota 2", "NamaSceneAnggota2"),
        // new GameEntry("Game Anggota 3", "NamaSceneAnggota3"),
    };

    [MenuItem("Tools/GameHub/Generate MainMenu Scene & Build Settings")]
    public static void GenerateMainMenu()
    {
        EnsureDirectoryExists(Path.GetDirectoryName(MenuScenePath));

        Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        GameObject camObj = new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        Camera cam = camObj.AddComponent<Camera>();
        cam.clearFlags = CameraClearFlags.SolidColor;
        cam.backgroundColor = new Color(0.10f, 0.12f, 0.18f, 1f);
        cam.orthographic = true;

        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<EventSystem>();
        eventSystemObj.AddComponent<StandaloneInputModule>();

        GameObject controllerObj = new GameObject("MenuController");
        MainMenuController controller = controllerObj.AddComponent<MainMenuController>();

        GameObject canvasObj = new GameObject("Canvas_MainMenu");
        Canvas canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.matchWidthOrHeight = 0.5f;

        canvasObj.AddComponent<GraphicRaycaster>();

        GameObject titleObj = new GameObject("Title_Text");
        titleObj.transform.SetParent(canvasObj.transform, false);
        RectTransform titleRect = titleObj.AddComponent<RectTransform>();
        titleRect.anchorMin = new Vector2(0.5f, 0.78f);
        titleRect.anchorMax = new Vector2(0.5f, 0.78f);
        titleRect.sizeDelta = new Vector2(1200f, 120f);
        titleRect.anchoredPosition = Vector2.zero;

        TextMeshProUGUI titleTmp = titleObj.AddComponent<TextMeshProUGUI>();
        titleTmp.text = JudulHub;
        titleTmp.fontSize = 54;
        titleTmp.fontStyle = FontStyles.Bold;
        titleTmp.alignment = TextAlignmentOptions.Center;
        titleTmp.color = Color.white;

        GameObject listObj = new GameObject("GameButtons_Container");
        listObj.transform.SetParent(canvasObj.transform, false);
        RectTransform listRect = listObj.AddComponent<RectTransform>();
        listRect.anchorMin = new Vector2(0.5f, 0.45f);
        listRect.anchorMax = new Vector2(0.5f, 0.45f);
        listRect.sizeDelta = new Vector2(640f, 520f);
        listRect.anchoredPosition = Vector2.zero;

        VerticalLayoutGroup layout = listObj.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 24f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childControlWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandWidth = true;
        layout.childForceExpandHeight = false;

        foreach (GameEntry entry in DaftarGame)
        {
            Button btn = CreateGameButton(listObj.transform, entry.labelTombol);
            UnityEventTools.AddStringPersistentListener(
                btn.onClick,
                controller.BukaScene,
                entry.sceneName
            );
        }

        Button exitBtn = CreateGameButton(canvasObj.transform, "Keluar");
        RectTransform exitRect = exitBtn.GetComponent<RectTransform>();
        exitRect.anchorMin = new Vector2(0.5f, 0.12f);
        exitRect.anchorMax = new Vector2(0.5f, 0.12f);
        exitRect.sizeDelta = new Vector2(300f, 70f);
        exitRect.anchoredPosition = Vector2.zero;
        exitBtn.GetComponent<Image>().color = new Color(0.65f, 0.18f, 0.22f, 1f);
        UnityEventTools.AddPersistentListener(exitBtn.onClick, controller.KeluarGame);

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene, MenuScenePath);

        UpdateBuildSettings();
        AssetDatabase.Refresh();
    }

    private static Button CreateGameButton(Transform parent, string label)
    {
        GameObject btnObj = new GameObject("Btn_" + label);
        btnObj.transform.SetParent(parent, false);

        RectTransform rect = btnObj.AddComponent<RectTransform>();
        rect.sizeDelta = new Vector2(600f, 84f);

        Image img = btnObj.AddComponent<Image>();
        img.color = new Color(0.20f, 0.48f, 0.85f, 1f);

        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = img;

        GameObject txtObj = new GameObject("Text (TMP)");
        txtObj.transform.SetParent(btnObj.transform, false);
        RectTransform txtRect = txtObj.AddComponent<RectTransform>();
        txtRect.anchorMin = Vector2.zero;
        txtRect.anchorMax = Vector2.one;
        txtRect.sizeDelta = Vector2.zero;
        txtRect.anchoredPosition = Vector2.zero;

        TextMeshProUGUI tmp = txtObj.AddComponent<TextMeshProUGUI>();
        tmp.text = label;
        tmp.fontSize = 30;
        tmp.fontStyle = FontStyles.Bold;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.color = Color.white;

        return btn;
    }

    private static void UpdateBuildSettings()
    {
        List<EditorBuildSettingsScene> buildScenes = new List<EditorBuildSettingsScene>();
        HashSet<string> addedPaths = new HashSet<string>();

        AddSceneIfExists(MenuScenePath, buildScenes, addedPaths);

        string[] allSceneGuids = AssetDatabase.FindAssets("t:Scene");
        foreach (GameEntry entry in DaftarGame)
        {
            if (string.IsNullOrWhiteSpace(entry.sceneName)) continue;

            foreach (string guid in allSceneGuids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (Path.GetFileNameWithoutExtension(path) == entry.sceneName)
                {
                    AddSceneIfExists(path, buildScenes, addedPaths);
                    break;
                }
            }
        }

        foreach (EditorBuildSettingsScene existing in EditorBuildSettings.scenes)
        {
            AddSceneIfExists(existing.path, buildScenes, addedPaths);
        }

        EditorBuildSettings.scenes = buildScenes.ToArray();
    }

    private static void AddSceneIfExists(
        string path,
        List<EditorBuildSettingsScene> targetList,
        HashSet<string> addedPaths)
    {
        if (string.IsNullOrEmpty(path)) return;
        if (addedPaths.Contains(path)) return;
        if (!File.Exists(path)) return;

        addedPaths.Add(path);
        targetList.Add(new EditorBuildSettingsScene(path, true));
    }

    private static void EnsureDirectoryExists(string assetDirPath)
    {
        if (string.IsNullOrEmpty(assetDirPath)) return;
        if (!AssetDatabase.IsValidFolder(assetDirPath))
        {
            string parent = Path.GetDirectoryName(assetDirPath)?.Replace("\\", "/");
            string folderName = Path.GetFileName(assetDirPath);
            if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(folderName))
            {
                AssetDatabase.CreateFolder(parent, folderName);
            }
        }
    }
}
#endif