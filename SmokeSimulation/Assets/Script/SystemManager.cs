using UnityEngine;
using System.Collections.Generic;

public class SystemManager : MonoBehaviour
{
    public static List<GameObject> smokes = new List<GameObject>();
    public static bool simulationRunning;
    void Start()
    {
        simulationRunning = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (smokes.Count == 0)
        {
            smokes.Clear();
            simulationRunning = false;
        }
    }
}
