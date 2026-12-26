using System.Collections;
using UnityEngine;

public class DoorComponent : MonoBehaviour
{
    [SerializeField] private Animator _door;
    [SerializeField] private BoxCollider2D _doorCollider;
    [SerializeField] private DoorTeleporterComponent _exit;
    [SerializeField] private AudioSource _lockedSound;
    [SerializeField] private AudioSource _unlockedSound;

    private bool _opening;

    private void Awake()
    {
        if (_door == null || _doorCollider == null || _exit == null || !_exit.isActiveAndEnabled)
        {
            Debug.LogError($"{gameObject.scene.name}/{name}: assign the door animator, blocking collider and active exit.", this);
            enabled = false;
            return;
        }
        if (!_exit.ValidateDestination()) enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isActiveAndEnabled || _opening || !other.CompareTag("Player")) return;
        if (!other.TryGetComponent(out PlayerKeyComponent key) || !key._keyObtained)
        {
            if (_lockedSound != null) _lockedSound.Play();
            return;
        }

        if (_exit == null || !_exit.isActiveAndEnabled || !_exit.ValidateDestination()) return;
        _opening = true;
        _door.SetBool("isOpened", true);
        if (_unlockedSound != null) _unlockedSound.Play();
        key.DropKey();
        StartCoroutine(OpenAfterAnimation());
    }

    private IEnumerator OpenAfterAnimation()
    {
        yield return new WaitForSeconds(0.5f);
        _doorCollider.enabled = false;
        _exit.Unlock();
    }
}
