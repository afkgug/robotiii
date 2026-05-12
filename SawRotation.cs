using UnityEngine;

public class SawRotation : MonoBehaviour
{
    [Header("Настройки вращения")]
    [Tooltip("Скорость вращения в градусах в секунду")]
    public float rotationSpeed = 360f;

    [Tooltip("Ось вращения в локальных координатах (обычно Y или Z)")]
    public Vector3 rotationAxis = Vector3.up; // Для 2D пилы часто Vector3.forward

    void Update()
    {
        // Вращаем объект вокруг выбранной локальной оси с учётом времени кадра
        transform.Rotate(rotationAxis, rotationSpeed * Time.deltaTime);
    }
}