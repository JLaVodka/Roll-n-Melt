using System.Collections;
using UnityEngine;

public class Enemies : Fighter
{

    void Awake()
    {
        this.stats = new StatsClass(15, 15, 2, 1);
    }

    public override void InitTurn()
    {
        StartCoroutine(EnemyAI());
    }

    IEnumerator EnemyAI()
    {
        yield return new WaitForSeconds(1f);
        
        Action action = this.actions[Random.Range(0, this.actions.Length)];

        action.SetExecutorAndTarget(this, this.battleManager.GetOpposingFighter());

        this.battleManager.OnFighterAction(action);
    }
}
