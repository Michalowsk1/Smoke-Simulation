using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIBehaviour : MonoBehaviour
{
    #region windControls
    [SerializeField] private GameObject windArrowParent;
    [SerializeField] private GameObject windArrow;
    [SerializeField] private GameObject windArrowDirection;
    [SerializeField] private TextMeshProUGUI windDirectionText;
    [SerializeField] private TextMeshProUGUI windIntensityText;
    [SerializeField] private Slider directionSlider;
    [SerializeField] private Slider IntensitySlider;
    public Vector2 windUIArrowDir;
    public float windIntensityScalar;

    public static Vector2 windInfluence;
    #endregion
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        windInfluence = CalculateWindInfluence(CalculateWindVariables().Item1, CalculateWindVariables().Item2, CalculateWindVariables().Item3);
    }

    (float, float, float) CalculateWindVariables()
    {
        windArrowParent.transform.localEulerAngles = new Vector3(0,0, -directionSlider.value);
        windUIArrowDir = (windArrowDirection.transform.position - windArrow.transform.position).normalized;

        windIntensityScalar = IntensitySlider.value;

        windDirectionText.text = "(" + RoundToXPlace(2, windUIArrowDir.x) + ", " + RoundToXPlace(2, windUIArrowDir.y) + ")";

        return (windUIArrowDir.x, windUIArrowDir.y, windIntensityScalar);
    }

    Vector2 CalculateWindInfluence(float xWind, float yWind, float IntensityValue)
    {
        return new Vector2(xWind * IntensityValue, yWind * IntensityValue);
    }



    string RoundToXPlace(int decimalPlaces, float text)
    {
        string result = (Mathf.Round(text * Mathf.Pow(10, decimalPlaces)) / Mathf.Pow(10, decimalPlaces)).ToString();
        return result;
    }
}
