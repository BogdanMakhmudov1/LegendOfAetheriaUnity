using System;
using UnityEngine;

[Serializable]
public class CharacterStats
{
    public string playerName = "Hero";
    public bool isMale = true;

    public int level = 1;
    public int levelCap = 100;
    public bool capBroken = false;
    public int exp = 0;
    public int expToNext = 100;

    public int maxHp = 120;
    public int hp = 120;
    public int maxMp = 60;
    public int mp = 60;
    public int maxStamina = 80;
    public int stamina = 80;

    public int strength = 10;
    public int agility = 10;
    public int intelligence = 10;
    public int vitality = 10;
    public int spirit = 10;
    public int luck = 5;

    public int statPoints = 0;
    public int skillPoints = 0;
    public int gold = 20;

    public event Action OnChanged;

    public string Rank => GetRank(level);

    public static string GetRank(int lvl)
    {
        if (lvl <= 1) return "F";
        string[] ranks = {
            "E-","E","E+","D-","D","D+","C-","C","C+",
            "B-","B","B+","A-","A","A+","S-","S","S+",
            "SS-","SS","SS+","SSS-","SSS","SSS+"
        };
        int idx = Mathf.Clamp((lvl - 2) / 4, 0, ranks.Length - 1);
        return ranks[idx];
    }

    public void RecalculateDerived(bool keepCurrent = true)
    {
        int newMaxHp = 100 + vitality * 12 + level * 8;
        int newMaxMp = 40 + spirit * 8 + intelligence * 4 + level * 3;
        int newMaxSt = 50 + vitality * 4 + agility * 4 + level * 2;

        if (keepCurrent)
        {
            hp = Mathf.Clamp(hp, 0, newMaxHp);
            mp = Mathf.Clamp(mp, 0, newMaxMp);
            stamina = Mathf.Clamp(stamina, 0, newMaxSt);
        }
        maxHp = newMaxHp; maxMp = newMaxMp; maxStamina = newMaxSt;
        if (!keepCurrent) { hp = maxHp; mp = maxMp; stamina = maxStamina; }
        OnChanged?.Invoke();
    }

    public void AddExp(int amount)
    {
        if (amount <= 0) return;
        exp += amount;

        while (exp >= expToNext && (level < levelCap || capBroken))
        {
            exp -= expToNext;
            LevelUp();
        }

        if (!capBroken && level >= levelCap)
        {
            level = levelCap;
            exp = Mathf.Min(exp, expToNext - 1);
        }
        OnChanged?.Invoke();
    }

    private void LevelUp()
    {
        level++;
        expToNext = Mathf.RoundToInt(expToNext * 1.18f + 25);

        // Рост на % от текущих значений (как в ТЗ)
        strength += Mathf.Max(1, Mathf.CeilToInt(strength * 0.03f));
        agility += Mathf.Max(1, Mathf.CeilToInt(agility * 0.03f));
        intelligence += Mathf.Max(1, Mathf.CeilToInt(intelligence * 0.03f));
        vitality += Mathf.Max(1, Mathf.CeilToInt(vitality * 0.03f));
        spirit += Mathf.Max(1, Mathf.CeilToInt(spirit * 0.03f));
        if (level % 5 == 0) luck++;

        statPoints += 3;   // отдельные очки статов
        skillPoints += 1;  // отдельные очки навыков

        RecalculateDerived(keepCurrent: false); // на апе полностью восстанавливаем
        Debug.Log($"Level Up! {level} (Rank {Rank})");
    }

    public void BreakCap()
    {
        capBroken = true;
        levelCap = 999;
        OnChanged?.Invoke();
    }
}