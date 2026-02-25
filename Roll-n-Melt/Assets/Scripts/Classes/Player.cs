using UnityEngine;

public class Player : Fighter
{

    [Header ("Player Stats")]
    public PlayerSkillPanel skillPanel;

    [Header("Player Equipment")]
    public WeaponLevel weaponLevel;

    void Awake()
    {
        this.stats = new StatsClass(20, 20, 5, 2);
    }

    public override void InitTurn()
    {
        this.skillPanel.Show();

        for (int i = 0; i < this.actions.Length; i++)
        {
            this.skillPanel.ConfigureButtons(i, this.actions[i].actionName);
        }
    }

    public void ExecuteAction(int index)
    {
        this.skillPanel.Hide();

        Action action =  this.actions[index];

        action.SetExecutorAndTarget(this, this.battleManager.GetOpposingFighter());

        this.battleManager.OnFighterAction(action);

        Debug.Log($"Player executes action: {action.actionName}");
    }
}
