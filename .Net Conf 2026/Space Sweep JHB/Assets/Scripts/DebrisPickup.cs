using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DebrisPickup : MonoBehaviour
{
    [SerializeField] private MissionState missionState;

    private bool collected;

    private void Awake()
    {
        Collider pickupCollider = GetComponent<Collider>();
        pickupCollider.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (collected || missionState == null)
        {
            return;
        }

        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player == null)
        {
            return;
        }

        collected = true;
        missionState.CollectDebris();
        gameObject.SetActive(false);
    }
}
