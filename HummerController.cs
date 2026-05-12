using UnityEngine;

public class HammerController : MonoBehaviour
{
    [SerializeField] private Transform hammerPivot;   // Ссылка на HammerPivot
    [SerializeField] private float swingSpeed = 300f; // Градусов в секунду
    [SerializeField] private float swingAngle = 90f;  // Угол замаха (вниз)
    [SerializeField] private KeyCode attackKey = KeyCode.E; // Клавиша атаки

    private bool _isAttacking = false;
    private bool _isReturning = false;
    private float _currentAngle = 0f;      // Текущий угол (0 = исходное положение)
    private float _targetAngle = 0f;

    private void Update()
    {
        if (Input.GetKeyDown(attackKey) && !_isAttacking && !_isReturning)
        {
            StartAttack();
        }

        if (_isAttacking || _isReturning)
        {
            RotatePivot();
        }
    }

    private void StartAttack()
    {
        _isAttacking = true;
        _targetAngle = -swingAngle; // Отрицательный угол = замах вниз
    }

    private void RotatePivot()
    {
        float step = swingSpeed * Time.deltaTime;
        _currentAngle = Mathf.MoveTowards(_currentAngle, _targetAngle, step);

        // Применяем вращение вокруг локальной оси X (можно поменять на Y или Z)
        hammerPivot.localRotation = Quaternion.Euler(_currentAngle, 0f, 0f);

        // Когда достигли цели, переключаемся на возврат
        if (_isAttacking && Mathf.Approximately(_currentAngle, _targetAngle))
        {
            _isAttacking = false;
            _isReturning = true;
            _targetAngle = 0f;
        }
        else if (_isReturning && Mathf.Approximately(_currentAngle, _targetAngle))
        {
            _isReturning = false;
            _currentAngle = 0f;
        }
    }
}