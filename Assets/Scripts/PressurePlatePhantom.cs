using UnityEngine;
using UnityEngine.Events;

public class PressurePlatePhantom : MonoBehaviour
{
    [Header("Eventos")]
    public UnityEvent onPressed;
    [HideInInspector] public BoxCollider2D boxColl;

    private void Awake()
    {
        boxColl = GetComponent<BoxCollider2D>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.gameObject.CompareTag("Phantom"))
        {
            return;
        }
        onPressed?.Invoke();
        boxColl.enabled = false;
    }
}
