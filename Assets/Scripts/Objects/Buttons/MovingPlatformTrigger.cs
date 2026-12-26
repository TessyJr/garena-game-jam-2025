using UnityEngine;
using System.Collections.Generic;

public class MovingPlatformTrigger : MonoBehaviour
{
    [Header("Button Settings")]
    [SerializeField] private Sprite _buttonOn;
    [SerializeField] private Sprite _buttonOff;
    private SpriteRenderer _buttonSpriteRenderer;

    [Header("Platform Settings")]
    [SerializeField] private Transform platform;
    [SerializeField] private Vector3 moveDirection = Vector3.up;
    [SerializeField, Min(0.001f)] private float moveDistance = 2f;
    [SerializeField, Min(0.001f)] private float moveSpeed = 2f;
    private Vector3 initialPosition;
    private bool returning;
    private Collider2D platformCollider;
    private readonly List<ContactPoint2D> contacts = new();

    private readonly HashSet<Collider2D> objectsInTrigger = new();

    private void Awake()
    {
        _buttonSpriteRenderer = GetComponent<SpriteRenderer>();
        if (platform != null)
        {
            initialPosition = platform.position;
            platformCollider = platform.GetComponent<Collider2D>();
        }
        ValidateMotion();
    }

    private void OnValidate()
    {
        if (!HasValidTravel())
            Debug.LogWarning("Platform button needs a nonzero direction and positive, finite distance and speed.", this);
    }

    private bool HasValidTravel()
    {
        float travelSquared = (moveDirection * moveDistance).sqrMagnitude;
        return moveSpeed > 0f && moveSpeed <= float.MaxValue && moveDistance > 0f
            && travelSquared > 1e-10f && travelSquared <= float.MaxValue;
    }

    private bool ValidateMotion()
    {
        if (platform != null && HasValidTravel() && initialPosition + moveDirection * moveDistance != initialPosition)
            return true;

        string reason = platform == null
            ? "Assign a platform Transform."
            : "Set positive, finite speed and distance and a direction that produces distinct endpoints.";
        Debug.LogError($"Platform button '{name}' in '{gameObject.scene.name}' disabled. {reason}", this);
        enabled = false;
        return false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("ButtonObject"))
        {
            if (!isActiveAndEnabled || !objectsInTrigger.Add(other) || objectsInTrigger.Count > 1) return;

            if (_buttonSpriteRenderer != null) _buttonSpriteRenderer.sprite = _buttonOn;
            returning = false;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("ButtonObject"))
        {
            if (!objectsInTrigger.Remove(other) || objectsInTrigger.Count > 0) return;

            if (_buttonSpriteRenderer != null) _buttonSpriteRenderer.sprite = _buttonOff;
        }
    }

    private void OnDisable()
    {
        objectsInTrigger.Clear();
        if (_buttonSpriteRenderer != null) _buttonSpriteRenderer.sprite = _buttonOff;
    }

    private void FixedUpdate()
    {
        if (objectsInTrigger.Count == 0 || !ValidateMotion()) return;

        Vector3 end = initialPosition + moveDirection * moveDistance;
        if (platform.position == end) returning = true;
        else if (platform.position == initialPosition) returning = false;

        Vector3 target = returning ? initialPosition : end;
        Vector3 next = Vector3.MoveTowards(platform.position, target, moveSpeed * Time.fixedDeltaTime);
        CarryPlayer(next - platform.position);
        platform.position = next;
    }

    private void CarryPlayer(Vector2 displacement)
    {
        if (platformCollider == null) return;

        // Read the previous physics step's support contacts before moving either body.
        platformCollider.GetContacts(contacts);
        foreach (var contact in contacts)
        {
            if (contact.point.y <= platformCollider.bounds.center.y || Mathf.Abs(contact.normal.y) < 0.7f)
                continue;

            var rider = contact.collider == platformCollider ? contact.otherCollider : contact.collider;
            var body = rider.attachedRigidbody;
            if (body == null || !body.TryGetComponent(out PlayerMovementComponent player)) continue;
            if (player._isClimbing || body.velocity.y > 0.01f) return;

            // Translate once per tick, preserving Pipop's independent walking velocity.
            body.position += displacement;
            return;
        }
    }
}
