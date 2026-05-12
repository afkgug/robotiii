using UnityEngine;

public class FourWheelCarWithBlade : MonoBehaviour
{
    [Header("Визуальные модели колёс")]
    [SerializeField] private Transform _transformFL;
    [SerializeField] private Transform _transformFR;
    [SerializeField] private Transform _transformBL;
    [SerializeField] private Transform _transformBR;

    [Header("Физические коллайдеры колёс")]
    [SerializeField] private WheelCollider _colliderFL;
    [SerializeField] private WheelCollider _colliderFR;
    [SerializeField] private WheelCollider _colliderBL;
    [SerializeField] private WheelCollider _colliderBR;

    [Header("Настройки управления")]
    [SerializeField] private float _motorForce = -5000f;
    [SerializeField] private float _maxSteerAngle = 30f;
    [SerializeField] private float _brakeForce = 3000f;

    [Header("Лопасть-пила (вертикальное вращение)")]
    [SerializeField] private Transform _bladeTransform;
    [SerializeField] private float _bladeRotationSpeed = 720f;
    [SerializeField] private Vector3 _bladeRotationAxis = Vector3.right; // вертикальное вращение

    private void FixedUpdate()
    {
        // Получаем ввод пользователя (WASD / стрелки)
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");

        // Управление двигателем (все колёса или только передние – оставлено как в оригинале)
        _colliderFL.motorTorque = vertical * _motorForce;
        _colliderFR.motorTorque = vertical * _motorForce;
        // При желании можно добавить задним колёсам:
        // _colliderBL.motorTorque = vertical * _motorForce;
        // _colliderBR.motorTorque = vertical * _motorForce;

        // Управление поворотом (только передние колёса)
        _colliderFL.steerAngle = _maxSteerAngle * horizontal;
        _colliderFR.steerAngle = _maxSteerAngle * horizontal;

        // Управление тормозом (пробел)
        if (Input.GetKey(KeyCode.Space))
        {
            float brake = _brakeForce;
            _colliderFL.brakeTorque = brake;
            _colliderFR.brakeTorque = brake;
            _colliderBL.brakeTorque = brake;
            _colliderBR.brakeTorque = brake;
        }
        else
        {
            _colliderFL.brakeTorque = 0f;
            _colliderFR.brakeTorque = 0f;
            _colliderBL.brakeTorque = 0f;
            _colliderBR.brakeTorque = 0f;
        }

        // Синхронизация визуальных колёс с физическими
        UpdateWheelVisual(_colliderFL, _transformFL);
        UpdateWheelVisual(_colliderFR, _transformFR);
        UpdateWheelVisual(_colliderBL, _transformBL);
        UpdateWheelVisual(_colliderBR, _transformBR);
    }

    private void Update()
    {
        // Вращение пилы в вертикальной плоскости (постоянно)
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
        visual.rotation = rotation; // можно добавить дополнительный поворот, если нужно
    }
}