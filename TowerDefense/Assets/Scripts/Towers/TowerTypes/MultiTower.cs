using UnityEngine;
using System.Collections.Generic;

public class MultiTower : Tower
{
    public enum ArcherMode { Spread }

    [Header("Archer")]
    [SerializeField] private ArcherMode mode = ArcherMode.Spread;

    [Tooltip("Arrows per attack in Spread mode (Level 1 = 3).")]
    [SerializeField] private int spreadArrowCount = 3;

    [Tooltip("Total width of the fan in degrees.")]
    [SerializeField] private float spreadAngle = 30f;

    protected override void Awake()
    {
        base.Awake();

        if (projectilePrefab != null && !(projectilePrefab is StraightProjectile))
        {
            Debug.LogError(name + ": the Archer needs a projectile prefab with the StraightProjectile component.", this);
        }
    }

    protected override void Attack(EnemyMovement target)
    {
        if (mode == ArcherMode.Spread)
        {
            FireSpread(target);
        }
    }

    private void FireSpread(EnemyMovement target)
    {
        Vector3 towardsTarget = FlatDirectionTo(target);

        for (int i = 0; i < spreadArrowCount; i++)
        {
            float t = spreadArrowCount == 1 ? 0.5f : i / (float)(spreadArrowCount - 1);
            float angle = Mathf.Lerp(-spreadAngle / 2f, spreadAngle / 2f, t);
            Vector3 arrowDirection = Quaternion.Euler(0f, angle, 0f) * towardsTarget;
            Projectile spawned = SpawnProjectile();
            StraightProjectile arrow = spawned as StraightProjectile;
            if (arrow == null)
            {
                if (spawned != null) Destroy(spawned.gameObject);
                return;
            }
            arrow.LaunchInDirection(arrowDirection, Damage, range.Radius);
        }
    }
}
