using UnityEngine;

public sealed class PrototypeRival : MonoBehaviour
{
    [SerializeField] private float turnSpeed = 220f;

    private Vector3 startPosition;
    private Vector3[] route;
    private int targetIndex;
    private float speed;
    private bool racing;

    public void Initialize(Vector3 startingPosition, Vector3[] routeWaypoints)
    {
        startPosition = startingPosition;
        route = routeWaypoints;
        transform.position = startPosition;
    }

    public void StartRacing(float metersPerSecond)
    {
        if (route == null || route.Length == 0)
        {
            Debug.LogError("Rival route has no waypoints.");
            return;
        }

        transform.position = startPosition;
        targetIndex = 0;
        speed = Mathf.Max(1f, metersPerSecond);
        racing = true;
    }

    public void SetRacing(bool isRacing)
    {
        racing = isRacing;
    }

    private void Update()
    {
        if (!racing || route == null || route.Length == 0)
        {
            return;
        }

        Vector3 target = route[targetIndex];
        Vector3 direction = target - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.01f)
        {
            Quaternion desiredRotation = Quaternion.LookRotation(direction, Vector3.up);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                desiredRotation,
                turnSpeed * Time.deltaTime);
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            target,
            speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.25f)
        {
            targetIndex = (targetIndex + 1) % route.Length;
        }
    }
}
