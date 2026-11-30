using UnityEngine;
using UnityEngine.UI;

public class MissionCounterUI : MonoBehaviour
{
    [SerializeField] private MissionState missionState;
    [SerializeField] private Text counterText;

    private void OnEnable()
    {
        if (missionState != null)
        {
            missionState.CounterChanged += UpdateCounter;
            UpdateCounter(missionState.DebrisCount, 3);
        }
    }

    private void OnDisable()
    {
        if (missionState != null)
        {
            missionState.CounterChanged -= UpdateCounter;
        }
    }

    private void UpdateCounter(int count, int required)
    {
        if (counterText != null)
        {
            counterText.text = count + "/" + required;
        }
    }
}
