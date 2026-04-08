using UnityEngine;

public class AngleRotation : MonoBehaviour
{
    //private UIArcMover _arcMover;

    //public GameObject arcRotate;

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
        //_arcMover = arcRotate.GetComponent<UIArcMover>();//获取旋转UI的代码
        previousAngle = targetAngle;
    }

    void Update()
    {

        currentAngle = targetAngle;
        ApplyRotation(currentAngle);
        previousAngle = targetAngle;
    }

    void ApplyRotation(float angle)
    {
        //应用旋转
       Quaternion targetRotation = Quaternion.AngleAxis(angle, rotationAxis);
        transform.rotation = targetRotation;
    }
}
