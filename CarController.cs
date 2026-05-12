using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    [SerializeField] private Transform _transformFL;
    [SerializeField] private Transform _transformFR;
    [SerializeField] private Transform _transformBL;
    [SerializeField] private Transform _transformBR;

    [SerializeField] private WheelCollider _colliderFL;
    [SerializeField] private WheelCollider _colliderFR;
    [SerializeField] private WheelCollider _colliderBL;
    [SerializeField] private WheelCollider _colliderBR;

    [SerializeField] private float _force = 1000f;
    [SerializeField] private float _maxAngle = 30f;
    [SerializeField] private float _brakeForce = 3000f;

    private void FixedUpdate()
    {
        // Получаем ввод пользователя
        float vertical = Input.GetAxis("Vertical");
        float horizontal = Input.GetAxis("Horizontal");

        // Управление двигателем (только передние колеса)
        _colliderFL.motorTorque = vertical * _force;
        _colliderFR.motorTorque = vertical * _force;

        // Управление поворотом (только передние колеса)
        _colliderFL.steerAngle = _maxAngle * horizontal;
        _colliderFR.steerAngle = _maxAngle * horizontal;

        // Управление тормозом
        if (Input.GetKey(KeyCode.Space))
        {
            _colliderFL.brakeTorque = _brakeForce;
            _colliderFR.brakeTorque = _brakeForce;
            _colliderBL.brakeTorque = _brakeForce;
            _colliderBR.brakeTorque = _brakeForce;
        }
        else
        {
            _colliderFL.brakeTorque = 0f;
            _colliderFR.brakeTorque = 0f;
            _colliderBL.brakeTorque = 0f;
            _colliderBR.brakeTorque = 0f;
        }

        // Синхронизируем визуальные колеса с физическими коллайдерами
        UpdateWheelVisual(_colliderFL, _transformFL);
        UpdateWheelVisual(_colliderFR, _transformFR);
        UpdateWheelVisual(_colliderBL, _transformBL);
        UpdateWheelVisual(_colliderBR, _transformBR);
    }

    // Метод для обновления позиции и вращения визуального колеса
    private void UpdateWheelVisual(WheelCollider collider, Transform visual)
    {
        // Получаем реальную позицию и поворот от физического коллайдера
        Vector3 position;
        Quaternion rotation;
        collider.GetWorldPose(out position, out rotation);

        // Применяем к визуальному объекту
        visual.position = position;
        visual.rotation = rotation * Quaternion.Euler(0, 0, 0);

    }
}