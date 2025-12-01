using UnityEngine;

[CreateAssetMenu(fileName = "NewSpellData", menuName = "GameData/Spell Data")]
public class SpellData : ScriptableObject
{
    public string spellName;
    public Sprite spellIcon;
    public int energyCost = 1;

    [Header("Projectile")]
    public GameObject projectilePrefab;
    public float projectileSpeed = 15f;
    public float projectileArcHeight = 5f;
    public AudioClip spellTravelSound;

    [Header("Effect")]
    public GameObject explosionEffectPrefab;
    public float spellDamage = 50f;
    public float spellRadius = 2.5f;
    public float knockbackForce = 0f;
    public float knockbackDuration = 0f;
    public float spellDuration = 0f;
    public float pullSpeed = 5f;
    public float pullTickRate = 0f;
    public AudioClip spellImpactSound;
    public AudioClip spellLoopingSound;
}