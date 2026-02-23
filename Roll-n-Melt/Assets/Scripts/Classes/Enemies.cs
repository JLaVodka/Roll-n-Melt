using UnityEngine;

public class Enemies : Fighter
{

    void Awake()
    {
        this.stats = new StatsClass(15, 15, 2, 1.0f);
    }

    public override void InitTurn()
    {
        
    }
}
