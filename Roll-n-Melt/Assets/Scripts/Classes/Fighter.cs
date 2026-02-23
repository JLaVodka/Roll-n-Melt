using UnityEngine;

public abstract class Fighter : MonoBehaviour
{
    public string IdName;
    public StatsPanel statsPanel;

    public BattleManager battleManager;

    protected StatsClass stats;

    protected virtual void Start()
    {
        this.statsPanel.SetStats(this.IdName, this.stats);
    }

    public void TakeDamage(int damage)
    {
        this.stats.health = Mathf.Clamp(this.stats.health - damage, 0, this.stats.maxHealth);
        this.statsPanel.SetHealth(this.stats.health, this.stats.maxHealth);
    }

    public abstract void InitTurn();
}
