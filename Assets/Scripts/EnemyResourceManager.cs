using UnityEngine;

public class EnemyResourceManager : MonoBehaviour
{
    [Header("Pengaturan Energi Enemy")]
    public float maxEnergy = 10f;
    private float energyPerSecond = 1f;
    public float energyStart = 3f;
    public float CurrentEnergy { get; private set; }
    private bool isEnabled = true;
    void Start()
    {
        TargetManager.EnemyResourceBank = this;
        CurrentEnergy = energyStart;
    }

    void Update()
    {
        if (GameManager.Instance.isGamePaused) return;
        if (!isEnabled) return;

        if (CurrentEnergy < maxEnergy)
        {
            CurrentEnergy += energyPerSecond * Time.deltaTime;
            if(CurrentEnergy > maxEnergy)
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
        return false;
    }

    public void SetEnergyRate(float newRate)
    {
        this.energyPerSecond = newRate;
    }

    public void StopEnergyGeneration()
    {
        isEnabled = false;
    }
}
