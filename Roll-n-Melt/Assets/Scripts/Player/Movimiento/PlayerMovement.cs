using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    public int facingDirection = 1;
    public Rigidbody2D rb;
    public Animator animator;
    public TileEventCombat tileEventCombat;
    private float StepTimer;
    public float StepInterval = 0.5f;

    void Start()
    {
        if (GameManager.Instance != null && GameManager.Instance.LastPlayerPosition != Vector3.zero)
        {
            rb.position = GameManager.Instance.LastPlayerPosition;

            GameManager.Instance.LastPlayerPosition = Vector3.zero;
        }
    }

    void FixedUpdate()
    {
        float Horizontal = Input.GetAxisRaw("Horizontal");
        float Vertical = Input.GetAxisRaw("Vertical");

        if (Horizontal > 0 && transform.localScale.x < 0 || 
        Horizontal < 0 && transform.localScale.x > 0)
        {
            Flip();
        }

        if (Horizontal != 0 || Vertical != 0)
        {
            StepTimer += Time.fixedDeltaTime;
            if (StepTimer >= StepInterval)
            {
                if (tileEventCombat != null)
                {
                    tileEventCombat.CheckTileEvent(rb.position);
                    Debug.Log("Paso de Jugador, Revisando Tile Event.");
                }
                StepTimer = 0f;
            }
        }
        else
        {
            StepTimer = 0f; // Reinicia el temporizador si el jugador no se está moviendo.
        }
        animator.SetFloat("Horizontal", Mathf.Abs(Horizontal));
        animator.SetFloat("Vertical", Mathf.Abs(Vertical));

        rb.linearVelocity = new Vector2(Horizontal, Vertical)* speed;
    }

    void OnMovementFinished()
    {
        tileEventCombat.CheckTileEvent(rb.position);
    }

    void Flip()
    {
        facingDirection *= -1;
        Vector3 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }

}
