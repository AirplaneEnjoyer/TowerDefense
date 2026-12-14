using UnityEngine;

public class SlownessTower : Tower
{
    [Header("Dirt clump (normal attack)")]
    [SerializeField] private float hitSlowMultiplier = 0.5f;

    [SerializeField] private float hitSlowDuration = 2f;

    [SerializeField] private float hitStunDuration = 0f;

    [Header("Dirt patch (ability)")]
    [SerializeField] private DirtPatch dirtPatchPrefab;

    [SerializeField] private float abilityCooldown = 15f;

    [SerializeField] private int patchEnemyLimit = 10;

    [SerializeField] private float patchSlowMultiplier = 0.5f;
    [SerializeField] private float patchSlowDuration = 2f;

    [SerializeField] private float patchDamage = 0f;

    [SerializeField] private float patchStunDuration = 0f;

    [SerializeField] private LayerMask groundLayer;

    private DirtPatch activePatch;
    private float abilityTimer;

    protected override void Awake()
    {
        base.Awake();

        if (projectilePrefab != null && !(projectilePrefab is DirtProjectile))
        {
            Debug.LogError(name + ": the SlownessTower needs a projectile prefab with the DirtProjectile component.", this);
        }
    }

    protected override void OnPlaced()
    {
        abilityTimer = 0f;
    }

    protected override void Update()
    {
        base.Update();

        if (!IsPlaced)
        {
            return;
        }

        if (abilityTimer > 0f)
        {
            abilityTimer -= Time.deltaTime;
        }
        if (abilityTimer <= 0f && activePatch == null && currentTarget != null)
        {
            ThrowDirtPatch(currentTarget);
            abilityTimer = abilityCooldown;
        }
    }

    protected override void Attack(EnemyMovement target)
    {
        Projectile spawned = SpawnProjectile();
        DirtProjectile dirt = spawned as DirtProjectile;
        if (dirt == null)
        {
            if (spawned != null) Destroy(spawned.gameObject);
            return;
        }

        dirt.SetUp(hitSlowMultiplier, hitSlowDuration, hitStunDuration);
        dirt.LaunchAt(target, Damage);
    }

    private void ThrowDirtPatch(EnemyMovement target)
    {
        if (dirtPatchPrefab == null)
        {
            Debug.LogWarning(name + " has no dirt patch prefab assigned.", this);
            return;
        }

        Vector3 spot = target.transform.position;
        if (Physics.Raycast(spot + Vector3.up * 5f, Vector3.down, out RaycastHit hit, 20f, groundLayer))
        {
            spot = hit.point + Vector3.up * 0.02f;
        }
        activePatch = Instantiate(dirtPatchPrefab, spot, Quaternion.identity);
        activePatch.SetUp(patchSlowMultiplier, patchSlowDuration, patchDamage, patchStunDuration, patchEnemyLimit);
    }
}