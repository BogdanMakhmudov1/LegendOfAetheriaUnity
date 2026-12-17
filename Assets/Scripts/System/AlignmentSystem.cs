using UnityEngine;

public class AlignmentSystem : MonoBehaviour
{
    public Faction current = Faction.Neutral;
    public int betrayalsTotal;
    public int betrayalsGood;
    public int betrayalsEvil;
    public bool badEndingLocked; // слишком много предательств

    public bool CanUse(Faction required)
    {
        if (required == Faction.Neutral) return true;
        if (current == Faction.Neutral) return true; // нейтрал может использовать обе стороны
        return current == required;
    }

    public void SwitchFaction(Faction next)
    {
        if (next == current) return;

        if (current == Faction.Good) betrayalsGood++;
        if (current == Faction.Evil) betrayalsEvil++;
        if (current != Faction.Neutral) betrayalsTotal++;

        current = next;

        if (betrayalsTotal >= 4 && betrayalsGood >= 1 && betrayalsEvil >= 1)
        {
            badEndingLocked = true; // хорошая концовка недоступна
            Debug.Log("Слишком много предательств: хорошая концовка заблокирована.");
        }
    }

    public string RecruitMessage()
    {
        if (current != Faction.Neutral) return "";
        return "Обе стороны (Добро и Зло) пытаются вас завербовать. Выбор за вами.";
    }
}