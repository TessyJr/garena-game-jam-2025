using UnityEngine;

public class PlayerInputComponent : MonoBehaviour
{
    [Header("Menu Canvas Settings")]
    [SerializeField] MenuCanvasManager _menuCanvasManager;

    [Header("Spawn Settings")]
    [SerializeField] GameObject _objectToSpawn;
    [SerializeField] float _spawnForce = 4f;

    [Header("Sound Settings")]
    [SerializeField] AudioSource _ejectSound;

    private PlayerMovementComponent _playerMovement;

    void Awake()
    {
        _playerMovement = GetComponent<PlayerMovementComponent>();
    }

    private static readonly KeyCode[] EjectKeys =
        { KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S, KeyCode.Space };

    void Update()
    {
        if (_menuCanvasManager != null && _menuCanvasManager._isSpectating) return;

        if (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift))
        {
            foreach (KeyCode key in EjectKeys)
            {
                if (!Input.GetKeyDown(key) || !GameInputManager.Instance.IsButtonActive(key)) continue;
                DropObject(key);
                return;
            }
        }

        _playerMovement.HandleMovement();
        _playerMovement.HandleJumping();
        _playerMovement.HandleClimbing();
        _playerMovement.HandleTeleport();
    }

    private void DropObject(KeyCode keyCode)
    {
        if (_objectToSpawn == null || !_objectToSpawn.activeSelf ||
            !_objectToSpawn.TryGetComponent(out ObjectInputButtonComponent pickup) || !pickup.enabled ||
            !_objectToSpawn.TryGetComponent(out Rigidbody2D body) || !body.simulated)
        {
            Debug.LogError($"{name}: assign an active memory key prefab with a pickup and simulated Rigidbody2D.", this);
            return;
        }

        var spawned = Instantiate(pickup, transform.position + Vector3.up * 0.3f, Quaternion.identity);
        spawned.SetKeyCode(keyCode);
        Vector2 direction = _playerMovement.GetDirection() == Direction.Left ? Vector2.left : Vector2.right;
        spawned.GetComponent<Rigidbody2D>().AddForce(direction * _spawnForce, ForceMode2D.Impulse);
        GameInputManager.Instance.Unequip(keyCode);
        if (_ejectSound != null) _ejectSound.Play();
    }
}
