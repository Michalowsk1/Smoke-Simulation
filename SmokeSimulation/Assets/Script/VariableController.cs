using UnityEngine;

public class VariableController : MonoBehaviour
{
    [SerializeField] private GameObject scaler;
    [SerializeField] private string VariableName;
    [SerializeField] private string VariableDescription;
    [SerializeField] private string VariableValue;

    Vector3 worldPos;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        RotateScaler();
    }

    void RotateScaler()
    {
        worldPos = Camera.main.WorldToScreenPoint(Input.mousePosition);
        RaycastHit2D ray = Physics2D.Raycast(worldPos, Vector2.zero);

        if (Input.GetMouseButton(0))
        {
            
                Debug.Log("hit");
        }
    }
}
