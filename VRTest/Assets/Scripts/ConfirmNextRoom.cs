using UnityEngine;
using UnityEngine.UIElements;

public class ConfirmNextRoom : MonoBehaviour
{
    private DungeonManager dungeonManager;

    void Start()
    {
        dungeonManager = FindAnyObjectByType<DungeonManager>();

        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        Button yes = root.Q<Button>("Yes");
        Button no = root.Q<Button>("No");

        if (yes != null)
            yes.clicked += OnYes;

        if (no != null)
            no.clicked += OnNo;
    }

    void OnYes()
    {
        Debug.Log("YES clicked");

        if (dungeonManager != null)
            dungeonManager.GoToNextRoom();
    }

    void OnNo()
    {
        gameObject.SetActive(false);
        Debug.Log("NO clicked");
    }
}