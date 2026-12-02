using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScalerRotationChecker : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    private bool isHolding = false;
    private Vector2 currentPos;
    private Vector2 startingPos;
    private float changeInXPos;
    private float rotationSensitivity;
    private float initialZRotation;
    private float currentRotation;

    float maxScalerRotation;
    float minScalerRotation;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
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

        initialZRotation = transform.localEulerAngles.z;

        isHolding = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (isHolding)
        {
            changeInXPos = (startingPos.x - eventData.position.x) / rotationSensitivity;

            currentRotation = Mathf.Clamp(initialZRotation + changeInXPos, minScalerRotation, maxScalerRotation);

            transform.localEulerAngles = new Vector3(0, 0, currentRotation);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
    }
}
