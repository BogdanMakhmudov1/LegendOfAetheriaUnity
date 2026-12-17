using UnityEngine;

[CreateAssetMenu(menuName = "Aetheria/Skill Definition")]
public class SkillDefinition : ScriptableObject
{
    public string id;
    public string displayName;
    [TextArea] public string description;
    public SkillCategory category;
    public Rarity rarity = Rarity.Common;
    public Faction requiredFaction = Faction.Neutral;

    public int basePower = 10;
    public int manaCost = 0;
    public int staminaCost = 0;

    public int minLevelToUnlock = 1;
    public bool isDestructionSkill; // для навыков разрушения городов/стран
}