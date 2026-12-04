using System.Runtime.InteropServices.WindowsRuntime;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScalerRotationChecker : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    [SerializeField] private string varName;

    RectTransform rect;
    private bool isHolding = false;
    private Vector2 startingPos;
    private float changeInXPos;
    private float rotationSensitivity;
    private float initialZRotation;
    private float currentRotation;

    float maxScalerRotation;
    float minScalerRotation;

    public enum SmokeVariables
    {
        randRange,
        velAdjuster,
        alphaDecreaseIncrement,
        alphaSpreadDecrease,
        randSpawnRange
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rect = GetComponent<RectTransform>();
        minScalerRotation = -120;
        maxScalerRotation = 120;
        rotationSensitivity = 2;
    }

    // Update is called once per frame
    void FixedUpdate()
    {

    }



    public void OnPointerDown(PointerEventData eventData)
    {
        startingPos = eventData.position;

        initialZRotation = Mathf.DeltaAngle(0, rect.eulerAngles.z);

        isHolding = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        SmokeClass smoke = SystemManager.selectedSmoke.GetComponent<SmokeClass>();
        switch(varName)
        {
            case ("Randomness of Spread"):
                CalculateNewAngle(eventData, smoke, SmokeVariables.randRange);
                break;

            case ("Velocity Adjuster"):
                CalculateNewAngle(eventData, smoke, SmokeVariables.velAdjuster);
                break;

            case ("Alpha Decreaser Increment"):
                CalculateNewAngle(eventData, smoke, SmokeVariables.alphaDecreaseIncrement);
                break;

            case ("Alpha Decrease Per Spread"):
                CalculateNewAngle(eventData, smoke, SmokeVariables.alphaSpreadDecrease);
                break;

            case ("Randomess of Spawn"):
                CalculateNewAngle(eventData, smoke, SmokeVariables.randSpawnRange);
                break;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
    }

    public void CalculateNewAngle(PointerEventData eventData, SmokeClass smokeClass, SmokeVariables smokeVar)
    {
        if (isHolding)
        {
            changeInXPos = (startingPos.x - eventData.position.x) / rotationSensitivity;

            currentRotation = Mathf.Clamp(initialZRotation + changeInXPos, minScalerRotation, maxScalerRotation);

            TrackRotatedValues(smokeClass, smokeVar, currentRotation);

            transform.localEulerAngles = new Vector3(0, 0, currentRotation);
        }
    }

    public void TrackRotatedValues(SmokeClass smokeClass, SmokeVariables smokeVar, float currentRotation)
    {
        switch (smokeVar)
        {
            case(SmokeVariables.randRange):
                smokeClass.randDirAmmountRotated = currentRotation;
                break;

            case (SmokeVariables.velAdjuster):
                smokeClass.VelAdjusterAmmountRotated = currentRotation;
                break;

            case (SmokeVariables.alphaDecreaseIncrement):
                smokeClass.alphaDecreaserIncrementAmmountRotated = currentRotation;
                break;

            case (SmokeVariables.alphaSpreadDecrease):
                smokeClass.spreadDecreaseAmmountRotated = currentRotation;
                break;

            case (SmokeVariables.randSpawnRange):
                smokeClass.randSpawnRangeAmmountRotated = currentRotation;
                break;
        }
    }

}
