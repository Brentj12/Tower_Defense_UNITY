using UnityEngine;
using UnityEngine.UI;

public class TowerButtonHighlight : MonoBehaviour
{
    public static TowerButtonHighlight currentSelected;
    private Image img;
    private bool isSelected = false;
    [Header("Pulse Settings")]
    public float pulseSpeed = 1.5f;
    public float pulseStrength = 0.005f;
    private float baseScale = 1f;

    void Awake()
    {
        img = GetComponent<Image>();
        // Store the actual current scale
        baseScale = transform.localScale.x;
    }

    void Update()
    {
        if (isSelected)
        {
            float pulseMultiplier = 1f + (Mathf.Sin(Time.time * pulseSpeed) * pulseStrength);
            float scale = baseScale * pulseMultiplier;
            transform.localScale = new Vector3(scale, scale, 1f);
        }
    }

    public void SelectExternally()
    {
        isSelected = true;
    }

    public void DeselectExternally()
    {
        isSelected = false;
        transform.localScale = Vector3.one * baseScale;
    }

    public void Deselect()
    {
        DeselectExternally();
    }
    public static void SetSelectedButton(TowerButtonHighlight newSelected)
    {
        if (currentSelected != null)
            currentSelected.DeselectExternally();
        currentSelected = newSelected;
        if (currentSelected != null)
            currentSelected.SelectExternally();
    }

    public static void ClearSelectedButton()
    {
        SetSelectedButton(null);
    }
}