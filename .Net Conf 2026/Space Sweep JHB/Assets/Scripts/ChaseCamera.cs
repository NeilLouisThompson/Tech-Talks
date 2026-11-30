using UnityEngine;

public class ChaseCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float cameraDistance = 6f;
    [SerializeField] private float cameraHeight = 3.5f;
    [SerializeField] private float cameraFollowSpeed = 5f;
    [SerializeField] private float cameraTurnSpeed = 5f;

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.position - target.forward * cameraDistance;
        desiredPosition.y = target.position.y + cameraHeight;
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            1f - Mathf.Exp(-cameraFollowSpeed * Time.deltaTime));

        Quaternion desiredRotation = Quaternion.LookRotation(
            target.position + target.forward * 2f - transform.position,
            Vector3.up);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            1f - Mathf.Exp(-cameraTurnSpeed * Time.deltaTime));
    }
}
