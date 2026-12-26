using System.Collections.Generic;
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

    private readonly HashSet<KeyCode> activeKeys = new();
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
        if (activeKeys.Count < Capacity)
            activeKeys.Add(key);
        else
            Debug.LogWarning($"{gameObject.scene.name}/{name}: select at most {Capacity} starting keys. Ignoring {key}.", this);
    }

    public bool IsButtonActive(KeyCode key) => activeKeys.Contains(key);

    public bool TryEquip(KeyCode key)
    {
        if (activeKeys.Count >= Capacity) return false;
        if (key != KeyCode.W && key != KeyCode.A && key != KeyCode.S &&
            key != KeyCode.D && key != KeyCode.Space) return false;
        if (!activeKeys.Add(key)) return false;

        if (audioSource != null) audioSource.Play();
        return true;
    }

    public void Unequip(KeyCode key) => activeKeys.Remove(key);

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }
}
