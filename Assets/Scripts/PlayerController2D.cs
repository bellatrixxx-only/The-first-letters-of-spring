using UnityEngine;

public class PlayerController2D : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float rotationOffset = 0f;

    private InteractionTooltipUI tooltipUI;
    private Rigidbody2D rb;
    private Vector2 movement;
    private Interactable currentInteractable;
    private bool canMove = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        tooltipUI = FindObjectOfType<InteractionTooltipUI>();

        if (tooltipUI == null)
            Debug.LogWarning("️ Tooltip UI не найден в сцене!");
        else
            Debug.Log("Tooltip UI найден и подключен.");
    }

    private void Update()
    {
        
        if (currentInteractable != null && Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log($"[Player] Нажата E! Текущий объект: {currentInteractable.name}");
            currentInteractable.onInteract?.Invoke();
        }

        if (!canMove)
        {
            movement = Vector2.zero;
            return;
        }

        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        if (movement != Vector2.zero)
        {
            float angle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg;
            rb.MoveRotation(angle + rotationOffset);
        }
    }

    private void FixedUpdate()
    {
        if (rb != null && canMove)
        {
            Vector2 targetPosition = rb.position + movement * moveSpeed * Time.fixedDeltaTime;
            rb.MovePosition(targetPosition);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable == null) return;

        currentInteractable = interactable;

        Debug.Log($"[Player] Вошел в зону: {interactable.name}");

       
        if (tooltipUI != null && interactable.tooltipPoint != null)
        {
            if (tooltipUI.gameObject != null) 
            {
                tooltipUI.Show(interactable.tooltipPoint);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        Interactable interactable = other.GetComponent<Interactable>();
        if (interactable == null || interactable != currentInteractable) return;

        currentInteractable = null;

        if (tooltipUI != null && tooltipUI.gameObject != null)
        {
            tooltipUI.Hide();
        }
    }

    public void SetCanMove(bool canMove)
    {
        Debug.Log("[Player] SetCanMove(" + canMove + ")");
        this.canMove = canMove;
    }
}