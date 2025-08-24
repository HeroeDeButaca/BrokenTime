using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class OneWayPlatformPlayer : MonoBehaviour
{
    [Header("Movimiento")]
    public float jumpForce = 12f;

    [Header("Drop-through")]
    public float dropDuration = 0.25f; // tiempo que ignoras la colisi�n al bajar

    [Header("Detecci�n")]
    public Vector2 groundBoxSize = new Vector2(0.9f, 0.1f);
    public float groundCheckOffsetY = -0.5f; // ajustar seg�n el pivote del jugador

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private LayerMask floorLayer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();
        floorLayer = LayerMask.GetMask("Floor"); // aseg�rate de tener una layer llamada "Floor"
    }

    void Update()
    {
        if ((Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.W)) && IsGrounded())
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            TryDropDown();
        }
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
    }

    private bool IsGrounded()
    {
        // caja peque�a debajo del jugador para detectar suelo
        Vector2 boxCenter = (Vector2)transform.position + Vector2.up * groundCheckOffsetY;
        RaycastHit2D hit = Physics2D.BoxCast(boxCenter, groundBoxSize, 0f, Vector2.down, 0.01f, floorLayer);
        return hit.collider != null;
    }

    private void TryDropDown()
    {
        // comprobamos si estamos encima de una plataforma Floor (por layer y/o tag)
        Collider2D[] hits = Physics2D.OverlapBoxAll(
            (Vector2)transform.position + Vector2.up * groundCheckOffsetY,
            groundBoxSize,
            0f,
            floorLayer
        );

        foreach (var col in hits)
        {
            if (col != null && (col.CompareTag("Floor") || ((1 << col.gameObject.layer) & floorLayer) != 0))
            {
                // Ignorar colisi�n temporalmente
                StartCoroutine(DisableCollisionWithPlatform(col));
                break;
            }
        }
    }

    private IEnumerator DisableCollisionWithPlatform(Collider2D platformCollider)
    {
        Physics2D.IgnoreCollision(playerCollider, platformCollider, true);
        // Empuj�n leve hacia abajo para atravesar sin quedar enganchado
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, -2f);
        yield return new WaitForSeconds(dropDuration);
        Physics2D.IgnoreCollision(playerCollider, platformCollider, false);
    }

    // (Opcional) para visual debugging en el editor
    void OnDrawGizmosSelected()
    {
        Vector2 boxCenter = (Vector2)transform.position + Vector2.up * groundCheckOffsetY;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(boxCenter, groundBoxSize);
    }
}
