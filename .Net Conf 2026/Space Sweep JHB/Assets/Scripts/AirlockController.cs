using System;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class AirlockController : MonoBehaviour
{
    [SerializeField] private MissionState missionState;
    [SerializeField] private PlayerController player;
    [SerializeField] private GameObject closedAirlock;
    [SerializeField] private GameObject openAirlock;

    public event Action AirlockReached;

    private bool isOpen;
    private bool reached;

    private void Awake()
    {
        Collider trigger = GetComponent<Collider>();
        trigger.isTrigger = true;
        trigger.enabled = false;
    }

    private void OnEnable()
    {
        if (missionState != null)
        {
            missionState.AllDebrisCollected += OpenAirlock;
        }
    }

    private void OnDisable()
    {
        if (missionState != null)
        {
            missionState.AllDebrisCollected -= OpenAirlock;
        }
    }

    private void OpenAirlock()
    {
        if (isOpen)
        {
            return;
        }

        isOpen = true;
        if (closedAirlock != null)
        {
            closedAirlock.SetActive(false);
        }
        if (openAirlock != null)
        {
            openAirlock.SetActive(true);
        }
        GetComponent<Collider>().enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isOpen || reached)
        {
            return;
        }

        Rigidbody otherBody = other.attachedRigidbody;
        if (otherBody == null || player == null || otherBody != player.Rigidbody)
        {
            return;
        }

        reached = true;
        AirlockReached?.Invoke();
    }
}
