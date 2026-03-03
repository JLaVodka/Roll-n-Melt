using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public Vector3 LastPlayerPosition;
    public string SceneName;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void EnterCombat(string combatSceneName)
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null) LastPlayerPosition = player.transform.position;

        SceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene("BattleScene");
    }

    public void ExitCombat()
    {
        if (!string.IsNullOrEmpty(SceneName))
        {
            SceneManager.LoadScene(SceneName);
        }else{
            SceneManager.LoadScene("GameScene");
        }
    }
}
