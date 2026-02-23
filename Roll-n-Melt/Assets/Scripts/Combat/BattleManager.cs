using UnityEngine;

public class BattleManager : MonoBehaviour
{
    private Fighter[] fighters;
    private int fighterIndex = 0;

    void Start()
    {
        LogPanel.Write("Battle Start!");
        this.fighterIndex = 0;
    }
}
