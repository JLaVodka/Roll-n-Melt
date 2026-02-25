using UnityEngine;

public abstract class Fighter : MonoBehaviour
{
    public string IdName;
    public StatsPanel statsPanel;

    public BattleManager battleManager;

    protected StatsClass stats;

    protected Action[] actions;

    public bool isAlive
    {
        get => this.stats.health > 0;
    }

    protected virtual void Start()
    {

        if (this.statsPanel == null)
        {
            Debug.LogError($"StatsPanel for {this.IdName} is not assigned!");
        }

        this.statsPanel.SetStats(this.IdName, this.stats);
        this.actions = this.GetComponentsInChildren<Action>();
    }

    public void TakeDamage(int damage)
    {
        Debug.Log($"{this.IdName} takes {damage} damage!");

        this.stats.health = Mathf.Clamp(this.stats.health - damage, 0, this.stats.maxHealth);
        this.statsPanel.SetHealth(this.stats.health, this.stats.maxHealth);

        Debug.Log($"{this.IdName} has {this.stats.health} health remaining.");
    }

    public StatsClass GetCurrentStats()
    {
        return this.stats.Clone();
    }


    public abstract void InitTurn();
}
