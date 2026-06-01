using System.Collections.Generic;
using UnityEngine;
using Unity.XR.CoreUtils;

public class DungeonManager : MonoBehaviour
{
    [Header("Special Rooms")]
    public Room mainMenuRoom;
    public Room startRoom;
    public Room bossRoom;

    [Header("Random Rooms")]
    public List<Room> randomRooms;

    [Header("VR")]
    public XROrigin xrOrigin;

    private List<Room> layout = new List<Room>();

    private int currentIndex = -1;
    private bool dungeonStarted = false;

    void Start()
    {
        GenerateDungeon();

        // Player starts in Main Menu room
        TeleportToRoom(mainMenuRoom);

        Debug.Log("Player spawned in Main Menu");
    }

    // =========================
    // GENERATE DUNGEON ORDER
    // =========================
    void GenerateDungeon()
    {
        Shuffle(randomRooms);

        layout.Clear();

        // Start room first
        layout.Add(startRoom);

        // Random rooms
        foreach (Room room in randomRooms)
        {
            layout.Add(room);
        }

        // Boss room last
        layout.Add(bossRoom);

        PrintLayout();
    }

    // =========================
    // LOAD BUTTON
    // =========================
    public void StartDungeon()
    {
        if (dungeonStarted)
            return;

        dungeonStarted = true;

        currentIndex = 0;

        TeleportToRoom(layout[currentIndex]);

        Debug.Log("Dungeon Started");
    }

    // =========================
    // NEXT ROOM BUTTON
    // =========================
    public void GoToNextRoom()
    {
        if (!dungeonStarted)
            return;

        currentIndex++;

        if (currentIndex >= layout.Count)
        {
            Debug.Log("Dungeon Complete!");
            return;
        }

        TeleportToRoom(layout[currentIndex]);
    }

    // =========================
    // VR SAFE TELEPORT
    // =========================
    void TeleportToRoom(Room room)
    {
        if (xrOrigin == null)
        {
            Debug.LogError("XR Origin missing!");
            return;
        }

        if (room == null || room.spawnPoint == null)
        {
            Debug.LogError("Room or SpawnPoint missing!");
            return;
        }

        xrOrigin.MoveCameraToWorldLocation(
            room.spawnPoint.position
        );

        Debug.Log("Teleported to: " + room.roomName);
    }

    // =========================
    // DEBUG
    // =========================
    void PrintLayout()
    {
        Debug.Log("=== DUNGEON ORDER ===");

        foreach (Room room in layout)
        {
            Debug.Log(room.roomName);
        }
    }

    // =========================
    // SHUFFLE
    // =========================
    void Shuffle(List<Room> list)
    {
        for (int i = 0; i < list.Count; i++)
        {
            int rand = Random.Range(i, list.Count);

            Room temp = list[i];
            list[i] = list[rand];
            list[rand] = temp;
        }
    }
}