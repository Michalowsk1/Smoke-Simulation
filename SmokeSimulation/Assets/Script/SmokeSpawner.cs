using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

public class SmokeSpawner : MonoBehaviour
{
    public static bool callSpawn;
    [SerializeField] private GameObject SpawnGraph;
    [SerializeField] private GameObject SimulationWindow;
    [SerializeField] private GameObject Smoke;
    [SerializeField] private GameObject SmokeDud;
    public Vector3 savedSpawnDir;
    private GameObject selectedSmoke;
    private Vector3 mousePos;
    void Start()
    {
        
    }

    void FixedUpdate()
    {
        if(Input.GetMouseButton(0))
        {
            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            SpawnInSimWindow();
        }

        HandleSpawn();
    }

    void SpawnInSimWindow()
    {
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider != null && hit.collider.name == "SpawnBorder")
        {
            if (selectedSmoke == null && !SystemManager.simulationRunning)
            {
                callSpawn = false;
                selectedSmoke = Instantiate(SmokeDud, SpawnPosition(GetPercentageOnSpawnGrapth(mousePos)), quaternion.identity);
                SystemManager.smokes.Add(selectedSmoke);
            }

            if(selectedSmoke != null)
                selectedSmoke.transform.position = SpawnPosition(GetPercentageOnSpawnGrapth(mousePos));
        }
    }
    void HandleSpawn()
    {
        if ((!Buttons.SpawnOpen && selectedSmoke != null) || SystemManager.simulationRunning)
            Destroy(selectedSmoke);

        if (callSpawn && selectedSmoke != null)
        {
            Instantiate(Smoke, selectedSmoke.transform.position, quaternion.identity);
            SystemManager.smokes.Remove(selectedSmoke);
            Destroy(selectedSmoke);
        }
    }

    public static void Spawn()
    {
        callSpawn = true;
    }

    Vector3 GetPercentageOnSpawnGrapth(Vector3 mousePos)
    {
        Vector2 leftBottom = new Vector2(SpawnGraph.transform.position.x - (SpawnGraph.transform.localScale.x / 2), SpawnGraph.transform.position.y - (SpawnGraph.transform.localScale.y / 2));
        Vector2 rightTop = new Vector2(SpawnGraph.transform.position.x + (SpawnGraph.transform.localScale.x / 2), SpawnGraph.transform.position.y + (SpawnGraph.transform.localScale.y / 2));

        float XDistance = rightTop.x - leftBottom.x;
        float YDistance = rightTop.y - leftBottom.y;

        float XDistanceAsPercentage = (mousePos.x - leftBottom.x) / XDistance;
        float YDistanceAsPercentage = (mousePos.y - leftBottom.y) / YDistance;

        return new Vector3(XDistanceAsPercentage, YDistanceAsPercentage, -3);
    }

    Vector3 SpawnPosition(Vector2 Percentages)
    {
        Vector2 leftBottom = new Vector2(SimulationWindow.transform.position.x - (SimulationWindow.transform.localScale.x / 2), SimulationWindow.transform.position.y - (SimulationWindow.transform.localScale.y / 2));
        Vector2 rightTop = new Vector2(SimulationWindow.transform.position.x + (SimulationWindow.transform.localScale.x / 2), SimulationWindow.transform.position.y + (SimulationWindow.transform.localScale.y / 2));

        float xDistnace = rightTop.x - leftBottom.x;
        float yDistance = rightTop.y - leftBottom.y;

        float XPos = leftBottom.x + (xDistnace * Percentages.x);
        float YPos = leftBottom.y + (yDistance * Percentages.y);

        return new Vector3(XPos, YPos, -3);
    }

}
