using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public sealed class ArcadeCarController : MonoBehaviour
{
    [SerializeField] private float acceleration = 30f;
    [SerializeField] private float reverseAcceleration = 14f;
    [SerializeField] private float maximumForwardSpeed = 46f;
    [SerializeField] private float maximumReverseSpeed = 12f;
    [SerializeField] private float steeringRate = 105f;
    [SerializeField] private float lateralGrip = 6f;
    [SerializeField] private float handbrakeGrip = 1.5f;
    [SerializeField] private float boostMultiplier = 1.65f;
    [SerializeField] private float boostCapacity = 5f;
    [SerializeField] private float boostBurnRate = 1f;
    [SerializeField] private float boostRechargeRate = 0.3f;

    private Rigidbody body;
    private float steering;
    private float throttle;
    private float boost;
    private bool handbrake;
    private bool boostHeld;

    public float SpeedKph => body == null ? 0f : body.velocity.magnitude * 3.6f;
    public float BoostNormalized => boostCapacity <= 0f ? 0f : boost / boostCapacity;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.centerOfMass = new Vector3(0f, -0.3f, 0f);
        body.angularDrag = 2f;
        body.constraints = RigidbodyConstraints.FreezeRotationX |
                           RigidbodyConstraints.FreezeRotationZ;
        boost = boostCapacity;
    }

    private void Update()
    {
        steering = Mathf.Clamp(
            Input.GetAxisRaw("Horizontal") +
            (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) ? 1f : 0f) -
            (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) ? 1f : 0f),
            -1f,
            1f);

        throttle = Mathf.Clamp(
            Input.GetAxisRaw("Vertical") +
            (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W) ? 1f : 0f) -
            (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S) ? 1f : 0f),
            -1f,
            1f);

        if (Input.GetKey(KeyCode.JoystickButton0) || Input.GetButton("Fire1"))
        {
            throttle = Mathf.Max(throttle, 1f);
        }

        handbrake = Input.GetKey(KeyCode.Space) ||
                    Input.GetKey(KeyCode.JoystickButton4) ||
                    Input.GetKey(KeyCode.JoystickButton5);
        boostHeld = Input.GetKey(KeyCode.LeftShift) ||
                    Input.GetKey(KeyCode.JoystickButton1) ||
                    Input.GetButton("Fire2");
    }

    private void FixedUpdate()
    {
        float forwardSpeed = Vector3.Dot(body.velocity, transform.forward);
        bool boosting = boostHeld && throttle > 0f && boost > 0f;
        float engineForce = throttle >= 0f ? acceleration : reverseAcceleration;

        if (boosting)
        {
            engineForce *= boostMultiplier;
            boost = Mathf.Max(0f, boost - boostBurnRate * Time.fixedDeltaTime);
        }
        else
        {
            boost = Mathf.Min(
                boostCapacity,
                boost + boostRechargeRate * Time.fixedDeltaTime);
        }

        if ((throttle > 0f && forwardSpeed < maximumForwardSpeed) ||
            (throttle < 0f && forwardSpeed > -maximumReverseSpeed))
        {
            body.AddForce(
                transform.forward * (throttle * engineForce),
                ForceMode.Acceleration);
        }

        float speedFactor = Mathf.Clamp01(Mathf.Abs(forwardSpeed) / 5f);
        float reverseDirection = forwardSpeed < -0.5f ? -1f : 1f;
        float yaw = steering * steeringRate * Mathf.Lerp(0.25f, 1f, speedFactor) *
                    reverseDirection * Time.fixedDeltaTime;
        body.MoveRotation(body.rotation * Quaternion.Euler(0f, yaw, 0f));

        Vector3 lateralVelocity = Vector3.Project(body.velocity, transform.right);
        float grip = handbrake ? handbrakeGrip : lateralGrip;
        body.AddForce(-lateralVelocity * grip, ForceMode.Acceleration);

        if (forwardSpeed > 0f)
        {
            body.AddForce(
                -transform.up * (forwardSpeed * forwardSpeed * 0.025f),
                ForceMode.Acceleration);
        }
    }
}
