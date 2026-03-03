using UnityEngine;
using UnityEngine.SceneManagement;

public class EnterForge : MonoBehaviour
{
    [Header("Configuracion de la Forja")]
    public string BlackSmithSceneName = "BlackSmithScene";
    public GameObject IconEnterForge;
    private bool playerInRange = false;

    void Start()
    {
        if (IconEnterForge != null) IconEnterForge.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            GameManager.Instance.SceneName = SceneManager.GetActiveScene().name;
            SceneManager.LoadScene(BlackSmithSceneName);
        }
    }

    void EnterBlackSmith()
    {
        GameObject Player = GameObject.FindGameObjectWithTag("Player");
        if (Player != null)
        {
            GameManager.Instance.LastPlayerPosition = Player.transform.position;
        }
        GameManager.Instance.SceneName = SceneManager.GetActiveScene().name;
        SceneManager.LoadScene(BlackSmithSceneName);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = true;
            if (IconEnterForge != null) IconEnterForge.SetActive(true);
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            playerInRange = false;
            if (IconEnterForge != null) IconEnterForge.SetActive(false);
        }
    }
}
