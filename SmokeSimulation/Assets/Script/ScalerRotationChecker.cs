using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

public class ScalerRotationChecker : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    RectTransform rect;
    private bool isHolding = false;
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
        if (isHolding)
        {
            changeInXPos = (startingPos.x - eventData.position.x) / rotationSensitivity;

            currentRotation = Mathf.Clamp(initialZRotation + changeInXPos, minScalerRotation, maxScalerRotation);

            SystemManager.selectedSmoke.GetComponent<SmokeClass>().ammountRotated = currentRotation;

            transform.localEulerAngles = new Vector3(0, 0, currentRotation);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isHolding = false;
    }
}
