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
    private MenuCanvasManager _menu;
    private Vector2[] _restPositions;
    private Vector3[] _restScales;
    private CanvasGroup[] _indicators;
    private float _progress;
    private float _holdTime;

    private void Start()
    {
        _inputManager = GameInputManager.Instance;
        if (_inputManager == null)
        {
            Debug.LogError("GameInputManager.Instance is null. Make sure it is properly initialized.", this);
            return;
        }
        _menu = FindFirstObjectByType<MenuCanvasManager>();
        _restPositions = new Vector2[keySlots.Length];
        _restScales = new Vector3[keySlots.Length];
        _indicators = new CanvasGroup[keySlots.Length];
        for (int i = 0; i < keySlots.Length; i++)
        {
            if (keySlots[i] == null) continue;
            var key = keySlots[i].rectTransform;
            _restPositions[i] = key.anchoredPosition;
            _restScales[i] = key.localScale;
            _indicators[i] = CreateEjectIcon(key);
        }
        _inputManager.SlotsChanged += UpdateKeySlots;
        UpdateKeySlots();
    }

    // Pixel-art eject symbol, independent of font glyph support.
    private static CanvasGroup CreateEjectIcon(RectTransform key)
    {
        var icon = new GameObject("Eject", typeof(RectTransform), typeof(CanvasGroup));
        var rect = (RectTransform)icon.transform;
        rect.SetParent(key, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.sizeDelta = new Vector2(16f, 14f);
        rect.anchoredPosition = Vector2.up * 19f;
        var group = icon.GetComponent<CanvasGroup>();
        group.blocksRaycasts = false;
        group.alpha = 0f;

        for (int row = 0; row < 5; row++)
        {
            bool bar = row == 4;
            var stripe = new GameObject("Stripe", typeof(RectTransform), typeof(Image));
            var image = stripe.GetComponent<Image>();
            image.rectTransform.SetParent(rect, false);
            image.rectTransform.sizeDelta = new Vector2(bar ? 16 : 4 + row * 4, bar ? 3 : 2);
            image.rectTransform.anchoredPosition = Vector2.up * (bar ? -5.5f : 6 - row * 2);
            image.color = new Color32(255, 226, 116, 255);
            image.raycastTarget = false;
            var shadow = stripe.AddComponent<Shadow>();
            shadow.effectDistance = Vector2.down * 2f;
            shadow.effectColor = new Color32(39, 27, 47, 220);
        }
        return group;
    }

    private void LateUpdate()
    {
        if (_inputManager == null) return;
        bool held = (_menu == null || !_menu._isSpectating) &&
                    (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift));
        if (!held && _progress == 0f) return;

        float dt = Time.unscaledDeltaTime;
        _progress = Mathf.MoveTowards(_progress, held ? 1f : 0f, dt / (held ? 0.18f : 0.12f));
        if (_progress == 0f) _holdTime = 0f;
        else if (_progress == 1f) _holdTime += dt;

        // Ease out with a small overshoot, then float while Shift stays down.
        float t = _progress - 1f;
        float spring = 1f + t * t * (3f * t + 2f);
        float bob = Mathf.Sin(_holdTime * 5f) * _progress;
        for (int i = 0; i < keySlots.Length && i < GameInputManager.Capacity; i++)
        {
            if (keySlots[i] == null) continue;
            bool owned = _inputManager.GetKeyInSlot(i) != KeyCode.None;
            var key = keySlots[i].rectTransform;
            key.anchoredPosition = _restPositions[i] + Vector2.up * (owned ? 7f * spring + bob : 0f);
            key.localScale = _restScales[i] * (owned ? 1f + 0.07f * spring : 1f);
            _indicators[i].alpha = owned ? Mathf.Clamp01(spring) : 0f;
        }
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
