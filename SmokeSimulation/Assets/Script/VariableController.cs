using System.Collections;
using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class VariableController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI variableValue;
    [SerializeField] private GameObject selectedSmokeSource;
    [SerializeField] private GameObject scaler;
    [SerializeField] private string variableName;
    [SerializeField] private string variableDescription;

    Vector3 worldPos;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        ManageSelection();

        if (selectedSmokeSource != null)
        {
            ChangeValues();
            UpdateValues();
        }
    }

    void ManageSelection()
    {
        worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D ray = Physics2D.Raycast(worldPos, Vector2.zero);

        if (Input.GetMouseButton(0) && !SystemManager.simulationRunning)
        {
            Debug.Log("YEAH");
            if (ray.collider != null && ray.collider.tag == "Smoke")
            {
                selectedSmokeSource = ray.collider.gameObject;
            }

        }
    }

    void UpdateValues()
    {
        var smokeClass = selectedSmokeSource.GetComponent<SmokeClassUser>();
        switch (variableName)
        {
            case ("Randomness of Spread"):
                variableValue.text = smokeClass.randRange.ToString();
                break;

            case ("Velocity Adjuster"):
                variableValue.text = smokeClass.randRange.ToString();
                break;

            case ("Alpha Decreaser Increment"):
                variableValue.text = smokeClass.randRange.ToString();
                break;

            case ("Alpha Decrease Per Spread"):
                variableValue.text = smokeClass.randRange.ToString();
                break;

            case ("Randomess of Spawn"):
                variableValue.text = smokeClass.randRange.ToString();
                break;


        }

    }

    void ChangeValues()
    {
        var smokeClass = selectedSmokeSource.GetComponent<SmokeClassUser>();
        switch (variableName)
        {
            case ("Randomness of Spread"):
                smokeClass.randRange = 0.005f + Mathf.Abs(scaler.transform.localEulerAngles.z) / 40;
                break;

            case ("Velocity Adjuster"):
                variableValue.text = smokeClass.randRange.ToString();
                break;

            case ("Alpha Decreaser Increment"):
                variableValue.text = smokeClass.randRange.ToString();
                break;

            case ("Alpha Decrease Per Spread"):
                variableValue.text = smokeClass.randRange.ToString();
                break;

            case ("Randomess of Spawn"):
                variableValue.text = smokeClass.randRange.ToString();
                break;


        }
    }

    float GetScaleredValue(float originalValue, float decimalPlaces)
    {
        //total rotation in each direction == 120
        //therefore if 120 / 40 == 3 and originalValue * by that 3
        float Multiplier = scaler.transform.localEulerAngles.z / 40;

        float value = originalValue + Multiplier;

        float factor = Mathf.Pow(10f, decimalPlaces);
        return Mathf.Round(value * factor) / factor;

    }
}
