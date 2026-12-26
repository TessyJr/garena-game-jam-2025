using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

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
            Debug.LogError("GameInputManager.Instance is null. Make sure it is properly initialized.");
        }
    }

    private void Update()
    {
        UpdateKeySlots();
    }

    private void UpdateKeySlots()
    {
        if (_inputManager == null) return;

        List<Sprite> activeButtons = GetActiveButtons();

        for (int i = 0; i < keySlots.Length; i++)
        {
            keySlots[i].sprite = i < activeButtons.Count ? activeButtons[i] : _emptyKeySprite;
        }
    }

    private List<Sprite> GetActiveButtons()
    {
        List<Sprite> activeButtons = new List<Sprite>();

        if (_inputManager.IsButtonActive(KeyCode.W)) activeButtons.Add(_wKeySprite);
        if (_inputManager.IsButtonActive(KeyCode.A)) activeButtons.Add(_aKeySprite);
        if (_inputManager.IsButtonActive(KeyCode.S)) activeButtons.Add(_sKeySprite);
        if (_inputManager.IsButtonActive(KeyCode.D)) activeButtons.Add(_dKeySprite);
        if (_inputManager.IsButtonActive(KeyCode.Space)) activeButtons.Add(_spaceKeySprite);

        return activeButtons;
    }
}
