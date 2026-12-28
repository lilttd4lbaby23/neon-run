using UnityEngine;

public sealed class PrototypeCamera : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 followOffset = new Vector3(0f, 6f, -11f);
    [SerializeField] private float positionSmoothTime = 0.16f;
    [SerializeField] private float rotationSmoothSpeed = 8f;

    private Vector3 followVelocity;

    public void SetTarget(Transform cameraTarget)
    {
        target = cameraTarget;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        Vector3 desiredPosition = target.TransformPoint(followOffset);
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref followVelocity,
            positionSmoothTime);

        Vector3 lookPoint = target.position + target.forward * 3f + Vector3.up;
        Quaternion desiredRotation =
            Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            rotationSmoothSpeed * Time.deltaTime);
    }
}
