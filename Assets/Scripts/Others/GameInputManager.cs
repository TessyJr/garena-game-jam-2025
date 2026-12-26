using System;
using UnityEngine;

public class GameInputManager : MonoBehaviour
{
    public static GameInputManager Instance { get; private set; }
    public const int Capacity = 2;

    // Keep the serialized names so existing prefab overrides remain valid.
    [Header("Starting keys (choose up to two)")]
    [SerializeField] private bool buttonW;
    [SerializeField] private bool buttonA;
    [SerializeField] private bool buttonS;
    [SerializeField] private bool buttonD;
    [SerializeField] private bool buttonSPACE;

    // Slot indices stay fixed for the HUD and touch controls. None marks an empty slot.
    private readonly KeyCode[] slots = new KeyCode[Capacity];
    public event Action SlotsChanged;
    private AudioSource audioSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        audioSource = GetComponent<AudioSource>();

        // Invalid legacy rooms keep the first two keys previously visible on the HUD.
        if (buttonW) AddStartingKey(KeyCode.W);
        if (buttonA) AddStartingKey(KeyCode.A);
        if (buttonS) AddStartingKey(KeyCode.S);
        if (buttonD) AddStartingKey(KeyCode.D);
        if (buttonSPACE) AddStartingKey(KeyCode.Space);
    }

    private void AddStartingKey(KeyCode key)
    {
        if (!TryFillSlot(key))
            Debug.LogWarning($"{gameObject.scene.name}/{name}: select at most {Capacity} starting keys. Ignoring {key}.", this);
    }

    public KeyCode GetKeyInSlot(int index) => slots[index];

    public bool IsButtonActive(KeyCode key) => key != KeyCode.None && Array.IndexOf(slots, key) >= 0;

    private bool TryFillSlot(KeyCode key)
    {
        int index = Array.IndexOf(slots, KeyCode.None);
        if (index < 0 || IsButtonActive(key)) return false;
        slots[index] = key;
        return true;
    }

    public bool TryEquip(KeyCode key)
    {
        if (key != KeyCode.W && key != KeyCode.A && key != KeyCode.S &&
            key != KeyCode.D && key != KeyCode.Space) return false;
        if (!TryFillSlot(key)) return false;

        SlotsChanged?.Invoke();
        if (audioSource != null) audioSource.Play();
        return true;
    }

    public void Unequip(KeyCode key)
    {
        int index = Array.IndexOf(slots, key);
        if (index < 0 || key == KeyCode.None) return;
        slots[index] = KeyCode.None;
        SlotsChanged?.Invoke();
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
