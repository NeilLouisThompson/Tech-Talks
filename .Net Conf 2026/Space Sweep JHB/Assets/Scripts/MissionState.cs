using System;
using UnityEngine;

public class MissionState : MonoBehaviour
{
    [SerializeField] private int debrisRequired = 3;

    public event Action<int, int> CounterChanged;
    public event Action AllDebrisCollected;

    private int debrisCount;

    public int DebrisCount => debrisCount;

    public void CollectDebris()
    {
        if (debrisCount >= debrisRequired)
        {
            return;
        }

        debrisCount++;
        CounterChanged?.Invoke(debrisCount, debrisRequired);

        if (debrisCount == debrisRequired)
        {
            AllDebrisCollected?.Invoke();
        }
    }
}
