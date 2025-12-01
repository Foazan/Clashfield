using UnityEngine;
using UnityEngine.UI; 

public class HealthBar : MonoBehaviour
{
    public Image healthFillImage; 
    private Unit unit; 
    private Camera mainCamera;

    private void Awake()
    {
        unit = GetComponentInParent<Unit>();

        if (unit == null)
        {
            Debug.LogError("HealthBar di " + gameObject.name + " tidak bisa menemukan 'Unit.cs' di Induk!", this.gameObject);
            gameObject.SetActive(false);
        }

        mainCamera = Camera.main;
    }

    void Update()
    {
        if (unit == null) return;

        if (unit.unitData == null) return;

        float fillAmount = unit.currentHealth / unit.unitData.maxHealth;
        healthFillImage.fillAmount = fillAmount;
    }

    private void LateUpdate()
    {
        if (mainCamera != null)
        {
            transform.LookAt(transform.position + mainCamera.transform.rotation * Vector3.forward,
                mainCamera.transform.rotation * Vector3.up);
        }
    }
}