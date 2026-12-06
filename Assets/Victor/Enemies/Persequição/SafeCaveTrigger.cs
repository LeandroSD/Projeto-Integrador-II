using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class SafeCaveTrigger : MonoBehaviour
{
    [SerializeField] private ChaseSequenceManager _sequenceManager;
    private bool _completed;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_completed) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        _completed = true;
        _sequenceManager?.PlayerReachedSafeCave();
    }
}
