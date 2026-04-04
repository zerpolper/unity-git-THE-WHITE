using UnityEngine;

public class AngleRotation : MonoBehaviour
{
    [Header("旋转控制")]
    [Tooltip("正值顺时针旋转，负值逆时针旋转")]
    [Range(-180, 180)]
    public float targetAngle = 0f;  // 目标旋转角度（度）

    [Header("旋转设置")]
    public Vector3 rotationAxis = Vector3.up;  // 旋转轴
    public float rotationSpeed = 720f;  // 旋转速度（度/秒）

    private float currentAngle = 0f;  // 当前旋转角度
    private float previousAngle = 0f;  // 上一次的角度值

    void Start()
    {
        previousAngle = targetAngle;
    }

    void Update()
    {
        // 检测角度是否改变
        if (targetAngle != previousAngle)
        {
            // 计算需要旋转的角度差
            float angleDifference = targetAngle - previousAngle;

            // 根据速度旋转
            float step = rotationSpeed * Time.deltaTime;

            if (Mathf.Abs(angleDifference) <= step)
            {
                // 直接设置到目标角度
                currentAngle += angleDifference;
                ApplyRotation(currentAngle);
                previousAngle = targetAngle;
            }
            else
            {
                // 逐步旋转
                float direction = Mathf.Sign(angleDifference);
                currentAngle += step * direction;
                ApplyRotation(currentAngle);
                previousAngle = currentAngle;
            }
        }
    }

    void ApplyRotation(float angle)
    {
        // 应用旋转
        Quaternion targetRotation = Quaternion.AngleAxis(angle, rotationAxis);
        transform.rotation = targetRotation;
    }
}
