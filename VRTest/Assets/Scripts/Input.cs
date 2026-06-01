using UnityEngine;
using UnityEngine.UIElements;
using TMPro;

public class VRInputTest : MonoBehaviour
{       void Start()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;
        Button Yes = root.Q<Button>("Yes");
        Button No = root.Q<Button>("No");

        if (Yes != null)
            Yes.clicked += () => Debug.Log("Yes");

        if (No != null)
            No.clicked += () => Debug.Log("No");
    }

}
