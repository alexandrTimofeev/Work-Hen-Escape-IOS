using System.Collections;
using UnityEngine;

public class ContinuousRotationRigidbody : MonoBehaviour
{
    [Header("Оси вращения (градусы в секунду)")]
    public float rotationSpeed = 90; // Например, вращение по Y со скоростью 90°/сек\

    Rigidbody2D rigidbody2D;

    private void Awake()
    {
        rigidbody2D = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        if (GamePause.IsPause)
            return;

        rigidbody2D.angularVelocity = rotationSpeed;
    }
}