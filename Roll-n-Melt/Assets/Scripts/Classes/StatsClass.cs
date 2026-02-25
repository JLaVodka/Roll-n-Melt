using UnityEngine;

public class StatsClass
{
    public int health;
    public int maxHealth;
    public int Attack;
    public int Defense;

    public StatsClass(int health, int maxHealth, int attack, int defense)
    {
        this.health = health;
        this.maxHealth = maxHealth;
        this.Attack = attack;
        this.Defense = defense;
    }

    public StatsClass Clone()
    {
        return new StatsClass(this.health, this.maxHealth, this.Attack, this.Defense);
    }
}
