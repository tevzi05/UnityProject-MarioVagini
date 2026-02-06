using UnityEngine;

public class GunPosition : MonoBehaviour
{
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;

    void Start()
    {
        // Сохраняем оригинальную локальную позицию относительно PlayerVisual
        originalLocalPosition = transform.localPosition;
        originalLocalRotation = transform.localRotation;
    }

    void LateUpdate()
    {
        // Всегда сохраняем оригинальную позицию, игнорируя анимации
        transform.localPosition = originalLocalPosition;
        transform.localRotation = originalLocalRotation;
    }
}
