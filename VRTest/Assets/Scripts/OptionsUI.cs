using UnityEngine;
using UnityEngine.UIElements;

public class OptionsUI : MonoBehaviour
{
    private MainMenuUI mainMenuUI;

    void Start()
    {
        mainMenuUI =
            FindAnyObjectByType<MainMenuUI>();

        VisualElement root =
            GetComponent<UIDocument>().rootVisualElement;

        Button backButton =
            root.Q<Button>("Back");

        if (backButton != null)
        {
            backButton.clicked += OnBackPressed;
        }
    }

    void OnBackPressed()
    {
        if (mainMenuUI != null)
        {
            mainMenuUI.CloseOptionsUI();
        }
    }
}