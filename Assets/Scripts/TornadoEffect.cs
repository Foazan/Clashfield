using UnityEngine;
using System.Collections;

public class TornadoEffect : MonoBehaviour
{
    private SpellData spellData;
    private UnitData.Team sourceTeam;

    private float nextPullTime;
    private AudioSource audioSource;


    public void Initialize(SpellData data, UnitData.Team team)
    {
        this.spellData = data;
        this.sourceTeam = team;

        if (spellData == null)
        {
            Debug.LogError("TornadoEffect di-spawn tanpa SpellData!");
            Destroy(gameObject);
            return;
        }

        if (audioSource != null && spellData.spellLoopingSound != null)
        {
            audioSource.clip = spellData.spellLoopingSound;

            audioSource.Play();
        }

        nextPullTime = Time.time + spellData.pullTickRate;

        Destroy(gameObject, spellData.spellDuration);
    }

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (spellData == null) return;

        if (Time.time >= nextPullTime)
        {
            ApplyPullEffect();
            nextPullTime = Time.time + spellData.pullTickRate;
        }
    }

    void ApplyPullEffect()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, spellData.spellRadius);

        foreach (Collider2D hit in hits)
        {
            Unit hitUnit = hit.GetComponent<Unit>();

            if (hitUnit != null && hitUnit.unitData.team != sourceTeam)
            {
                Vector3 directionToCenter = (transform.position - hitUnit.transform.position).normalized;

                float distanceToPull = spellData.pullSpeed * spellData.pullTickRate;

                hitUnit.ApplyKnockback(directionToCenter, distanceToPull, spellData.pullTickRate, true);
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        if (spellData != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, spellData.spellRadius);
        }
    }
}