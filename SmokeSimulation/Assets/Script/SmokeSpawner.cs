using Unity.Mathematics;
using UnityEngine;
using UnityEngine.EventSystems;

public class SmokeSpawner : MonoBehaviour
{
    [SerializeField] private GameObject SpawnGraph;
    [SerializeField] private GameObject SimulationWindow;
    [SerializeField] private GameObject Smoke;
    [SerializeField] private GameObject SmokeDud;
    private Vector3 mousePos;
    void Start()
    {
        
    }

    void Update()
    {
        if(Input.GetMouseButton(0))
        {
            mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePos.z = 0;
            SpawnInSimWindow();
        }

    }

    void SpawnInSimWindow()
    {
        RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);

        if (hit.collider != null && hit.collider.name == "SpawnBorder")
        {
            Instantiate(SmokeDud, (SpawnPosition(mousePos, GetPercentageOnSpawnGrapth(mousePos))), quaternion.identity);
            //Instantiate(Smoke, mousePos, Quaternion.identity);
        }

    }

    Vector2 GetPercentageOnSpawnGrapth(Vector3 mousePos)
    {
        Vector2 leftBottom = new Vector2(SpawnGraph.transform.position.x - (SpawnGraph.transform.localScale.x / 2), SpawnGraph.transform.position.y - (SpawnGraph.transform.localScale.y / 2));
        Vector2 rightTop = new Vector2(SpawnGraph.transform.position.x + (SpawnGraph.transform.localScale.x / 2), SpawnGraph.transform.position.y + (SpawnGraph.transform.localScale.y / 2));

        float XDistance = rightTop.x - leftBottom.x;
        float YDistance = rightTop.y - leftBottom.y;

        float XDistanceAsPercentage = (mousePos.x - leftBottom.x) / XDistance;
        float YDistanceAsPercentage = (mousePos.y - leftBottom.y) / YDistance;

        return new Vector2(XDistanceAsPercentage, YDistanceAsPercentage);
    }

    Vector3 SpawnPosition(Vector3 mousePos, Vector2 Percentages)
    {
        Vector2 leftBottom = new Vector2(SimulationWindow.transform.position.x - (SimulationWindow.transform.localScale.x / 2), SimulationWindow.transform.position.y - (SimulationWindow.transform.localScale.y / 2));
        Vector2 rightTop = new Vector2(SimulationWindow.transform.position.x + (SimulationWindow.transform.localScale.x / 2), SimulationWindow.transform.position.y + (SimulationWindow.transform.localScale.y / 2));

        float xDistnace = rightTop.x - leftBottom.x;
        float yDistance = rightTop.y - leftBottom.y;
        Debug.Log("Distance: " + new Vector2 (xDistnace, yDistance));

        float XPos = leftBottom.x + (xDistnace * Percentages.x);
        float YPos = leftBottom.y + (yDistance * Percentages.y);

        Debug.Log("POS: " + new Vector2 (XPos, YPos));
        return new Vector3(XPos, YPos, -3);
    }

}
