// Assets/Scripts/Car/CarController.cs
using UnityEngine;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    public WheelCollider wheelFL;
    public WheelCollider wheelFR;
    public WheelCollider wheelRL;
    public WheelCollider wheelRR;

    [Header("Wheel Meshes")]
    public Transform meshFL;
    public Transform meshFR;
    public Transform meshRL;
    public Transform meshRR;

    [Header("Engine")]
    public float motorTorque = 1500f;
    public float brakeTorque = 3000f;
    public float maxSteerAngle = 30f;
    public float maxSpeed = 180f;

    [Header("Centre of Mass")]
    public Vector3 centreOfMassOffset = new Vector3(0f, -0.5f, 0f);

    private Rigidbody _rb;
    private float _throttleInput;
    private float _steerInput;
    private float _brakeInput;

    public float SpeedKPH => _rb.linearVelocity.magnitude * 3.6f;
    public float ThrottleInput => _throttleInput;

    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _rb.centerOfMass = centreOfMassOffset;
    }

    void Update()
    {
        var kb = Keyboard.current;
        if (kb == null) return;

        _throttleInput = 0f;
        _steerInput = 0f;
        _brakeInput = 0f;

        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) _throttleInput = 1f;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) _throttleInput = -1f;
        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) _steerInput = -1f;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) _steerInput = 1f;
        if (kb.spaceKey.isPressed) _brakeInput = 1f;
    }

    void FixedUpdate()
    {
        ApplySteering();
        ApplyMotor();
        ApplyBrakes();
        UpdateWheelMeshes();
        ClampSpeed();
    }

    void ApplySteering()
    {
        float angle = _steerInput * maxSteerAngle;
        wheelFL.steerAngle = angle;
        wheelFR.steerAngle = angle;
    }

    void ApplyMotor()
    {
        float torque = _throttleInput * motorTorque;
        wheelRL.motorTorque = torque;
        wheelRR.motorTorque = torque;

        if (_brakeInput > 0f)
        {
            wheelRL.motorTorque = 0f;
            wheelRR.motorTorque = 0f;
        }
    }

    void ApplyBrakes()
    {
        float brake = _brakeInput * brakeTorque;
        float engineBrake = (_throttleInput == 0f) ? 300f : 0f;

        wheelFL.brakeTorque = brake + engineBrake;
        wheelFR.brakeTorque = brake + engineBrake;
        wheelRL.brakeTorque = brake;
        wheelRR.brakeTorque = brake;
    }

    void ClampSpeed()
    {
        if (SpeedKPH > maxSpeed)
            _rb.linearVelocity = _rb.linearVelocity.normalized * (maxSpeed / 3.6f);
    }

    void UpdateWheelMeshes()
    {
        UpdateSingleMesh(wheelFL, meshFL);
        UpdateSingleMesh(wheelFR, meshFR);
        UpdateSingleMesh(wheelRL, meshRL);
        UpdateSingleMesh(wheelRR, meshRR);
    }

    void UpdateSingleMesh(WheelCollider col, Transform mesh)
    {
        if (mesh == null) return;
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        mesh.position = pos;
        mesh.rotation = rot;
    }
}