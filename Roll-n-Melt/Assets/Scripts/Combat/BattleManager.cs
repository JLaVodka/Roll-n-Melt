using UnityEngine;
using System.Collections;

public class BattleManager : MonoBehaviour
{
    public Fighter[] fighters;
    private int fighterIndex = 0;
    private bool isCombatActive;

    void Start()
    {
        LogPanel.Write("Battle Start!");
        this.fighterIndex = 0;
        this.isCombatActive = true;
        StartCoroutine(this.CombatLoop());
    }

    IEnumerator CombatLoop()
    {
        while (this.isCombatActive)
        {
            yield return new WaitForSeconds(2f);
            var currentTurn = this.fighters[this.fighterIndex];

            LogPanel.Write($"It's {currentTurn.IdName}'s turn!");

            currentTurn.InitTurn();

            this.fighterIndex = (this.fighterIndex + 1) % this.fighters.Length;
        }
    }
}
