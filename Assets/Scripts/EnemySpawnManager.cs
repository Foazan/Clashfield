using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnManager : MonoBehaviour
{
    [Header("Prefab Universal")]
    [SerializeField] private GameObject unitPrefabBase;

    [Header("Daftar Musuh (Otak)")]
    [SerializeField] private UnitData[] enemyTypesToSpawn;

    [Header("Pengaturan Spawner")]
    [SerializeField] private float spawnInterval = 5f;

    [Header("Daftar Posisi Spawn")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("AI Logic")]
    public EnemyResourceManager aiBank;
    public float aiThinkSpeed = 1.0f;
    private float nextSpawnCheckTime;

    private void Awake()
    {
        TargetManager.EnemySpawner = this;
    }
    void Start()
    {
        if (unitPrefabBase == null || enemyTypesToSpawn.Length == 0)
        {
            Debug.LogError("Setup EnemySpawnManager (Unit/Data) belum lengkap!", this);
            return;
        }
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogError("Belum ada 'Spawn Points' yang dimasukkan ke EnemySpawnManager!", this);
            return;
        }

        nextSpawnCheckTime = Time.time + aiThinkSpeed;
    }

    void Update()
    {
        if (GameManager.Instance.isGamePaused) return;
        if (Time.time < nextSpawnCheckTime)
        {
            return;
        }

        TryToSpawnUnit();

        nextSpawnCheckTime = Time.time + aiThinkSpeed;
    }

    void SpawnMusuh(UnitData dataToSpawn)
    {
        int pointIndex = Random.Range(0, spawnPoints.Length);
        Vector3 spawnPosition = spawnPoints[pointIndex].position;
        spawnPosition.z = 0;

        GameObject newEnemyObj = Instantiate(unitPrefabBase, spawnPosition, Quaternion.identity);

        Unit unitScript = newEnemyObj.GetComponent<Unit>();
        if (unitScript != null)
        {
            unitScript.Initialize(dataToSpawn);
        }
        else
        {
            Destroy(newEnemyObj);
        }
    }

    void TryToSpawnUnit()
    {
        // 1. Cek apakah bank-nya ada
        if (aiBank == null)
        {
            Debug.LogError("AI Bank belum di-assign di EnemySpawnManager!");
            return;
        }

        // 2. Buat daftar kartu yang "terjangkau"
        List<UnitData> affordableCards = new List<UnitData>();
        foreach (UnitData card in enemyTypesToSpawn)
        {
            if (card.energyCost <= aiBank.CurrentEnergy)
            {
                affordableCards.Add(card);
            }
        }

        // 3. Jika ada kartu yang terjangkau, pilih satu
        if (affordableCards.Count > 0)
        {
            // STRATEGI AI: Pilih satu secara acak dari yang terjangkau
            UnitData cardToPlay = affordableCards[Random.Range(0, affordableCards.Count)];

            // 4. "Beli" dan "Mainkan" kartu itu
            if (aiBank.EnergyCheck(cardToPlay.energyCost))
            {
                Debug.Log("AI Spawner memainkan: " + cardToPlay.name);
                SpawnMusuh(cardToPlay);
            }
        }
    }

    public void StopAllSpawning()
    {
        CancelInvoke("EnemySpawn");
        Debug.Log("Enemy Spawner Berhenti");
    }

    public void SetThinkSpeed(float newThinkInterval)
    {
        this.aiThinkSpeed = newThinkInterval;

        Debug.Log("AI Think Speed diubah menjadi: " + newThinkInterval);
    }
}