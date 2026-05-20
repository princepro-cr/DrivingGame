// Assets/Scripts/Camera/CameraFollow.cs
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;               // drag SportCar here

    [Header("Position")]
    public Vector3 offset = new Vector3(0f, 2.5f, -6f);
    public float positionSmoothTime = 0.15f;

    [Header("Look-ahead")]
    public float lookAheadDistance = 4f;   // how far ahead the camera looks
    public float rotationSmoothTime = 0.1f;

    private Vector3 _velocity;
    private CarController _car;

    void Start()
    {
        if (target != null)
            _car = target.GetComponent<CarController>();
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Desired position = behind and above the car
        Vector3 desiredPos = target.TransformPoint(offset);

        // Smooth the camera position
        transform.position = Vector3.SmoothDamp(
            transform.position,
            desiredPos,
            ref _velocity,
            positionSmoothTime
        );

        // Look slightly ahead based on speed
        float speedFactor = (_car != null) ? _car.SpeedKPH / 100f : 0f;
        Vector3 lookTarget = target.position
                           + target.forward * (lookAheadDistance * speedFactor);

        transform.LookAt(lookTarget + Vector3.up * 1.2f);
    }
}