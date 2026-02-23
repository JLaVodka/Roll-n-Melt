using UnityEngine;

public class Player : Fighter
{

    void Awake()
    {
        this.stats = new StatsClass(20, 20, 5, 2.0f);
    }

    public override void InitTurn()
    {
        
    }
}
