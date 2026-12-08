using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class StraightChaseZoneTrigger : MonoBehaviour
{
    [SerializeField] private StraightChaseEnemy _enemy;
    [SerializeField] private bool _triggerOnce = true;

    private bool _triggered;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_triggerOnce && _triggered) return;

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null) return;

        _triggered = true;

        if (_enemy != null)
            _enemy.ActivateChase();
    }
}