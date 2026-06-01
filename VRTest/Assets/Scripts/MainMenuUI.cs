using UnityEngine;
using UnityEngine.UIElements;

public class MainMenuUI : MonoBehaviour
{
    [Header("UI Prefabs")]
    public GameObject saveFileUIPrefab;
    public GameObject optionsUIPrefab;
    public GameObject creditsUIPrefab;

    [Header("Spawn Point")]
    public Transform uiSpawnPoint;

    private DungeonManager dungeonManager;

    private GameObject currentSaveUI;
    private GameObject currentOptionsUI;
    private GameObject currentCreditsUI;

    void Start()
    {
        dungeonManager = FindAnyObjectByType<DungeonManager>();

        VisualElement root =
            GetComponent<UIDocument>().rootVisualElement;

        // =========================
        // LOAD BUTTON
        // =========================
        Button loadButton = root.Q<Button>("Load");

        if (loadButton != null)
        {
            loadButton.clicked += OnLoadPressed;
        }

        // =========================
        // NEW BUTTON
        // =========================
        Button newButton = root.Q<Button>("New");

        if (newButton != null)
        {
            newButton.clicked += OnNewPressed;
        }

        // =========================
        // OPTIONS BUTTON
        // =========================
        Button optionsButton = root.Q<Button>("Option");

        if (optionsButton != null)
        {
            optionsButton.clicked += OnOptionsPressed;
        }

        // =========================
        // CREDITS BUTTON
        // =========================
        Button creditsButton = root.Q<Button>("Credits");

        if (creditsButton != null)
        {
            creditsButton.clicked += OnCreditsPressed;
        }

        // =========================
        // QUIT BUTTON
        // =========================
        Button quitButton = root.Q<Button>("Quit");

        if (quitButton != null)
        {
            quitButton.clicked += OnQuitPressed;
        }
    }

    // =========================
    // START DUNGEON
    // =========================
    void OnLoadPressed()
    {
        if (dungeonManager != null)
        {
            dungeonManager.StartDungeon();
        }
    }

    // =========================
    // OPEN SAVE FILE UI
    // =========================
    void OnNewPressed()
    {
        if (currentSaveUI != null)
            return;

        if (saveFileUIPrefab != null &&
            uiSpawnPoint != null)
        {
            currentSaveUI = Instantiate(
                saveFileUIPrefab,
                uiSpawnPoint.position,
                uiSpawnPoint.rotation
            );

            Debug.Log("Save File UI Opened");
        }
    }

    // =========================
    // OPEN OPTIONS UI
    // =========================
    void OnOptionsPressed()
    {
        if (currentOptionsUI != null)
            return;

        if (optionsUIPrefab != null &&
            uiSpawnPoint != null)
        {
            currentOptionsUI = Instantiate(
                optionsUIPrefab,
                uiSpawnPoint.position,
                uiSpawnPoint.rotation
            );

            Debug.Log("Options UI Opened");
        }
    }

    // =========================
    // OPEN CREDITS UI
    // =========================
    void OnCreditsPressed()
    {
        if (currentCreditsUI != null)
            return;

        if (creditsUIPrefab != null &&
            uiSpawnPoint != null)
        {
            currentCreditsUI = Instantiate(
                creditsUIPrefab,
                uiSpawnPoint.position,
                uiSpawnPoint.rotation
            );

            Debug.Log("Credits UI Opened");
        }
    }

    // =========================
    // QUIT GAME
    // =========================
    void OnQuitPressed()
    {
        Debug.Log("Quitting Game");

        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // =========================
    // CLOSE SAVE FILE UI
    // =========================
    public void CloseSaveUI()
    {
        if (currentSaveUI != null)
        {
            Destroy(currentSaveUI);

            currentSaveUI = null;

            Debug.Log("Save File UI Closed");
        }
    }

    // =========================
    // CLOSE OPTIONS UI
    // =========================
    public void CloseOptionsUI()
    {
        if (currentOptionsUI != null)
        {
            Destroy(currentOptionsUI);

            currentOptionsUI = null;

            Debug.Log("Options UI Closed");
        }
    }

    // =========================
    // CLOSE CREDITS UI
    // =========================
    public void CloseCreditsUI()
    {
        if (currentCreditsUI != null)
        {
            Destroy(currentCreditsUI);

            currentCreditsUI = null;

            Debug.Log("Credits UI Closed");
        }
    }
}