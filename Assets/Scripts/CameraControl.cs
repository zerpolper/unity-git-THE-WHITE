using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

/// <summary>
/// 3D放置类游戏摄像机控制器
/// 功能：绕视角中心旋转、家具跟随旋转、方向平面移动、视野缩放、墙体透明效果
/// </summary>
public class CameraControl : MonoBehaviour
{
    private MouseClick _mouseClick;
    private UIArcMover _arcMover;
    private UIPanelController _panelController;
    public GameObject arcRotate;

    [Header("基础移动设置")]
    [SerializeField] private float moveSpeed = 10f;           // WASD移动速度
    [SerializeField] private float rotateSpeed = 3f;          // 鼠标旋转速度
    [SerializeField] private float smoothTime = 0.05f;         // 移动平滑时间

    [Header("视野缩放设置")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private float zoomSpeed = 50f;           // 滚轮缩放速度
    [SerializeField] private float minFOV = 20f;              // 最小视野（放大）
    [SerializeField] private float maxFOV = 100f;               // 最大视野（缩小）
    [SerializeField] private float zoomSmoothTime = 0.2f;     // 缩放平滑时间

    [Header("视角中心设置")]
    [SerializeField] private Transform viewCenter;            // 视角中心点
    [SerializeField] private float distanceFromCenter = 10f;  // 与中心点的距离
    [SerializeField] private LayerMask furnitureLayer;        // 家具图层

    [SerializeField] private float checkRadius = 3f;          // 检测半径

    // 私有变量
    private float currentFOV;
    private float targetFOV;
    private float zoomVelocity;
    private float rotationX = 0f;
    private float rotationY = 30f;      // 默认30度俯角
    private Vector3 currentVelocity;
    private Transform currentFurniture;
    private Vector3 defaultCenterPosition;

    void Start()
    {
        GameObject mouseControl = GameObject.Find("MouseControl");
        _mouseClick = mouseControl.GetComponent<MouseClick>();
        _panelController = mouseControl.GetComponent<UIPanelController>();

        _arcMover = arcRotate.GetComponent<UIArcMover>();//获取旋转UI的代码
        //TargetObject();
        // 初始化摄像机
        if (mainCamera == null)
            mainCamera = GetComponent<Camera>();

        // 初始化视角中心
        if (viewCenter == null)
        {
            GameObject centerObj = new GameObject("ViewCenter");
            viewCenter = centerObj.transform;
            viewCenter.position = transform.position + transform.forward * distanceFromCenter;
        }
        defaultCenterPosition = viewCenter.position;

        // 初始化视野
        currentFOV = mainCamera.fieldOfView;
        targetFOV = currentFOV;

        // 设置初始旋转
        Vector3 dirToCenter = (viewCenter.position - transform.position).normalized;
        rotationX = Mathf.Atan2(dirToCenter.x, dirToCenter.z) * Mathf.Rad2Deg; //弧度转角度
        rotationY = -(Mathf.Asin(dirToCenter.y) * Mathf.Rad2Deg);
    }

    void Update()
    {

        if (!_mouseClick.selectMoveCameraLock && !_arcMover.isOnDrag && !_panelController.startAIpanel)
        {
            HandleMouseRotation();
        }

        if (!_panelController.startAIpanel)
        {
            HandleKeyboardMovement();
            HandleZoom();
        }
        
        UpdateCameraPosition();
    }

    private bool IsPointerOverUI()
    {
        return UnityEngine.EventSystems.EventSystem.current != null &&
               UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject()
               && Input.GetMouseButton(0);
    }

    /// <summary>
    /// 处理鼠标旋转
    /// </summary>
    private void HandleMouseRotation()
    {
        if (Input.GetMouseButton(0) && !IsPointerOverUI())
        {
            float mouseX = Input.GetAxis("Mouse X") * rotateSpeed;
            float mouseY = Input.GetAxis("Mouse Y") * rotateSpeed;

            rotationX += mouseX;
            rotationY -= mouseY;
            rotationY = Mathf.Clamp(rotationY, -80f, 80f); // 限制垂直角度
        }
    }

    /// <summary>
    /// 处理键盘移动（摄像机方向的平面移动）
    /// </summary>
    private void HandleKeyboardMovement()
    {
        Vector3 moveDirection = Vector3.zero;

        // 获取摄像机的前方和右方方向（忽略Y轴，保持水平移动）
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        // 忽略Y轴分量，确保水平移动
        forward.y = 0;
        right.y = 0;

        forward.Normalize();
        right.Normalize();

        // 根据摄像机方向移动
        if (Input.GetKey(KeyCode.W))
            moveDirection += forward;
        if (Input.GetKey(KeyCode.S))
            moveDirection -= forward;
        if (Input.GetKey(KeyCode.A))
            moveDirection -= right;
        if (Input.GetKey(KeyCode.D))
            moveDirection += right;

        if (moveDirection != Vector3.zero)
        {
            moveDirection.Normalize();
            moveDirection *= moveSpeed * Time.deltaTime;

            // 移动视角中心
            viewCenter.position += moveDirection;

            // 更新默认中心位置
            if (currentFurniture == null)
            {
                defaultCenterPosition = viewCenter.position;
            }
        }
    }

    /// <summary>
    /// 处理视野缩放
    /// 上滑：视野缩小（数值变小）
    /// 下滑：视野放大（数值变大）
    /// </summary>
    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (scroll != 0)
        {
            // 上滑：scroll > 0，视野缩小（FOV减小）
            // 下滑：scroll < 0，视野放大（FOV增大）
            targetFOV -= scroll * zoomSpeed;

            // 限制在最小和最大范围内
            targetFOV = Mathf.Clamp(targetFOV, minFOV, maxFOV);

            //Debug.Log($"滚轮输入: {scroll}, 目标视野: {targetFOV}");
        }

        // 平滑调整视野
        currentFOV = Mathf.SmoothDamp(currentFOV, targetFOV, ref zoomVelocity, zoomSmoothTime);
        mainCamera.fieldOfView = currentFOV;
    }

    /// <summary>
    /// 更新摄像机位置
    /// </summary>
    private void UpdateCameraPosition()
    {
        // 计算摄像机位置
        Quaternion rotation = Quaternion.Euler(rotationY, rotationX, 0);
        Vector3 direction = rotation * Vector3.back;

        Vector3 targetPosition = viewCenter.position + direction * distanceFromCenter;

        // 平滑移动
        transform.position = Vector3.SmoothDamp(
            transform.position,
            targetPosition,
            ref currentVelocity,
            smoothTime
        );

        // 始终看向视角中心
        transform.LookAt(viewCenter.position);
    }

    // 可视化调试
    void OnDrawGizmosSelected()
    {
        if (viewCenter != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawSphere(viewCenter.position, 0.3f);
            Gizmos.DrawLine(transform.position, viewCenter.position);
        }

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, checkRadius);
    }
}