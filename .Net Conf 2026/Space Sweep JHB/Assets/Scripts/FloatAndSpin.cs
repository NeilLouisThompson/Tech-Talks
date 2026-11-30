using UnityEngine;

public class FloatAndSpin : MonoBehaviour
{
    [SerializeField] private float floatSpeed = 1.5f;
    [SerializeField] private float floatHeight = 0.12f;

    private Vector3 basePosition;

    private void Awake()
    {
        basePosition = transform.localPosition;
    }

    private void Update()
    {
        float offset = Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.localPosition = basePosition + Vector3.up * offset;
    }
}
