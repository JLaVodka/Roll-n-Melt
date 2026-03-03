using UnityEngine;

public class BtnExit : MonoBehaviour
{
    public void ExitForge()
    {
        if (GameManager.Instance != null)
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ExitCombat();
            }else{
                Debug.LogWarning("GameManager no encontrado. Asegúrate de que el GameManager esté presente en la escena.");
            }
        }
    }
}
