using UnityEngine;
using System.Collections.Generic;

public class Tower : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] protected TowerData data;

    [Header("Body parts")]
    [SerializeField] protected Transform firePoint;

    [SerializeField] protected Transform partToRotate;

    [SerializeField] protected float turnSpeed = 10f;

    [Header("Range")]
    [SerializeField] protected TowerRange range;

    [Header("Projectile")]
    [SerializeField] protected Projectile projectilePrefab;

    [Header("Targeting")]
    [SerializeField] protected TargetPriority priority = TargetPriority.First;

    protected EnemyMovement currentTarget;

    private float cooldownTimer;

    private float retargetTimer;
    private const float RetargetInterval = 0.2f;

    public TowerData Data { get { return data; } }
    public TargetPriority Priority { get { return priority; } }

    public float Damage
    {
        get { return data.damage; }
    }

    protected virtual void Awake()
    {
        if (data == null)
        {
            Debug.LogError(name + " has no TowerData assigned, so it is switched off.", this);
            enabled = false;
            return;
        }

        if (range == null)
        {
            range = GetComponentInChildren<TowerRange>();
        }
        if (range == null)
        {
            Debug.LogError(name + " has no child with a TowerRange component, so it is switched off.", this);
            enabled = false;
            return;
        }

        if (firePoint == null)
        {
            firePoint = transform;
        }
    }

    protected virtual void Start()
    {
        ShowRange(false);
    }

    protected virtual void Update()
    {
        if (cooldownTimer > 0f)
        {
            cooldownTimer -= Time.deltaTime;
        }

        retargetTimer -= Time.deltaTime;
        if (retargetTimer <= 0f || !IsValidTarget(currentTarget))
        {
            retargetTimer = RetargetInterval;
            currentTarget = FindBestTarget();
        }

        if (currentTarget == null)
        {
            return;
        }

        RotateTowards(currentTarget);

        if (cooldownTimer <= 0f)
        {
            Attack(currentTarget);
            cooldownTimer = data.attackCooldown;
        }
    }

    public void ShowRange(bool visible)
    {
        if (range != null)
        {
            range.SetVisible(visible);
        }
    }

    public void CyclePriority()
    {
        if (priority == TargetPriority.First)
        {
            priority = TargetPriority.Last;
        }
        else if (priority == TargetPriority.Last)
        {
            priority = TargetPriority.Closest;
        }
        else
        {
            priority = TargetPriority.First;
        }

        retargetTimer = 0f;
    }

    protected bool IsValidTarget(EnemyMovement enemy)
    {
        return enemy != null && range.Contains(enemy.transform.position);
    }
    protected EnemyMovement FindBestTarget()
    {
        List<EnemyMovement> enemies = GetEnemiesInRange();
        if (enemies.Count == 0)
        {
            return null;
        }
        return enemies[0];
    }

    protected List<EnemyMovement> GetEnemiesInRange()
    {
        List<EnemyMovement> inRange = new List<EnemyMovement>();
        foreach (EnemyMovement enemy in EnemyMovement.ActiveEnemies)
        {
            if (enemy != null && range.Contains(enemy.transform.position))
            {
                inRange.Add(enemy);
            }
        }

        SortByPriority(inRange);
        return inRange;
    }

    private void SortByPriority(List<EnemyMovement> enemies)
    {
        if (priority == TargetPriority.First)
        {
            enemies.Sort((a, b) => a.DistanceToEnd.CompareTo(b.DistanceToEnd));
        }
        else if (priority == TargetPriority.Last)
        {
            nemies.Sort((a, b) => b.DistanceToEnd.CompareTo(a.DistanceToEnd));
        }
        else
        {
            enemies.Sort((a, b) => DistanceTo(a).CompareTo(DistanceTo(b)));
        }
    }

    private float DistanceTo(EnemyMovement enemy)
    {
        return Vector3.Distance(transform.position, enemy.transform.position);
    }

    protected void RotateTowards(EnemyMovement target)
    {
        if (partToRotate == null)
        {
            return;
        }

        Vector3 direction = target.transform.position - partToRotate.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        Quaternion lookRotation = Quaternion.LookRotation(direction);
        partToRotate.rotation = Quaternion.Slerp(partToRotate.rotation, lookRotation, turnSpeed * Time.deltaTime);
    }

    protected virtual void Attack(EnemyMovement target)
    {
        Projectile projectile = SpawnProjectile();
        if (projectile != null)
        {
            projectile.LaunchAt(target, Damage);
        }
    }

    protected Projectile SpawnProjectile()
    {
        if (projectilePrefab == null)
        {
            Debug.LogWarning(name + " has no projectile prefab assigned.", this);
            return null;
        }
        return Instantiate(projectilePrefab, firePoint.position, firePoint.rotation);
    }
}
