using UnityEngine;
using System.Collections.Generic;

public class SystemManager : MonoBehaviour
{
    public static List<GameObject> smokes = new List<GameObject>();
    public static GameObject selectedSmoke;
    public static bool simulationRunning;
    public Buttons buttons;
    void Start()
    {
        simulationRunning = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        ManageSelection();

        if (smokes.Count == 0)
        {
            simulationRunning = false;
        }
    }

    void ManageSelection()
    {
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D ray = Physics2D.Raycast(worldPos, Vector2.zero);

        if (Input.GetMouseButton(0) && !simulationRunning)
        {
            if (ray.collider != null && ray.collider.tag == "Smoke")
            {
                selectedSmoke = ray.collider.gameObject;
            }
        }

        if (Input.GetMouseButton(1))
        {
            selectedSmoke = null;
            buttons.OpenSpawnTab();
        }

    }
}
