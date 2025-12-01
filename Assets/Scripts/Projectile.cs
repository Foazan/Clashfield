using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Unit target;
    private float damage;
    private float speed;
    private Unit sourceUnit;

    public void Initialize(Unit targetUnit, Unit source, float damageAmount, float projectileSpeed)
    {
        this.target = targetUnit;
        this.sourceUnit = source;
        this.damage = damageAmount;
        this.speed = projectileSpeed;
    }

    void Update()
    {
        if (target == null || !target.gameObject.activeInHierarchy)
        {
            Destroy(gameObject);
            return;
        }

        Vector3 direction = (target.transform.position - transform.position).normalized;
        transform.Translate(direction * speed * Time.deltaTime, Space.World);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (target == null) 
        {
            Destroy(gameObject);
            return;
        }

        if (other.transform == target.transform)
        {
            target.TakeDamage(damage);
            Destroy(gameObject);
        }
        else
        {
            Unit otherUnit = other.GetComponent<Unit>();
            if (otherUnit != null && otherUnit != target && otherUnit.unitData.team != sourceUnit.unitData.team)
            {
                otherUnit.TakeDamage(damage);
                Destroy(gameObject);
            }
        }
    }
}