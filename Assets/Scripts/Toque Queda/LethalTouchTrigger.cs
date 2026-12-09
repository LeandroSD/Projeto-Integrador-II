using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class LethalTouchTrigger : MonoBehaviour
{
    [SerializeField] private bool _useTrigger = true;

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = _useTrigger;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!_useTrigger) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
            player.Die();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (_useTrigger) return;

        PlayerController player = collision.collider.GetComponentInParent<PlayerController>();
        if (player != null)
            player.Die();
    }
}