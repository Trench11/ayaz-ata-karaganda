using UnityEngine;

// Камера от третьего лица: держится сзади и чуть выше саней, следует плавно.
public class FollowCamera : MonoBehaviour
{
    public Transform target;                         // сани
    public Vector3 offset = new Vector3(0f, 3f, -9f); // смещение в осях саней
    public float lookAhead = 6f;                     // смотрим в точку перед санями
    public float positionSmooth = 6f;
    public float rotationSmooth = 8f;

    void LateUpdate()
    {
        if (target == null) return;

        // Берём только направление по горизонту, чтобы камеру не мотало при наклоне носа.
        Quaternion flat = Quaternion.Euler(0f, target.eulerAngles.y, 0f);
        Vector3 wantedPos = target.position + flat * offset;
        transform.position = Vector3.Lerp(transform.position, wantedPos, positionSmooth * Time.deltaTime);

        Vector3 lookPoint = target.position + target.forward * lookAhead;
        Quaternion wantedRot = Quaternion.LookRotation(lookPoint - transform.position, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, wantedRot, rotationSmooth * Time.deltaTime);
    }
}
