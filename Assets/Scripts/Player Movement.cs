using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Parry")]
    public float parryWindow;
    public float parryExtension;
    public float parryCooldown;
    public GameObject parryEffectPrefab;

    private bool parryActive;
    private float parryEndTime;
    private bool parryLanded;
    [SerializeField] private float nextParryTime;

    // active only while the window is open
    public bool IsParrying => parryActive && Time.time < parryEndTime;
    
    
    public float moveSpeed;
    public Rigidbody2D rb;
    public float jumpForce;

    Vector2 input;

    [Header("Ground Check")]
    public Transform groundCheckPoint;
    public float rayLength;
    public LayerMask groundLayer;
    private bool isGrounded;

    [Header("Knockback")]
    private bool isKnockedBack = false;
    public float knockbackDuration;

    private Inetractable nearbyInteractable;

    public void JumpInput(InputAction.CallbackContext context)
    {
        if (Time.timeScale == 0f) return;

        if (context.canceled) return;
        if (!isGrounded) return;

        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        Debug.Log("Jumping");
    }

    public void MoveInput(InputAction.CallbackContext context)
    {
        input = context.ReadValue<Vector2>();
    }

    void Update()
    {
        isGrounded = Physics2D.Raycast(groundCheckPoint.position, Vector2.down, rayLength, groundLayer);
        Debug.DrawRay(groundCheckPoint.position, Vector2.down * rayLength, isGrounded ? Color.green : Color.red);

        Flip();

        if (parryActive && Time.time >= parryEndTime)
        {
            parryActive = false;

            if (!parryLanded)
                nextParryTime = Time.time + parryCooldown;
        }
    }

    void Flip()
    {
        if (input.x > 0)
        {
            transform.localScale = new Vector3(1f, transform.localScale.y, transform.localScale.z);
        }
        else if (input.x < 0)
        {
            transform.localScale = new Vector3(-1f, transform.localScale.y, transform.localScale.z);
        }
    }

    void FixedUpdate()
    {
        if (isKnockedBack) return;

        // Only touch horizontal velocity — leave vertical (gravity/jump) untouched
        rb.linearVelocity = new Vector2(input.x * moveSpeed, rb.linearVelocity.y);
    }

    public void SetKnockedBack(float duration)
    {
        StartCoroutine(KnockbackRoutine(duration));
    }

    System.Collections.IEnumerator KnockbackRoutine(float duration)
    {
        isKnockedBack = true;
        yield return new WaitForSeconds(duration);
        isKnockedBack = false;
    }


    void OnTriggerEnter2D(Collider2D other)
    {
        Inetractable interactable = other.GetComponent<Inetractable>();
        if (interactable != null) nearbyInteractable = interactable;
        Debug.Log("Entered trigger: " + other.name);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.GetComponent<Inetractable>() == nearbyInteractable)
            nearbyInteractable = null;
    }

    public void InteractInput(InputAction.CallbackContext context)
    {
        

        if (Time.timeScale == 0f) return;
        if (!context.performed) return;

        Debug.Log("Calling Interact on " + nearbyInteractable);
        if (nearbyInteractable != null) nearbyInteractable.Interact();
    }

    public void ParryInput(InputAction.CallbackContext context)
    {
        

        if (Time.timeScale == 0f) return;
        if (!context.started) return;
        if (parryActive) return;
        if (Time.time < nextParryTime) return;

        parryActive = true;
        parryLanded = false;
        parryEndTime = Time.time + parryWindow;
    }

    

    // called by the projectile when a parry succeds
    public void OnParrySuccess(Vector2 position)
    {
        parryLanded = true;
        parryEndTime += parryExtension;

        if (parryEffectPrefab != null)
        {
            Instantiate(parryEffectPrefab, position, Quaternion.identity);
        }

        if (HitStop.Instance != null)
        {
            HitStop.Instance.Freeze(0.006f);
        }
        
    }

}