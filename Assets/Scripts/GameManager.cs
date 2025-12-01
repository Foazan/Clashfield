using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static bool skipMenuOnLoad = false;
    void Awake()
    {
        if (Instance != null && Instance != this)
            Destroy(gameObject);
        else
            Instance = this;
    }

    [Header("Game State")]
    public bool isGamePaused = true;

    [Header("Game Time Settings")]
    public float maxGameTimeInSecond = 180f;
    public float currentGameTime {  get; private set; }

    [Header("Energy Rates")]
    public float energyRate1x = 1f;
    public float energyRate2x = 2f;
    public float energyRate3x = 3f;

    [Header("AI Think Speeds (Per Phase)")]
    [Tooltip("Waktu (detik) antar AI 'berpikir'. Lebih kecil = lebih cepat/agresif.")]
    public float thinkSpeed1x = 1.5f; 
    public float thinkSpeed2x = 0.8f;
    public float thinkSpeed3x = 0.4f; 

    private int currentPhase = 0;
    public bool gameHasEnded { get; private set; } = false;
    void Start()
    {
        currentGameTime = maxGameTimeInSecond;

        if (skipMenuOnLoad)
        {
            skipMenuOnLoad = false; 
            StartGame(); 
        }
        else
        {
            isGamePaused = true;
        }
    }

    void Update()
    {
        if (isGamePaused) return;
        if (gameHasEnded) return;

        currentGameTime -= Time.deltaTime;

        if (currentPhase == 1 && currentGameTime <= 120f)
        {
            SetPhase(2);
        }
        else if (currentPhase == 2 && currentGameTime <= 60f)
        {
            SetPhase(3);
        }

        if (currentGameTime <= 0f)
        {
            currentGameTime = 0f;
            EndGameByTime();
        }
    }

    public void StartGame()
    {
        isGamePaused = false;

        if (UIManager.Instance != null)
        {
            UIManager.Instance.ShowInGameUI(true);
        }

        SetPhase(1);
        Debug.Log("GAME START - Fase 1: Energi 1x");
    }

    void SetPhase(int phase)
    {
        currentPhase = phase;

        float newEnergyRate = energyRate1x;
        float newThinkSpeed = thinkSpeed1x;

        if (phase == 2)
        {
            newEnergyRate = energyRate2x;
            newThinkSpeed = thinkSpeed2x;
            Debug.LogWarning("FASE 2 - Energi 2x, AI Think Speed 2x!");
        }
        else if (phase == 3)
        {
            newEnergyRate = energyRate3x;
            newThinkSpeed = thinkSpeed3x;
            Debug.LogWarning("FASE 3 - Energi 3x, AI Think Speed 3x!");
        }
        else
        {
            Debug.Log("GAME START - Fase 1: Energi 1x, AI Think Speed 1x");
        }


        if (ResourceManager.Instance != null)
        {
            ResourceManager.Instance.SetEnergyRate(newEnergyRate);
        }

        if (TargetManager.EnemyResourceBank != null)
        {
            TargetManager.EnemyResourceBank.SetEnergyRate(newEnergyRate);
        }

        if (TargetManager.EnemySpawner != null)
        {
            TargetManager.EnemySpawner.SetThinkSpeed(newThinkSpeed);
        }
    }

    void EndGameByTime()
    {
        gameHasEnded = true;
        Debug.LogError("GAME OVER - WAKTU HABIS! Menentukan pemenang...");

        // Logic Tie Breaker
        Unit playerCastle = (TargetManager.PlayerCastleTarget != null ? TargetManager.PlayerCastleTarget.GetComponent<Unit>() : null);
        Unit enemyCastle = (TargetManager.EnemyCastleTarget != null) ? TargetManager.EnemyCastleTarget.GetComponent<Unit>() : null;


        // Bandingkan HP
        if (playerCastle.currentHealth < enemyCastle.currentHealth)
        {
            UIManager.Instance.ShowGameOverScreen("YOU LOSE");
            playerCastle.TakeDamage(99999);
        }
        else if (enemyCastle.currentHealth < playerCastle.currentHealth)
        {
            UIManager.Instance.ShowGameOverScreen("YOU WIN");
            enemyCastle.TakeDamage(99999);
        }
        else
        {
            UIManager.Instance.ShowGameOverScreen("DRAW");
            playerCastle.TakeDamage(99999);
            enemyCastle.TakeDamage(99999);
        }
    }

    public void TriggerGameOver(UnitData.Team losingTeam)
    {
        gameHasEnded = true;

        if (UIManager.Instance != null)
        {
            if (losingTeam == UnitData.Team.Player)
            {
                UIManager.Instance.ShowGameOverScreen("YOU LOSE!");
            }
            else
            {
                UIManager.Instance.ShowGameOverScreen("YOU WIN!");
            }
        }
    }
}
