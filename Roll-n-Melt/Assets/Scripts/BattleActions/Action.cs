using UnityEngine;

public abstract class Action : MonoBehaviour
{
     [Header("Action Info")]
    public string actionName;
    public float animationDuration;

    public bool selfInflicted;
    public GameObject effectPrefab;

    protected Fighter Executor;
    protected Fighter Target;

    private void Animated()
    {
        var go = UnityEngine.Object.Instantiate(this.effectPrefab, Target.transform.position, Quaternion.identity);
        UnityEngine.Object.Destroy(go, this.animationDuration);
    }

    public void Run()
    {
        if (this.selfInflicted)
        {
            this.Target = this.Executor;
        }
        
        // Execute the action effect visually
        this.Animated();
        
        // Execute the actual battle logic
        this.OnRun();
    }

    public void SetExecutorAndTarget(Fighter executor, Fighter target)
    {
        this.Executor = executor;
        this.Target = target;
    }

    protected abstract void OnRun();
}
