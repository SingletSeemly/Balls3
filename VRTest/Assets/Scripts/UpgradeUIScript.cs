using UnityEngine;
using UnityEngine.UIElements;

public class UpgradeUIScript : MonoBehaviour
{
    private UIDocument uiDocument;

    void Start()
    {
        uiDocument = GetComponent<UIDocument>();
        Button closeButton = uiDocument.rootVisualElement.Q<Button>("CloseButton");
        closeButton.clicked += () =>
        {
            gameObject.SetActive(false);
        };
        //==========================================================================================//

        // SETUP DIFFERENT BUTTON GROUPS
        SetupUpgradeButton(
            "RecSpeedButton",
            new string[] { "RecUpgrade1", "RecUpgrade2", "RecUpgrade3" },
            Color.green
        );

        SetupUpgradeButton(
            "ViewsButton",
            new string[] { "ViewsUpgrade1", "ViewsUpgrade2", "ViewsUpgrade3" },
            Color.green
        );
        SetupUpgradeButton(
            "RangeButton",
            new string[] { "RangeUpgrade1", "RangeUpgrade2", "RangeUpgrade3" },
            Color.green
        );
        SetupUpgradeButton(
           "ChargesButton",
           new string[] { "ChargeUpgrade1", "ChargeUpgrade2", "ChargeUpgrade3" },
           Color.green
       );
        SetupUpgradeButton(
          "StunButton",
          new string[] { "StunUpgrade1", "StunUpgrade2", "StunUpgrade3" },
          Color.green
      );
        SetupUpgradeButton(
          "SpeedButton",
          new string[] { "SpeedUpgrade1", "SpeedUpgrade2", "SpeedUpgrade3" },
          Color.green
      );
        SetupUpgradeButton(
       "StaminaButton",
       new string[] { "StaminaUpgrade1", "StaminaUpgrade2", "StaminaUpgrade3" },
       Color.green
   );
    }
    //==========================Changes color of UI Elements=========================================//
    void SetupUpgradeButton(string buttonName, string[] elementNames, Color color)
    {
        VisualElement root = uiDocument.rootVisualElement;

        Button button = root.Q<Button>(buttonName);

        VisualElement[] elements = new VisualElement[elementNames.Length];

        for (int i = 0; i < elementNames.Length; i++)
        {
            elements[i] = root.Q<VisualElement>(elementNames[i]);
        }

        int currentIndex = 0;

        button.clicked += () =>
        {
            // Stop if finished
            if (currentIndex >= elements.Length)
                return;

            // Change current element
            elements[currentIndex].style.backgroundColor = color;

            // Next element
            currentIndex++;
        };
    }
}