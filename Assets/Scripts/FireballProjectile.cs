using UnityEngine;

public class FireballProjectile : MonoBehaviour
{
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private SpellData spellData;
    private UnitData.Team sourceTeam;

    private float journeyDistance;
    private float startTime;
    private AudioSource audioSource;
    private Vector3 lastPosition;

    public void Initialize(Vector3 target, SpellData data, UnitData.Team team)
    {
        this.startPosition = transform.position;
        this.targetPosition = target;
        this.spellData = data;
        this.sourceTeam = team;

        this.journeyDistance = Vector3.Distance(startPosition, targetPosition);
        this.startTime = Time.time;
        this.lastPosition = this.startPosition;

        if (audioSource != null && spellData.spellTravelSound != null)
        {
            audioSource.clip = spellData.spellTravelSound;
            audioSource.Play();
        }
    }

    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (spellData == null) return;

        // 1. Hitung jarak perjalanan
        float distCovered = (Time.time - startTime) * spellData.projectileSpeed;
        float fractionOfJourney = distCovered / journeyDistance;

        // 2. Hitung posisi saat ini
        Vector3 currentPos = Vector3.Lerp(startPosition, targetPosition, fractionOfJourney);
        float arc = Mathf.Sin(fractionOfJourney * Mathf.PI) * spellData.projectileArcHeight;
        currentPos.y += arc;

        // 3. Terapkan posisi
        transform.position = currentPos;


        // Hitung arah gerakan
        Vector3 moveDirection = currentPos - lastPosition;

        // Cek 'if' untuk menghindari error jika 'moveDirection' adalah (0,0,0)
        if (moveDirection.sqrMagnitude > 0.001f)
        {
            float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;

            transform.rotation = Quaternion.Euler(0, 0, angle);
        }

        // 5. Simpan posisi ini untuk frame berikutnya
        lastPosition = currentPos;

        // 6. Cek jika sudah sampai
        if (fractionOfJourney >= 1.0f)
        {
            ArriveAtTarget();
        }
    }

    void ArriveAtTarget()
    {
        if (spellData.explosionEffectPrefab != null)
        {
            GameObject explosionObj = Instantiate(spellData.explosionEffectPrefab, targetPosition, Quaternion.identity);

            SpellEffect effectScript = explosionObj.GetComponent<SpellEffect>();
            if (effectScript != null)
            {
                effectScript.Initialize(this.spellData, this.sourceTeam);
            }
        }

        Destroy(gameObject);
    }
}