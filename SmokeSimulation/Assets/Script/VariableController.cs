using System.Collections;
using TMPro;
using UnityEngine;

public class VariableController : MonoBehaviour
{
    RectTransform rect;
    [SerializeField] private TextMeshProUGUI variableValue;
    [SerializeField] private GameObject scaler;
    [SerializeField] private ScalerRotationChecker scalerScript;
    [SerializeField] private string variableName;
    [SerializeField] private string variableDescription;
    void Start()
    {
        scalerScript = scaler.GetComponent<ScalerRotationChecker>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (SystemManager.selectedSmoke != null)
        {
            ChangeValues();
        }

        UpdateSystems();
    }

    void ChangeValues()
    {
        rect = scaler.gameObject.GetComponent<RectTransform>();
        var smokeClass = SystemManager.selectedSmoke.GetComponent<SmokeClassUser>();
        switch (variableName)
        {
            case ("Randomness of Spread"):
                smokeClass.randRange = GetScaleredValue(0.005f, 5, rect, smokeClass.randDirAmmountRotated);
                variableValue.text = smokeClass.randRange.ToString();
                break;

            case ("Velocity Adjuster"):
                smokeClass.velAdjuster = GetScaleredValue(0.05f, 4, rect, smokeClass.VelAdjusterAmmountRotated);
                variableValue.text = smokeClass.velAdjuster.ToString();
                break;

            case ("Alpha Decreaser Increment"):
                smokeClass.alphaDecreaserIncrement = GetScaleredValue(0.25f, 4, rect, smokeClass.alphaDecreaserIncrementAmmountRotated);
                variableValue.text = smokeClass.alphaDecreaserIncrement.ToString();
                break;

            case ("Alpha Decrease Per Spread"):
                smokeClass.spreadDecrease = GetScaleredValue(0.01f, 4, rect, smokeClass.spreadDecreaseAmmountRotated);
                variableValue.text = smokeClass.spreadDecrease.ToString();
                break;

            case ("Randomess of Spawn"):
                smokeClass.randSpawnRange = GetScaleredValue(0.0001f, 6, rect, smokeClass.randSpawnRangeAmmountRotated);
                variableValue.text = smokeClass.randSpawnRange.ToString();
                break;


        }
    }

    float GetScaleredValue(float originalValue, int decimalPlaces, RectTransform rect, float currRotation)
    {
        rect.localEulerAngles = new Vector3 (0, 0, currRotation);
        //max and min values of each var will be 4 times greater and less than original value respectively
        float possiblePositiveChange = originalValue * 3.0f; // can be up to 4 times as original therfore (original * 4) - original = original * 3
        float possibleNegativeChange = originalValue * 0.75f; // same logic
        float actualRotation = Mathf.DeltaAngle(0, -rect.localEulerAngles.z);

        //if i want 0.005 to max at 0.02
        //0.015 changed per 120 degree rotation
        //therefore per 1 degree rotation value changed would be 0.015 / 120 == 0.000125

        //if i want 0.005 to min at 0.00125
        //possibleChange = 0.00375

        float valuePerRotation = actualRotation >= 0 ? possiblePositiveChange / 120 : possibleNegativeChange / 120;

        currRotation = originalValue + (valuePerRotation * actualRotation);

        float factor = Mathf.Pow(10f, decimalPlaces);
        return Mathf.Round(currRotation * factor) / factor;
    }

    void UpdateSystems()
    {
        if (SystemManager.selectedSmoke == null)
            scalerScript.enabled = false;
        else
            scalerScript.enabled = true;
    }
}
