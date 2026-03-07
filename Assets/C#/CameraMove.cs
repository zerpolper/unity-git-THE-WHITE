using UnityEngine;

public class AdvancedMouseDragCamera : MonoBehaviour
{
    [Header("移动设置")]
    public float moveSpeed = 10f;
    public float fastMoveSpeed = 20f;
    public float verticalMoveSpeed = 8f;   // 上下移动速度
    public float smoothTime = 0.1f;

    [Header("旋转设置")]
    public float rotationSpeed = 3f;
    public bool invertY = false;
    public float maxVerticalAngle = 89f;

    [Header("鼠标控制")]
    public bool hideCursorOnDrag = true;
    public bool enableMouseWheelZoom = true;
    public float zoomSpeed = 5f;
    public float minZoom = 2f;
    public float maxZoom = 20f;

    [Header("碰撞检测")]
    public bool enableCollision = true;
    public float collisionRadius = 0.5f;
    public LayerMask collisionLayer = ~0;

    private float rotationX = 0f;
    private float rotationY = 0f;
    private bool isDragging = false;
    private Vector3 targetPosition;
    private Vector3 currentVelocity;
    private float currentZoom = 10f;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        rotationY = angles.y;
        rotationX = angles.x;
        targetPosition = transform.position;
        currentZoom = Vector3.Distance(transform.position, targetPosition);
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
            finalTargetPosition = targetPosition - transform.forward * currentZoom;
        }

        // 碰撞检测
        if (enableCollision)
        {
            RaycastHit hit;
            Vector3 direction = finalTargetPosition - targetPosition;
            float distance = direction.magnitude;

            if (Physics.SphereCast(targetPosition, collisionRadius, direction.normalized, out hit, distance, collisionLayer))
            {
                finalTargetPosition = targetPosition + direction.normalized * Mathf.Max(0, hit.distance - 0.1f);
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
                Cursor.lockState = CursorLockMode.Locked;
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

        if (isDragging)
        {
            float mouseX = Input.GetAxis("Mouse X") * rotationSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * rotationSpeed;

            rotationY += mouseX;

            if (invertY)
                rotationX += mouseY;
            else
                rotationX -= mouseY;

            rotationX = Mathf.Clamp(rotationX, -maxVerticalAngle, maxVerticalAngle);

            transform.rotation = Quaternion.Euler(rotationX, rotationY, 0f);
        }
    }

    void HandleKeyboardMovement()
    {
        // 平面移动 (WASD)
        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        // 垂直移动 (Q/E 或 空格/Ctrl)
        float upDown = 0f;
        if (Input.GetKey(KeyCode.Q) || Input.GetKey(KeyCode.Space))
        {
            upDown = 1f;  // 向上
        }
        if (Input.GetKey(KeyCode.E) || Input.GetKey(KeyCode.LeftControl))
        {
            upDown = -1f; // 向下
        }

        // 计算移动方向
        Vector3 moveDirection = Vector3.zero;

        if (horizontal != 0 || vertical != 0)
        {
            float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? fastMoveSpeed : moveSpeed;

            // 基于摄像机朝向的平面移动
            Vector3 planeDirection = new Vector3(horizontal, 0, vertical).normalized;
            planeDirection = transform.TransformDirection(planeDirection);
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
    void OnDrawGizmosSelected()
    {
        if (enableCollision)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(targetPosition, collisionRadius);
        }
    }
}