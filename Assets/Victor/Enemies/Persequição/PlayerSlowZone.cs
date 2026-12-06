using UnityEngine;

[RequireComponent(typeof(Collider))]
public sealed class PlayerSlowZone : MonoBehaviour
{
    [SerializeField, Range(0.05f, 1f)]
    private float _speedMultiplier = 0.55f;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
            player.SetExternalSpeedMultiplier(_speedMultiplier);
    }

    private void OnTriggerExit(Collider other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null)
            player.SetExternalSpeedMultiplier(1f);
    }
}
