using UnityEngine;

public class PlatformShakeVisual : MonoBehaviour
{
    [Header("——— 振り子設定 ———")]
    public Vector2 circleCenter = Vector2.zero;    // 支点
    public float shakeSpeed = 8f;
    public float shakeDecay = 0.94f;
    public float maxAngleDegree = 30f;
    public float angleOffsetDegree = 0f;           // 初期オフセット
    public float initialShakeMagnitude = 2f;       // 最初の揺れ強さ

    public float angle;               // 現在角度(rad)
    private float angularVelocity;     // 現在の角速度
    private float baseRadius;
    private float angleOffsetRad;
    private Vector3 initialPosition;

    void Start()
    {
        angleOffsetRad = angleOffsetDegree * Mathf.Deg2Rad;
        initialPosition = transform.position;

        Vector2 toPlat = (Vector2)transform.position - circleCenter;
        baseRadius = toPlat.magnitude;
        float baseAngle = Mathf.Atan2(toPlat.y, toPlat.x);
        angle = baseAngle - angleOffsetRad;

        // 最初に揺れを加える
        AddShake(initialShakeMagnitude, 1f);
        GlobalEventManager.Instance.OnShakeLight += AddShake;
    }

    void Update()
    {
        float dt = Time.deltaTime;

        // ——— 角運動（単振動モデル） ———
        float k = shakeSpeed;
        float d = 2f * (1f - shakeDecay);
        float angularAccel = -k * angle - d * angularVelocity;
        angularVelocity += angularAccel * dt;
        angle += angularVelocity * dt;

        float maxA = maxAngleDegree * Mathf.Deg2Rad;
        if (angle > maxA) { angle = maxA; angularVelocity *= -0.5f; }
        if (angle < -maxA) { angle = -maxA; angularVelocity *= -0.5f; }

        // ——— 目標位置を算出 ———
        Vector2 targetPos = circleCenter + new Vector2(
            baseRadius * Mathf.Cos(angle + angleOffsetRad),
            baseRadius * Mathf.Sin(angle + angleOffsetRad)
        );

        // ——— transformに変換 ———
        Vector2 velocity = (targetPos - (Vector2)transform.position) / dt;
        transform.position = targetPos;
    }

    public void AddShake(float magnitude, float direction)
    {
        float mag = Mathf.Abs(magnitude);
        float sign = Mathf.Sign(direction);
        angularVelocity += mag * sign;
        float maxAngVel = 5f;
        angularVelocity = Mathf.Clamp(angularVelocity, -maxAngVel, maxAngVel);
    }
}
