using UnityEngine;

public class PipeComponent : MonoBehaviour
{
    [Tooltip("Root of the destination pipe. Leave empty only on an arrival-only pipe.")]
    [SerializeField] private Transform LinkedPipe;
    [Tooltip("Where Pipop lands when entering this pipe from another pipe.")]
    [SerializeField] private Transform arrivalPoint;
    [SerializeField] private bool arrivalOnly;

    private void Start()
    {
        if (arrivalOnly && LinkedPipe != null)
            Debug.LogWarning($"{name}: arrival-only pipe ignores its outgoing link.", this);
        if (!arrivalOnly && !TryGetArrival(out _))
            Debug.LogError($"{gameObject.scene.name}/{name}: link a different pipe with an arrival point or mark this pipe Arrival Only.", this);
    }

    public bool TryGetArrival(out Vector3 position)
    {
        position = default;
        if (arrivalOnly || LinkedPipe == null || !LinkedPipe.TryGetComponent(out PipeComponent destination) ||
            destination == this || !destination.isActiveAndEnabled || destination.arrivalPoint == null ||
            !destination.arrivalPoint.IsChildOf(destination.transform)) return false;

        position = destination.arrivalPoint.position;
        return true;
    }
}
