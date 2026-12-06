using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class ChaseStartTrigger : MonoBehaviour
{
    [SerializeField] private ChaseSequenceManager _sequenceManager;
    private bool _started;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_started) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        _started = true;
        _sequenceManager?.BeginChase();
    }

    public void ResetTrigger()
    {
        _started = false;
    }
}
