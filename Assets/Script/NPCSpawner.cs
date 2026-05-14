using UnityEngine;
using System.Collections.Generic;

public class NPCSpawner : MonoBehaviour
{

    public class NPCInfo {
        public string name;
        public float timeEnterd;
        public string type;

        public NPCInfo(string name, float timeEntered, string type)
        {
            this.name = name;
            this.timeEnterd = timeEntered;
            this.type = type;
        }
    }


    public GameObject npcPrefabA;
    public GameObject npcPrefabB;
    public Transform spawnPoint;
    public NotificationManager notificationManager;

    private List<NPCInfo> npcList = new List<NPCInfo>();
    private int count = 0;

    void Start()
    {
        InvokeRepeating("SpawnNPC", 2f, 45f);
    }

    void SpawnNPC()
    { 
        GameObject chosenPrefab = (count % 2 == 0) ? npcPrefabA: npcPrefabB;
        string npcType = "Patient has been added";

        if (chosenPrefab == null || spawnPoint == null)
        {
            Debug.LogError("Prefab or spawn point not assigned.");
            return;
        }

        Instantiate(chosenPrefab, spawnPoint.position, Quaternion.identity);

        string npcName = " (" + npcType + ")";
        notificationManager.AddPatient(npcName);

        count++;
    }
}
