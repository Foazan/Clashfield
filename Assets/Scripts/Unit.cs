using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Unit : MonoBehaviour
{
    public UnitData unitData { get; private set; }

    public float currentHealth { get; private set; }
    private float nextActionTime; 

    private Unit currentTarget;     
    private Collider2D myCollider;
    private Collider2D targetCollider;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private bool isStunned;
    private Coroutine currentKnockback;
    private AudioSource audioSource;
    private Rigidbody2D rb;

    [Header("Efek Visual")]
    public GameObject healEffectPrefab;

    void Awake()
    {
        myCollider = GetComponent<Collider2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        rb = GetComponent<Rigidbody2D>();
    }

    public void Initialize(UnitData data)
    {
        unitData = data;
        currentHealth = unitData.maxHealth;

        // Pasang Sprite
        if (unitData.unitSprite != null && spriteRenderer != null) 
        {
            spriteRenderer.sprite = unitData.unitSprite;
        }

        if (animator != null && unitData.animatorController != null)
        {
            animator.runtimeAnimatorController = unitData.animatorController;
        }
    }

    void Update()
    {
        if (unitData == null) return;
        if (isStunned) return;

        if (unitData.healthDecayPerSecond > 0)
        {
            TakeDamage(unitData.healthDecayPerSecond * Time.deltaTime);
        }

        // Cek apakah target kita masih hidup
        if (currentTarget != null && !currentTarget.gameObject.activeInHierarchy)
        {
            currentTarget = null;
            targetCollider = null;
        }

        // Jalankan logika AI berdasarkan Peran
        switch (unitData.role)
        {
            case UnitData.UnitRole.Attacker:
                RunAttackerLogic();
                break;

            case UnitData.UnitRole.Healer:
                RunHealerLogic();
                break;

            case UnitData.UnitRole.Spawner:
                RunSpawnerLogic();
                break;
        }
    }

    //LOGIKA UNTUK ATTACKER (Warrior, Archer, Lancer)
    void RunAttackerLogic()
    {
        // 1. Cari target jika tidak punya
        if (currentTarget == null)
        {
            FindClosestEnemy();
        }

        // 2. Jika punya target, putuskan (Kejar atau Serang)
        if (currentTarget != null)
        {
            float myRadius = myCollider.bounds.extents.x;
            float targetRadius = targetCollider.bounds.extents.x;
            float weaponRange = unitData.attackRange;

            float stoppingDistance = myRadius + targetRadius + weaponRange;
            float distanceToPivot = Vector3.Distance(transform.position, currentTarget.transform.position);

            if (distanceToPivot <= stoppingDistance)
            {
                // Jarak pas: BERHENTI dan SERANG
                if (animator != null) animator.SetBool("isRunning", false);

                // Pastikan kita menghadap target saat menyerang
                Vector3 directionToTarget = (currentTarget.transform.position - transform.position);
                UpdateFacingDirection(directionToTarget);

                if (animator != null)
                {
                    animator.SetFloat("attackX", Mathf.Abs(directionToTarget.x));

                    animator.SetFloat("attackY", directionToTarget.y);
                }

                HandleAttack();
            }
            else
            {
                // Masih jauh: KEJAR
                HandleMovement(currentTarget.transform.position);
            }
        }
        else
        {
            // 3. Tidak ada target: BERGERAK KE KASTIL
            HandleMovement(null);
        }
    }

    void FindClosestEnemy()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, unitData.agroRange);
        Unit closestTarget = null;
        Collider2D closestCollider = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider2D col in colliders)
        {
            Unit potentialTarget = col.GetComponent<Unit>();

            // Cari unit dengan TIM BERBEDA
            if (potentialTarget != null && potentialTarget.unitData.team != this.unitData.team)
            {
                float distance = Vector3.Distance(transform.position, potentialTarget.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestTarget = potentialTarget;
                    closestCollider = col;
                }
            }
        }
        currentTarget = closestTarget;
        targetCollider = closestCollider;
    }

    void HandleAttack()
    {
        if (currentTarget == null) return;

        if (Time.time >= nextActionTime)
        {
            if (animator != null)
            {
                // 1. Pilih serangan acak (angka 0 atau 1)
                animator.SetFloat("attackVariant", Random.Range(0, 2));

                // 2. Baru picu animasinya
                animator.SetTrigger("Attack");
            }
            nextActionTime = Time.time + 1f / unitData.attackRate;
        }
    }

    // Fungsi ini akan dipanggil oleh Animation Event
    public void HitFrame()
    {
        // Cek target dulu
        if (currentTarget == null || !currentTarget.gameObject.activeInHierarchy)
            return;

        if (unitData.attackSound != null && audioSource != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);

            audioSource.volume = Random.Range(0.8f, 1.0f);

            audioSource.PlayOneShot(unitData.attackSound);
        }

        // CEK APAKAH KITA RANGED ATAU MELEE?
        if (unitData.projectilePrefab != null)
        {
            // KITA ADALAH RANGED
            // Ciptakan proyektil
            Vector3 spawnPos = transform.position;
            spawnPos.y += 0.2f;

            GameObject projObject = Instantiate(unitData.projectilePrefab, spawnPos, Quaternion.identity);

            // "Beri tahu" panah itu siapa targetnya
            Projectile projectileScript = projObject.GetComponent<Projectile>();
            if (projectileScript != null)
            {
                // Kirim target, diri kita (source), damage, dan speed
                projectileScript.Initialize(currentTarget, this, unitData.attackDamage, unitData.projectileSpeed);
            }
        }
        else
        {
            // KITA ADALAH MELEE
            currentTarget.TakeDamage(unitData.attackDamage);

            // Terapkan Knockback ke target
            if (currentTarget != null)
            {
                // 1. Hitung arah dorongan
                Vector3 knockbackDir = (currentTarget.transform.position - transform.position).normalized;

                // 2. Panggil fungsi di target
                currentTarget.ApplyKnockback(knockbackDir, unitData.knockbackForce, unitData.knockbackDuration);
            }
        }
    }

    // LOGIKA UNTUK HEALER
    void RunHealerLogic()
    {
        // 1. Cari target jika tidak punya
        if (currentTarget == null)
        {
            FindClosestWoundedAlly();
        }

        // 2. Jika punya target (Kejar atau Heal)
        if (currentTarget != null)
        {
            float distanceToAlly = Vector3.Distance(transform.position, currentTarget.transform.position);

            if (distanceToAlly <= unitData.healRange)
            {
                if (currentTarget.IsWounded())
                {
                    if (animator != null) animator.SetBool("isRunning", false);
                    HandleHeal();
                }
                else
                {
                    currentTarget = null;
                }
            }
            else
            {
                HandleMovement(currentTarget.transform.position);
            }
        }
        else
        {
            if (animator != null)
            {
                animator.SetBool("isRunning", false);
            }
        }
    }

    void FindClosestWoundedAlly()
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, unitData.agroRange);
        Unit closestAlly = null;
        Collider2D closestCollider = null;
        float minDistance = Mathf.Infinity;

        foreach (Collider2D col in colliders)
        {
            Unit potentialAlly = col.GetComponent<Unit>();

            // Cari unit dengan TIM SAMA dan TERLUKA
            if (potentialAlly != null &&
                potentialAlly.unitData.team == this.unitData.team &&
                potentialAlly.IsWounded() && potentialAlly.unitData.speed > 0) 
            {
                float distance = Vector3.Distance(transform.position, potentialAlly.transform.position);
                if (distance < minDistance)
                {
                    minDistance = distance;
                    closestAlly = potentialAlly;
                    closestCollider = col;
                }
            }
        }
        currentTarget = closestAlly;
        targetCollider = closestCollider;
    }

    void HandleHeal()
    {
        if (currentTarget == null) return;

        if (Time.time >= nextActionTime)
        {
            if (animator != null) 
            {
                animator.SetTrigger("Heal");
            }
            nextActionTime = Time.time + 1f / unitData.healRate;
        }
    }

    public void HealFrame()
    {
        if (audioSource != null && unitData.healSound != null)
        {
            audioSource.pitch = Random.Range(0.9f, 1.1f);
            audioSource.volume = Random.Range(0.8f, 1.0f);

            audioSource.PlayOneShot(unitData.healSound);
        }

        if (currentTarget != null && currentTarget.gameObject.activeInHierarchy)
        {
            currentTarget.ReceiveHeal(unitData.healAmount);
            if (healEffectPrefab != null)
            {
                // Instansiasi efek di posisi target yang di-heal
                Vector3 effectPos = currentTarget.transform.position;
                effectPos.y -= 0.5f;
                Instantiate(healEffectPrefab, effectPos, Quaternion.identity);
            }
        }
    }

    // FUNGSI BERSAMA (Movement, Damage, Heal)
    void HandleMovement(Vector3? targetPosition)
    {
        if (unitData.speed == 0)
        {
            if (animator != null) animator.SetBool("isRunning", false);
            return;
        }

        if (animator != null)
        {
            animator.SetBool("isRunning", true);
        }

        Vector3 direction;

        if (targetPosition.HasValue)
        {
            direction = (targetPosition.Value - transform.position).normalized;
        }
        else
        {
            Transform castleTarget = null;
            if (unitData.team == UnitData.Team.Player)
                castleTarget = TargetManager.EnemyCastleTarget;
            else if (unitData.team == UnitData.Team.Enemy)
                castleTarget = TargetManager.PlayerCastleTarget;

            if (castleTarget != null)
            {
                direction = (castleTarget.position - transform.position).normalized;
            }
            else
            {
                direction = Vector3.zero;
            }
        }

        UpdateFacingDirection(direction);
        rb.MovePosition(transform.position + direction * unitData.speed * Time.deltaTime);
    }

    private void UpdateFacingDirection(Vector3 direction)
    {
        if (spriteRenderer != null)
        {
            if (direction.x > 0.01f)
            {
                spriteRenderer.flipX = false;
            }
            else if (direction.x < -0.01f)
            {
                spriteRenderer.flipX = true; 
            }
        }
    }

    public void ApplyKnockback(Vector3 knockbackDirection, float force, float duration, bool isExplosive = false)
    {
        if (unitData.speed == 0) return;

        // 1. HENTIKAN coroutine knockback lama
        if (currentKnockback != null)
        {
            StopCoroutine(currentKnockback);
            isStunned = false; 
        }

        // 2. Mulai coroutine baru dan SIMPAN referensinya
        currentKnockback = StartCoroutine(KnockbackCoroutine(knockbackDirection, force, duration, isExplosive));
    }

    private IEnumerator KnockbackCoroutine(Vector3 direction, float force, float duration, bool isExplosive)
    {
        // 1. Masuk ke mode Stun
        isStunned = true;
        if (animator != null) animator.SetBool("isRunning", false);

        // 2. Hitung posisi tujuan
        Vector3 targetPosition = transform.position + (direction * force);

        // 3. Cek validitas posisi
        bool canMove = true;

        // CEK 1: Arena 
        if (TargetManager.GroundTilemap != null)
        {
            Vector3Int cellPos = TargetManager.GroundTilemap.WorldToCell(targetPosition);
            if (!TargetManager.GroundTilemap.HasTile(cellPos))
            {
                canMove = false;
            }
        }

        // CEK 2: Tabrakan
        if (canMove && !isExplosive)
        {
            float myRadius = 0.5f;
            if (myCollider != null) myRadius = myCollider.bounds.extents.x;

            Collider2D[] hits = Physics2D.OverlapCircleAll(targetPosition, myRadius);
            foreach (Collider2D hit in hits)
            {
                if (hit.gameObject == this.gameObject) continue;
                canMove = false;
                break;
            }
        }

        // 4. Pindah JIKA bisa
        if (canMove)
        {
            transform.position = targetPosition;
        }

        // 5. Tunggu durasi
        yield return new WaitForSeconds(duration);

        // 6. Keluar dari mode Stun
        isStunned = false;
        currentKnockback = null;
    }

    void RunSpawnerLogic()
    {

        if (Time.time >= nextActionTime)
        {
            SpawnUnit();

            nextActionTime = Time.time + unitData.spawnInterval;
        }
    }

    void SpawnUnit()
    {
        // 1. Cek apakah kita punya data unit untuk di-spawn
        if (unitData.unitToSpawn == null)
        {
            Debug.LogError(unitData.name + " tidak punya 'Unit To Spawn'!");
            return;
        }

        // 2. Ambil prefab 'badan' dari 'otak' unit yang akan di-spawn
        GameObject prefabToSpawn = unitData.unitToSpawn.unitPrefab;
        if (prefabToSpawn == null)
        {
            Debug.LogError(unitData.unitToSpawn.name + " tidak punya 'Unit Prefab'!");
            return;
        }

        // 3. Tentukan di mana harus spawn
        Transform spawnPoint = transform.Find("SpawnPoint");
        Vector3 spawnPosition = transform.position;

        if (spawnPoint != null)
        {
            spawnPosition = spawnPoint.position;
        }

        // 4. spawn unit baru
        GameObject newUnitObj = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);

        // 5. Beri "otak" ke unit baru itu
        newUnitObj.GetComponent<Unit>().Initialize(unitData.unitToSpawn);
    }

    // Fungsi menerima damage
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    // Fungsi baru untuk menerima heal
    public void ReceiveHeal(float amount)
    {
        currentHealth += amount;
        if (currentHealth > unitData.maxHealth)
        {
            currentHealth = unitData.maxHealth;
        }
    }

    public bool IsWounded()
    {
        return currentHealth < unitData.maxHealth;
    }

    private void Die()
    {
        Debug.LogWarning("!!! SEBUAH UNIT MATI: " + this.gameObject.name + " !!!", this.gameObject);

        bool isCastle = (transform == TargetManager.PlayerCastleTarget ||
                         transform == TargetManager.EnemyCastleTarget);

        if (isCastle)
        {
            Debug.LogWarning("GAME OVER - Kastil telah hancur!");

            // 1. Tentukan tim mana yang kalah
            UnitData.Team losingTeam = this.unitData.team;

            // 2. Hapus kastil dari TargetManager
            if (losingTeam == UnitData.Team.Player)
                TargetManager.PlayerCastleTarget = null;
            else
                TargetManager.EnemyCastleTarget = null;

            // 3. Hancurkan semua unit dari tim yang kalah
            Unit[] allUnits = FindObjectsByType<Unit>(FindObjectsSortMode.None);
            foreach (Unit unit in allUnits)
            {
                if (unit == this) continue;
                if (unit.unitData != null && unit.unitData.team == losingTeam)
                {
                    unit.ForceDestroy();
                }
            }

            // 4. Hentikan spawner musuh
            if (TargetManager.EnemySpawner != null)
            {
                TargetManager.EnemySpawner.StopAllSpawning();
            }

            // 5. Hentikan bank energi Player
            if (ResourceManager.Instance != null)
            {
                ResourceManager.Instance.StopEnergyGeneration();
            }

            // 6. Hentikan bank energi AI
            if (TargetManager.EnemyResourceBank != null)
            {
                TargetManager.EnemyResourceBank.StopEnergyGeneration();
            }

            GameManager.Instance.TriggerGameOver(losingTeam);
        }

        Destroy(gameObject);
    }

    public void ForceDestroy()
    {
        Destroy(gameObject);
    }

    // Visualisasi
    void OnDrawGizmosSelected()
    {
        if (unitData == null) return;

        if (unitData.role == UnitData.UnitRole.Attacker)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, unitData.agroRange);
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, unitData.attackRange);
        }
        else if (unitData.role == UnitData.UnitRole.Healer)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, unitData.agroRange); // Jangkauan 'melihat'
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(transform.position, unitData.healRange); // Jangkauan 'heal'
        }
    }
}