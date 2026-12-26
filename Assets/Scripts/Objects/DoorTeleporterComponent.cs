using UnityEngine;
using UnityEngine.SceneManagement;

public sealed class BuildSceneAttribute : PropertyAttribute { }

public class DoorTeleporterComponent : MonoBehaviour
{
    [SerializeField, BuildScene] private string _sceneName;
    private bool _unlocked;

    public bool ValidateDestination()
    {
        if (!string.IsNullOrWhiteSpace(_sceneName) && Application.CanStreamedLevelBeLoaded(_sceneName))
            return true;

        Debug.LogError($"{gameObject.scene.name}/{name}: set an enabled Build Settings destination. Current value: '{_sceneName}'.", this);
        return false;
    }

    public void Unlock() => _unlocked = true;

    private void OnTriggerEnter2D(Collider2D other) => TryExit(other);

    // The player may already overlap the exit when the opening animation finishes.
    private void OnTriggerStay2D(Collider2D other) => TryExit(other);

    private void TryExit(Collider2D other)
    {
        if (!_unlocked || !isActiveAndEnabled || !other.CompareTag("Player")) return;
        _unlocked = false;
        SceneManager.LoadScene(_sceneName);
    }
}
