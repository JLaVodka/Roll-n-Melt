using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;

public enum HealthModifierType
{
    BaseStats,
    DmgAndHeal,
    Percentage
}

public enum WeaponLevel
{
    None,
    Tin,
    Copper,
    Iron,
    Steel,
    Mythril
}

public class ModifierHealth : Action
{
    [Header("Health Modifier Info")]
    public float Amount;
    public HealthModifierType ModifierType;

    [Header("Config Dice")]
    public WeaponLevel weaponLevel;

    protected override void OnRun()
    {
        float FinalDice = this.GetModified();
        this.Target.TakeDamage((int)FinalDice);

        Debug.Log($"Health Modifier applied: {FinalDice} damage to {this.Target.IdName}");
    }

    public float GetModified()
    {
        int DiceFaces;
        switch (weaponLevel)
        {
            case WeaponLevel.Tin:
                DiceFaces = 2;
            break;

            case WeaponLevel.Copper:
                DiceFaces = 4;
            break;

            case WeaponLevel.Iron:
                DiceFaces = 6;
            break;

            case WeaponLevel.Steel:
                DiceFaces = 12;
            break;

            case WeaponLevel.Mythril:
                DiceFaces = 20;
            break;

            default: return this.Amount;
        }
        

        int DiceRoll = Random.Range(1,DiceFaces + 1);

        switch (this.ModifierType)
        {
            case HealthModifierType.BaseStats:
                StatsClass ExecutorStats = this.Executor.GetCurrentStats();
                StatsClass  TargetStats = this.Target.GetCurrentStats();

                float RawDmg = (DiceRoll + ExecutorStats.Attack) - TargetStats.Defense;

                return Mathf.Max(1, RawDmg);
            
            case HealthModifierType.DmgAndHeal:

                return this.Amount;
            
            case HealthModifierType.Percentage:
                StatsClass rStats = this.Target.GetCurrentStats();
            
                return rStats.maxHealth * this.Amount;
        }

        throw new System.Exception("Invalid Weapon Level or Modifier Type");
    }
}
