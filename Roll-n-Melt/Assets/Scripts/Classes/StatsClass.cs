using UnityEngine;

public class StatsClass
{
    public int health;
    public int maxHealth;
    public int attack;
    public float Defense;

    public StatsClass(int health, int maxHealth, int attack, float defense)
    {
        this.health = health;
        this.maxHealth = maxHealth;
        this.attack = attack;
        this.Defense = defense;
    }

    public StatsClass Clone()
    {
        return new StatsClass(this.health, this.maxHealth, this.attack, this.Defense);
    }
}
