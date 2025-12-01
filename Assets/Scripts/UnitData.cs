using UnityEngine;

// Ini adalah "kartu data" kita.
[CreateAssetMenu(fileName = "NewUnitData", menuName = "GameData/Unit Data")]
public class UnitData : ScriptableObject
{
    // --- TENTUKAN ROLE ---
    public enum UnitRole { Attacker, Healer, Spawner }
    [Header("Peran Unit")]
    public UnitRole role = UnitRole.Attacker;

    public string unitName;
    public Sprite unitSprite;
    public GameObject unitPrefab;
    public RuntimeAnimatorController animatorController;

    [Header("Stats")]
    public float maxHealth = 100f;
    public float healthDecayPerSecond = 0f;
    public float attackDamage = 10f;
    public float attackRate = 1f;  
    public float attackRange = 1.5f;
    public AudioClip attackSound;
    public float agroRange = 5f;
    public float speed = 2f;
    public int energyCost = 3;

    [Header("Knockback")]
    public float knockbackForce = 1f;
    public float knockbackDuration = 0.2f;

    [Header("Stats Ranged")]
    public GameObject projectilePrefab; 
    public float projectileSpeed = 10f; 

    [Header("Stats Healer")]
    public float healAmount = 15f;
    public float healRate = 1f;
    public float healRange = 4f;
    public AudioClip healSound;

    [Header("Stats Spawner")]
    public UnitData unitToSpawn;
    public float spawnInterval = 3f;

    public enum Team { Player, Enemy }
    [Header("Team")]
    public Team team;

}