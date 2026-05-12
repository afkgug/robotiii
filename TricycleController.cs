using UnityEngine;

public class TricycleController : MonoBehaviour
{
    [Header("Визуальные модели колёс")]
    [SerializeField] private Transform _visualWheelFront;
    [SerializeField] private Transform _visualWheelRearLeft;
    [SerializeField] private Transform _visualWheelRearRight;

    [Header("Физические коллайдеры")]
    [SerializeField] private WheelCollider _colliderFront;
    [SerializeField] private WheelCollider _colliderRearLeft;
    [SerializeField] private WheelCollider _colliderRearRight;

    [Header("Лопасть-пила")]
    [SerializeField] private Transform _bladeTransform;      
    [SerializeField] private float _bladeRotationSpeed = 720f;   
    [SerializeField] private Vector3 _bladeRotationAxis = Vector3.up;

    [Header("Настройки управления")]
    [SerializeField] private float _motorForce = 1000f;
    [SerializeField] private float _maxSteerAngle = 30f;
    [SerializeField] private float _brakeForce = 3000f;

    [Header("Клавиши управления (IJKL)")]
    [SerializeField] private KeyCode keyForward = KeyCode.I;
    [SerializeField] private KeyCode keyBackward = KeyCode.K;
    [SerializeField] private KeyCode keyLeft = KeyCode.J;
    [SerializeField] private KeyCode keyRight = KeyCode.L;
    [SerializeField] private KeyCode keyBrake = KeyCode.Space;

    private void FixedUpdate()
    {
        bool isForward = Input.GetKey(keyForward);
        bool isBackward = Input.GetKey(keyBackward);
        bool isLeft = Input.GetKey(keyLeft);
        bool isRight = Input.GetKey(keyRight);
        bool isBraking = Input.GetKey(keyBrake);

        float motorInput = 0f;
        if (isForward) motorInput = 1f;
        else if (isBackward) motorInput = -1f;

        _colliderRearLeft.motorTorque = motorInput * _motorForce;
        _colliderRearRight.motorTorque = motorInput * _motorForce;

        float steerInput = 0f;
        if (isLeft) steerInput = -1f;  // -1 = влево
        else if (isRight) steerInput = 1f;  // +1 = вправо

        _colliderFront.steerAngle = steerInput * _maxSteerAngle;

        float brake = isBraking ? _brakeForce : 0f;
        _colliderFront.brakeTorque = brake;
        _colliderRearLeft.brakeTorque = brake;
        _colliderRearRight.brakeTorque = brake;

        
        UpdateWheelVisual(_colliderFront, _visualWheelFront);
        UpdateWheelVisual(_colliderRearLeft, _visualWheelRearLeft);
        UpdateWheelVisual(_colliderRearRight, _visualWheelRearRight);
    }


    private void Update()
    {
        if (_bladeTransform != null)
        {
            _bladeTransform.Rotate(_bladeRotationAxis, _bladeRotationSpeed * Time.deltaTime, Space.Self);
        }
    }
    /// <summary>
    /// Обновляет позицию и вращение визуальной модели колеса
    /// </summary>
    private void UpdateWheelVisual(WheelCollider collider, Transform visual)
    {
        if (visual == null) return;

        collider.GetWorldPose(out Vector3 position, out Quaternion rotation);
        visual.position = position;
        visual.rotation = rotation * Quaternion.Euler(0, 0, 0);
    }
}