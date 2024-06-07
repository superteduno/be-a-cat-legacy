using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using easyInputs;

public class spawngun : MonoBehaviour
{
    [Header("MADE BY PINK_ROSE_GT GIVE CREDIT EVEN IF EDITED")]

    public GameObject item;
    public Transform PlaceToSpawn;

    public float spawnCooldown = 1.0f; // The cooldown time in seconds
    private float spawnTimer = 0.0f; // The current elapsed time since last spawn

    // Update is called once per frame
    void Update()
    {
        // Check if enough time has elapsed since last spawn
        if (spawnTimer <= 0.0f && EasyInputs.GetTriggerButtonDown(EasyHand.RightHand))
        {
            SpawnObject();
        }

        // Update the spawn timer
        if (spawnTimer > 0.0f)
        {
            spawnTimer -= Time.deltaTime;
        }
    }

    // Public method to spawn the object
    public void SpawnObject()
    {
        Instantiate(item, PlaceToSpawn.position, PlaceToSpawn.rotation);

        // Reset the spawn timer
        spawnTimer = spawnCooldown;
    }
}

#if UNITY_EDITOR
[CustomEditor(typeof(spawngun))]
public class SpawnGunScriptTriggerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        base.OnInspectorGUI();

        spawngun spawnGunScript = (spawngun)target;

        GUILayout.Space(10);

        if (GUILayout.Button("Spawn"))
        {
            spawnGunScript.SpawnObject();
        }
    }
}
#endif
