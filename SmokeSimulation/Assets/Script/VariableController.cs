using System.Collections;
using TMPro;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class VariableController : MonoBehaviour
{
    RectTransform rect;
    [SerializeField] private TextMeshProUGUI variableValue;
    [SerializeField] private GameObject selectedSmokeSource;
    [SerializeField] private GameObject scaler;
    [SerializeField] private string variableName;
    [SerializeField] private string variableDescription;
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
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D ray = Physics2D.Raycast(worldPos, Vector2.zero);

        if (Input.GetMouseButton(0) && !SystemManager.simulationRunning)
        {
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
        rect = scaler.gameObject.GetComponent<RectTransform>();
        var smokeClass = selectedSmokeSource.GetComponent<SmokeClassUser>();
        switch (variableName)
        {
            case ("Randomness of Spread"):
                smokeClass.randRange = GetScaleredValue(0.005f, 5, rect);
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

    float GetScaleredValue(float originalValue, float decimalPlaces, RectTransform rect)
    {
        //max and min values of each var will be 4 times greater and less than original value respectively
        float maxValue = originalValue * 4; float possiblePositiveChange = maxValue - originalValue;
        float minValue = originalValue / 4; float possibleNegativeChange = originalValue - minValue;
        float valuePerRotation = 0;
        float rawRotation = -rect.transform.localEulerAngles.z;
        float actualRotation = 0;

        if (rawRotation < -180)
            actualRotation = rawRotation + 360;
        else
            actualRotation = rawRotation;

        //if i want 0.005 to max at 0.02
        //0.015 changed per 120 degree rotation
        //therefore per 1 degree rotation value changed would be 0.015 / 120 == 0.000125

        //if i want 0.005 to min at 0.00125
        //possibleChange = 0.00375

        if(IsScalarPositive(actualRotation))
            valuePerRotation = possiblePositiveChange / 120;
        else
            valuePerRotation = possibleNegativeChange / 120;

        float value = originalValue + (valuePerRotation * actualRotation);

        float factor = Mathf.Pow(10f, decimalPlaces);
        return Mathf.Round(value * factor) / factor;
    }

    bool IsScalarPositive(float angle)
    {
        if (angle >= 0)
            return true;

        return false;
    }
}
