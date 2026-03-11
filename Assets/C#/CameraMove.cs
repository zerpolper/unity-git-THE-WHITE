using UnityEngine;

public class AdvancedMouseDragCamera : MonoBehaviour
{
    [Header("移动设置")]
    public float moveSpeed = 10f;
    public float fastMoveSpeed = 20f;
    public float verticalMoveSpeed = 8f;   // 上下移动速度
    public float smoothTime = 0.05f;

    [Header("旋转设置")]
    public float rotationSpeed = 3f;
    public bool invertY = false; //是否反转Y轴（上下方向），默认false
    public float maxVerticalAngle = 89f;

    [Header("鼠标控制")]
    public bool hideCursorOnDrag = true; //拖动时是否隐藏鼠标光标
    public bool enableMouseWheelZoom = true; //是否启用鼠标滚轮缩放
    public float zoomSpeed = 5f; //滚轮缩放速度
    public float minZoom = 2f;
    public float maxZoom = 20f;

    [Header("碰撞检测")]
    public bool enableCollision = true; //是否启用碰撞检测
    public float collisionRadius = 0.5f; //碰撞检测的球体半径
    public LayerMask collisionLayer; //指定哪些层会被检测碰撞，~0表示所有层

    private float rotationX = 0f;
    private float rotationY = 0f;
    private bool isDragging = false; //标记当前是否正在拖拽鼠标
    private Vector3 targetPosition;
    private Vector3 currentVelocity;
    private float currentZoom = 10f;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        rotationY = angles.y;
        rotationX = angles.x;
        targetPosition = transform.position;
        currentZoom = Vector3.Distance(transform.position, targetPosition); //计算并存储当前摄像机到目标点的距离（用于缩放）
    }

    void Update()
    {
        HandleMouseDrag();
        HandleKeyboardMovement();
        HandleMouseWheelZoom();

        // 计算最终目标位置（考虑缩放）
        Vector3 finalTargetPosition = targetPosition;
        if (enableMouseWheelZoom)
        {
            finalTargetPosition = targetPosition - transform.forward * currentZoom; //计算最终摄像机位置：目标点位置减去摄像机前方方向乘以缩放距离
        }

        // 碰撞检测
        if (enableCollision)
        {
            RaycastHit hit; //创建射线碰撞信息变量
            Vector3 direction = finalTargetPosition - targetPosition;
            float distance = direction.magnitude; //计算移动距离 
            float distant = 1.0f;
            if (direction != Vector3.zero)
            {
                if (Physics.SphereCast(targetPosition, collisionRadius, direction.normalized, out hit, distance, collisionLayer)) //发射球形射线检测碰撞
                {
                    Debug.Log("检测到wall");
                    finalTargetPosition = targetPosition + direction.normalized * Mathf.Max(0, hit.distance - 0.1f); //如果检测到碰撞，将摄像机位置调整到碰撞点前0.1单位处
                }
            }
            else
            {
                if (Physics.SphereCast(targetPosition, collisionRadius, transform.forward, out hit, distant, collisionLayer)) //发射球形射线检测碰撞
                {
                    Debug.Log("检测到wall");
                    finalTargetPosition = targetPosition + transform.forward * Mathf.Max(0, hit.distance - 0.1f); //如果检测到碰撞，将摄像机位置调整到碰撞点前0.1单位处
                }
            }

        }

        // 平滑移动
        transform.position = Vector3.SmoothDamp(transform.position, finalTargetPosition, ref currentVelocity, smoothTime);
    }

    void HandleMouseDrag()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            if (hideCursorOnDrag)
            {
                Cursor.lockState = CursorLockMode.Locked; //指针锁定在视野中心并隐藏
                Cursor.visible = false;
            }
        }

        if (Input.GetMouseButtonUp(0))
        {
            isDragging = false;
            if (hideCursorOnDrag)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }

        if (isDragging) //拖拽时触发
        {
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;
            //获取鼠标在X轴和Y轴的移动量，乘以旋转速度

            rotationY += mouseX;

            if (invertY)
                rotationX += mouseY;
            else
                rotationX -= mouseY;
            //根据反转设置，累加或累减垂直旋转角度

            rotationX = Mathf.Clamp(rotationX, -maxVerticalAngle, maxVerticalAngle); //限制垂直旋转角度在设定范围内

            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f); //将欧拉角转换为四元数并应用到摄像机旋转
        }
    }

    void HandleKeyboardMovement()
    {
        // 平面移动 (WASD)
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // 垂直移动 (Q/E 或 空格/Ctrl)
        float upDown = 0f;
        if (Input.GetKey(KeyCode.Space))
        {
            upDown = 1f;  // 向上
        }
        if (Input.GetKey(KeyCode.LeftControl))
        {
            upDown = -1f; // 向下
        }

        // 计算移动方向
        Vector3 moveDirection = Vector3.zero;

        if (horizontal != 0 || vertical != 0)
        {
            float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? fastMoveSpeed : moveSpeed;

            // 基于摄像机朝向的平面移动
            Vector3 planeDirection = new Vector3(horizontal, 0, vertical).normalized; //创建平面移动方向向量（忽略Y轴），并归一化（使移动向量长度相等）
            planeDirection = transform.TransformDirection(planeDirection); //将方向从局部坐标系转换到世界坐标系
            planeDirection.y = 0;
            planeDirection.Normalize();

            moveDirection += planeDirection * currentSpeed;
        }

        if (upDown != 0)
        {
            moveDirection += Vector3.up * upDown * verticalMoveSpeed;
        }

        // 应用移动
        if (moveDirection != Vector3.zero)
        {
            targetPosition += moveDirection * Time.deltaTime;
        }
    }

    void HandleMouseWheelZoom()
    {
        if (!enableMouseWheelZoom) return;

        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            currentZoom -= scroll * zoomSpeed;
            currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        }
    }

    // 在Scene视图中显示碰撞检测范围
    void OnDrawGizmosSelected() //Unity编辑器函数，当物体被选中时绘制Gizmos
    {
        if (enableCollision)
        {
            Gizmos.color = Color.yellow; //设置Gizmos颜色为黄色
            Gizmos.DrawWireSphere(targetPosition, collisionRadius); //在目标位置绘制一个线框球体，半径等于碰撞检测半径
        }
    }
}