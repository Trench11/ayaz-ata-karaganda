using UnityEngine;
using UnityEngine.InputSystem;

// Полёт саней: летят вперёд сами, мышь и A/D поворачивают, W/S меняют скорость.
public class SleighController : MonoBehaviour
{
    [Header("Скорость")]
    public float minSpeed = 8f;
    public float maxSpeed = 30f;
    public float acceleration = 12f;

    [Header("Поворот")]
    public float mouseSensitivity = 0.12f; // градусов на пиксель движения мыши
    public float keyTurnSpeed = 70f;       // градусов в секунду на A/D
    public float maxPitch = 40f;           // насколько можно задрать или опустить нос

    [Header("Высота")]
    public float minHeight = 3f;
    public float maxHeight = 120f;

    [Header("Наклон корпуса")]
    public Transform model;      // визуальная часть саней, дочерний объект
    public float maxRoll = 30f;
    public float rollSmooth = 5f;

    float speed;
    float yaw;
    float pitch;
    float roll;

    void Start()
    {
        speed = (minSpeed + maxSpeed) * 0.5f;
        yaw = transform.eulerAngles.y;
    }

    void Update()
    {
        var keyboard = Keyboard.current;
        var mouse = Mouse.current;
        if (keyboard == null || mouse == null) return;

        // В браузере курсор можно захватить только после клика по игре.
        if (mouse.leftButton.wasPressedThisFrame && Cursor.lockState != CursorLockMode.Locked)
            Cursor.lockState = CursorLockMode.Locked;
        if (keyboard.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;

        // Поворот: мышь работает только при захваченном курсоре, A/D всегда.
        float turn = 0f;
        if (keyboard.aKey.isPressed) turn -= 1f;
        if (keyboard.dKey.isPressed) turn += 1f;
        float yawDelta = turn * keyTurnSpeed * Time.deltaTime;

        if (Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 look = mouse.delta.ReadValue();
            yawDelta += look.x * mouseSensitivity;
            pitch -= look.y * mouseSensitivity;
        }

        yaw += yawDelta;
        pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);

        // Скорость: W разгоняет, S тормозит, но сани никогда не останавливаются.
        float throttle = 0f;
        if (keyboard.wKey.isPressed) throttle += 1f;
        if (keyboard.sKey.isPressed) throttle -= 1f;
        speed = Mathf.Clamp(speed + throttle * acceleration * Time.deltaTime, minSpeed, maxSpeed);

        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
        transform.position += transform.forward * speed * Time.deltaTime;

        // Не даём уйти под землю или слишком высоко и выравниваем нос у границы.
        Vector3 pos = transform.position;
        if (pos.y < minHeight) { pos.y = minHeight; pitch = Mathf.Min(pitch, 0f); }
        if (pos.y > maxHeight) { pos.y = maxHeight; pitch = Mathf.Max(pitch, 0f); }
        transform.position = pos;

        // Корпус кренится в сторону поворота и сам возвращается в ровное положение.
        if (model != null && Time.deltaTime > 0f)
        {
            float turnRate = yawDelta / Time.deltaTime; // градусов в секунду
            float targetRoll = Mathf.Clamp(-turnRate * 0.4f, -maxRoll, maxRoll);
            roll = Mathf.Lerp(roll, targetRoll, rollSmooth * Time.deltaTime);
            model.localRotation = Quaternion.Euler(0f, 0f, roll);
        }
    }

    public float Speed => speed;
}
