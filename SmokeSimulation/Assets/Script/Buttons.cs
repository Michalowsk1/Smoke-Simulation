using System;
using UnityEngine;

public class Buttons : MonoBehaviour
{
    public static bool SpawnOpen;
    [SerializeField] GameObject SpawnContents;
    [SerializeField] GameObject GraphSpawner;
    [SerializeField] GameObject VariableContents;
    [SerializeField] GameObject ExtraContents;

    [SerializeField] GameObject[] Contents;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawnOpen = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
    }

    public void SpawnSmoke()
    {
        SmokeSpawner.callSpawn = true;
    }

    public void StartSim()
    {
        SystemManager.simulationRunning = true;
    }

    public void OpenSpawnTab()
    {
        ManangeTabChange(SpawnContents);
        SpawnOpen = true;
        GraphSpawner.SetActive(true);
    }

    public void OpenVariableTab()
    {
        ManangeTabChange(VariableContents);
    }

    public void OpenExtraTab()
    {
        ManangeTabChange(ExtraContents);
    }

    public void ManangeTabChange(GameObject selected)
    {
        foreach(GameObject go in Contents)
        {
            go.SetActive(false);
            SpawnOpen = false;
        }
        selected.SetActive(true);
    }
}
