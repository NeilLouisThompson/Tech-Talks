using UnityEngine;

public class DebrisSpin : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 35f;
    [SerializeField] private float bobSpeed = 1.2f;
    [SerializeField] private float bobHeight = 0.08f;

    private Vector3 basePosition;
    private float phaseOffset;

    private void Awake()
    {
        basePosition = transform.localPosition;
        phaseOffset = Random.Range(0f, Mathf.PI * 2f);
    }

    private void Update()
    {
        transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
        float offset = Mathf.Sin(Time.time * bobSpeed + phaseOffset) * bobHeight;
        transform.localPosition = basePosition + Vector3.up * offset;
    }
}
