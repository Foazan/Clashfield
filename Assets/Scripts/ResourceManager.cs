using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public static ResourceManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    [Header("Pengaturan Energi")]
    public float maxEnergy = 10f;
    private float energyPerSecond = 1f;
    public float energyStart = 4f;

    public float CurrentEnergy { get; private set; }

    void Start()
    {
        CurrentEnergy = energyStart;
    }

    void Update()
    {
        if (GameManager.Instance.isGamePaused) return;
        if (CurrentEnergy < maxEnergy)
        {
            CurrentEnergy += energyPerSecond * Time.deltaTime;

            if (CurrentEnergy > maxEnergy)
            {
                CurrentEnergy = maxEnergy;
            }
        }
    }

    public bool EnergyCheck(int cost)
    {
        if (CurrentEnergy >= cost)
        {
            CurrentEnergy -= cost;
            return true;
        }
        else
        {
            Debug.Log("Energi tidak cukup!");
            return false;
        }
    }

    public void SetEnergyRate(float newRate)
    {
        this.energyPerSecond = newRate;
    }

    public void StopEnergyGeneration()
    {
        this.enabled = false;
    }
}
