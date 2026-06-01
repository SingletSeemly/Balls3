using UnityEngine;
using UnityEngine.UIElements;

public class PlayerDetection : MonoBehaviour
{
    [Header("Detection")]
    public float detectionRadius = 5f;
    public string playerTag = "Player";

    [Header("Spawn")]
    public GameObject prefabToSpawn;
    public Transform spawnPoint;

    [Header("UI Toolkit")]
    public UIDocument uiDocument;
    public string elementName = "Popup";

    private Transform player;
    private VisualElement targetElement;
    private bool isPlayerNearby = false;

    private GameObject spawnedObject;

    void Start()
    {
        // FIND PLAYER
        GameObject playerObject = GameObject.FindGameObjectWithTag(playerTag);

        if (playerObject != null)
        {
            player = playerObject.transform;
        }
        else
        {
            Debug.LogWarning("No object with tag '" + playerTag + "' found.");
        }

        // GET UI ELEMENT
        if (uiDocument != null)
        {
            targetElement = uiDocument.rootVisualElement.Q<VisualElement>(elementName);

            // HIDE UI AT START
            if (targetElement != null)
            {
                targetElement.style.display = DisplayStyle.None;
            }
        }
    }

    void Update()
    {
        if (player == null)
            return;

        float distance = Vector3.Distance(transform.position, player.position);

        // =========================
        // PLAYER ENTERS RANGE
        // =========================
        if (distance <= detectionRadius)
        {
            if (!isPlayerNearby)
            {
                isPlayerNearby = true;

                Debug.Log("Player ENTERED detection range (" + distance + ")");

                // SHOW UI
                if (targetElement != null)
                    targetElement.style.display = DisplayStyle.Flex;

                // SPAWN PREFAB
                if (prefabToSpawn != null &&
                    spawnPoint != null &&
                    spawnedObject == null)
                {
                    spawnedObject = Instantiate(
                        prefabToSpawn,
                        spawnPoint.position,
                        spawnPoint.rotation
                    );

                    Debug.Log("Prefab spawned at: " + spawnPoint.position);
                }
            }
        }

        // =========================
        // PLAYER LEAVES RANGE
        // =========================
        else
        {
            if (isPlayerNearby)
            {
                isPlayerNearby = false;

                Debug.Log("Player LEFT detection range (" + distance + ")");

                // HIDE UI
                if (targetElement != null)
                    targetElement.style.display = DisplayStyle.None;

                // CLOSE MAIN SPAWNED OBJECT
                if (spawnedObject != null)
                {
                    Destroy(spawnedObject);
                    spawnedObject = null;

                    Debug.Log("Main spawned UI destroyed");
                }

                // CLOSE ALL OTHER SPAWNED UI OBJECTS
                GameObject[] spawnedUIs =
                    GameObject.FindGameObjectsWithTag("SpawnedUI");

                foreach (GameObject ui in spawnedUIs)
                {
                    Destroy(ui);
                }

                Debug.Log("All spawned UIs closed");
            }
        }
    }

    // DRAW DETECTION RADIUS
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}