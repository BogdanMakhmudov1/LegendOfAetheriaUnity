using UnityEngine;

[CreateAssetMenu(menuName = "Aetheria/Item Definition")]
public class ItemDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    [TextArea] public string description;

    public ItemType type;
    public Rarity rarity = Rarity.Common;
    public Faction requiredFaction = Faction.Neutral;
    public int requiredLevel = 1;

    // Weapon/Armor
    public int attack;
    public int defense;

    // Potion
    public PotionEffectType potionEffect;
    public int potionPower; // HP/MP/Stamina/EXP количество

    // Relic scaling (для сферы/сета)
    public bool isSphereRelic;
    public int maxScaledAttack;
    public int maxScaledDefense;
}