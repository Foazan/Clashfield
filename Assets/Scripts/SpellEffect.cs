using UnityEngine;

public class SpellEffect : MonoBehaviour
{
    private SpellData spellData;
    private UnitData.Team sourceTeam;
    private AudioSource audioSource;


    public void Initialize(SpellData data, UnitData.Team team)
    {
        this.spellData = data;
        this.sourceTeam = team;

        if (spellData == null)
        {
            Debug.LogError("SpellEffect di-spawn tanpa SpellData!");
            Destroy(gameObject);
            return;
        }

        ApplyEffect();

        float duration = spellData.spellDuration > 0 ? spellData.spellDuration : 1.5f;
        Destroy(gameObject, duration);

        if (audioSource != null && spellData.spellImpactSound != null)
        {
            audioSource.PlayOneShot(spellData.spellImpactSound);
        }
    }

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void ApplyEffect()
    {
        if (spellData == null) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, spellData.spellRadius);

        foreach (Collider2D hit in hits)
        {
            Unit hitUnit = hit.GetComponent<Unit>();

            if (hitUnit != null && hitUnit.unitData.team != sourceTeam)
            {
                hitUnit.TakeDamage(spellData.spellDamage);

                if (spellData.knockbackForce > 0)
                {
                    Vector3 knockbackDir = (hitUnit.transform.position - transform.position).normalized;
                    hitUnit.ApplyKnockback(knockbackDir, spellData.knockbackForce, spellData.knockbackDuration, true);
                }
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (spellData == null) return;
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, spellData.spellRadius);
    }
}