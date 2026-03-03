using UnityEngine;
using System.Collections;
using Unity.VectorGraphics;
using UnityEngine.SceneManagement;

public enum CombatState
{
    WaitingTurn,
    FighterAction,
    NextTurn,
    CheckVictory
}

public class BattleManager : MonoBehaviour
{
    public Fighter[] fighters;
    private int fighterIndex = 0;
    private bool isCombatActive;
    private CombatState combatState;
    private Action currentAction;

    void Start()
    {
        LogPanel.Write("Battle Start!");

        foreach (var fighter in this.fighters)
        {
            fighter.battleManager = this;
        }

        this.combatState = CombatState.NextTurn;

        this.fighterIndex = -1;
        this.isCombatActive = true;
        StartCoroutine(this.CombatLoop());
    }

    IEnumerator CombatLoop()
    {
        while (this.isCombatActive)
        {
            switch (this.combatState)
            {
                case CombatState.WaitingTurn:
                    yield return null;
                    break;

                case CombatState.FighterAction:
                    LogPanel.Write($"{this.fighters[this.fighterIndex].IdName} uses {currentAction.actionName}.");
                    yield return null;
                    currentAction.Run();

                    yield return new WaitForSeconds(currentAction.animationDuration + 0.5f);
                    this.combatState = CombatState.CheckVictory;

                    currentAction = null;
                    break;
                

                case CombatState.CheckVictory:
                    // Check if any fighter has been defeated
                    foreach (var fighter in this.fighters)
                    {
                        if (!fighter.isAlive)
                        {
                            LogPanel.Write($"{fighter.IdName} has been defeated!");
                            this.isCombatActive = false;
                            GameManager.Instance.ExitCombat();
                        }
                        else if (this.isCombatActive)
                        {
                            this.combatState = CombatState.NextTurn;
                        }
                        
                    }
                    yield return null;
                    break;

                case CombatState.NextTurn:
                    yield return new WaitForSeconds(1f);
                    this.fighterIndex = (this.fighterIndex +1) % this.fighters.Length;
                    var currentTurn = this.fighters[this.fighterIndex];

                    LogPanel.Write($"It's {currentTurn.IdName}'s turn!");
                    currentTurn.InitTurn();

                    

                    this.combatState = CombatState.WaitingTurn;
                    break;
                    
            }
        }
    }

    public Fighter GetOpposingFighter()
    {
        if (this.fighterIndex == 0)
        {
            return this.fighters[1];
        } else {
            return this.fighters[0];
        }    
    }

    public void OnFighterAction(Action action)
    {
        this.currentAction = action;
        this.combatState = CombatState.FighterAction;
    }

}
