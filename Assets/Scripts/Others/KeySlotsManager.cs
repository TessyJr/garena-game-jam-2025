using UnityEngine;
using UnityEngine.UI;

public class KeySlotsManager : MonoBehaviour
{
    [Header("Key Slot Images")]
    [SerializeField] private Image[] keySlots;

    [Header("Sprite Settings")]
    [SerializeField] private Sprite _wKeySprite;
    [SerializeField] private Sprite _aKeySprite;
    [SerializeField] private Sprite _sKeySprite;
    [SerializeField] private Sprite _dKeySprite;
    [SerializeField] private Sprite _spaceKeySprite;
    [SerializeField] private Sprite _emptyKeySprite;

    private GameInputManager _inputManager;

    private void Start()
    {
        _inputManager = GameInputManager.Instance;
        if (_inputManager == null)
        {
            Debug.LogError("GameInputManager.Instance is null. Make sure it is properly initialized.", this);
            return;
        }
        _inputManager.SlotsChanged += UpdateKeySlots;
        UpdateKeySlots();
    }

    private void OnDestroy()
    {
        if (_inputManager != null) _inputManager.SlotsChanged -= UpdateKeySlots;
    }

    private void UpdateKeySlots()
    {
        for (int i = 0; i < keySlots.Length; i++)
        {
            if (keySlots[i] == null) continue;
            var key = i < GameInputManager.Capacity ? _inputManager.GetKeyInSlot(i) : KeyCode.None;
            keySlots[i].sprite = key switch
            {
                KeyCode.W => _wKeySprite,
                KeyCode.A => _aKeySprite,
                KeyCode.S => _sKeySprite,
                KeyCode.D => _dKeySprite,
                KeyCode.Space => _spaceKeySprite,
                _ => _emptyKeySprite
            };
        }
    }
}
