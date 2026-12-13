using UnityEngine;

[CreateAssetMenu(fileName = "NewTowerData", menuName = "Studio Zero/Tower Data")]
public class TowerData : ScriptableObject
{
    [Header("Identity")]
    [Tooltip("Name shown in the shop and the tower info panel.")]
    public string towerName = "New Tower";

    [Header("Base combat stats")]
    [Tooltip("Damage of one hit, before any Baker bonus.")]
    public float damage = 5f;


    [Tooltip("Seconds between attacks.")]
    public float attackCooldown = 2f;
}
