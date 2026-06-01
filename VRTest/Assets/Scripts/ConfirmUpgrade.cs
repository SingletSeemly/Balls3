using UnityEngine;
using UnityEngine.UIElements;

public class ConfirmUpgrade : MonoBehaviour
{
    [Header("Next UI")]
    public GameObject nextUIPrefab;     // Assign your new UI prefab in Inspector
    public Transform spawnPoint;        // Empty GameObject where UI will appear

    [Header("Current UI")]
    public GameObject currentUI;        // Current UI object to close

    void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        Button yesButton = root.Q<Button>("Yes");
        Button noButton = root.Q<Button>("No");

        if (yesButton != null)
            yesButton.clicked += OnYesClicked;

        if (noButton != null)
            noButton.clicked += OnNoClicked;
    }

    void OnYesClicked()
    {
        // Close current UI
        if (currentUI != null)
            currentUI.SetActive(false);

        // Spawn new UI
        if (nextUIPrefab != null && spawnPoint != null)
        {
            Instantiate(
                nextUIPrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );
        }
    }

    void OnNoClicked()
    {
        // Just close current UI
        if (currentUI != null)
            currentUI.SetActive(false);
    }
}