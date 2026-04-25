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

    //[Header("墙体透明设置")]
    //[SerializeField] private float transparencyAlpha = 0.3f;  // 墙体透明度
    [SerializeField] private float checkRadius = 3f;          // 检测半径
    //[SerializeField] private LayerMask wallLayer;             // 墙体图层
    //[SerializeField] private string wallTag = "wall";         // 墙体标签
    //[SerializeField] private float fadeSpeed = 5f;            // 透明度变化速度
    //[SerializeField] private float checkInterval = 0.2f;      // 检测间隔

    // 私有变量
    private float currentFOV;
    private float targetFOV;
    private float zoomVelocity;
    private float rotationX = 0f;
    private float rotationY = 30f;      // 默认30度俯角
    private Vector3 currentVelocity;
    private Transform currentFurniture;
    private Vector3 defaultCenterPosition;

    // 透明墙体管理
    //private Dictionary<GameObject, MaterialPropertyBlock> transparentWalls =
    //    new Dictionary<GameObject, MaterialPropertyBlock>();
    //private Dictionary<GameObject, Color> originalColors =
    //    new Dictionary<GameObject, Color>();

    // 检测计时器
    //private float lastCheckTime = 0f;

    void Start()
    {
        GameObject mouseControl = GameObject.Find("MouseControl");
        _mouseClick = mouseControl.GetComponent<MouseClick>();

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
        //arcRotate = _mouseClick.cameraTargetObjrct;
        //TargetObject();
        if (!_mouseClick.selectMoveCameraLock && !_arcMover.isOnDrag)
        {
            HandleMouseRotation();
        }
        HandleKeyboardMovement();
        HandleZoom();
        //HandleWallTransparency();
        UpdateCameraPosition();
    }

    //private void TargetObject()
    //{
    //    _arcMover = arcRotate.GetComponent<UIArcMover>();//获取旋转UI的代码
    //}
    // 检测鼠标是否点击UI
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

    /// <summary>
    /// 处理墙体透明度（带间隔检测，优化性能）
    /// </summary>
    //private void HandleWallTransparency()
    //{
    //    // 控制检测频率
    //    if (Time.time - lastCheckTime < checkInterval)
    //        return;

    //    lastCheckTime = Time.time;

    //    // 检测摄像机周围的墙体
    //    Collider[] hitColliders = Physics.OverlapSphere(transform.position, checkRadius, wallLayer);

    //    HashSet<GameObject> currentWalls = new HashSet<GameObject>();

    //    foreach (var hit in hitColliders)
    //    {
    //        if (hit.CompareTag(wallTag))
    //        {
    //            GameObject wall = hit.gameObject;
    //            currentWalls.Add(wall);

    //            if (!transparentWalls.ContainsKey(wall))
    //            {
    //                SetWallTransparent(wall);
    //            }
    //        }
    //    }

    //    // 恢复不在检测范围内的墙体
    //    List<GameObject> toRestore = new List<GameObject>();
    //    foreach (var wall in transparentWalls.Keys)
    //    {
    //        if (!currentWalls.Contains(wall) && wall != null)
    //        {
    //            toRestore.Add(wall);
    //        }
    //    }

    //    foreach (var wall in toRestore)
    //    {
    //        RestoreWallOpacity(wall);
    //    }
    //}

    /// <summary>
    /// 设置墙体透明
    /// </summary>
    //private void SetWallTransparent(GameObject wall)
    //{
    //    Renderer renderer = wall.GetComponent<Renderer>();
    //    if (renderer == null) return;

    //    // 保存原始颜色
    //    if (!originalColors.ContainsKey(wall))
    //    {
    //        originalColors[wall] = renderer.material.color;
    //    }

    //    // 设置透明
    //    MaterialPropertyBlock block = new MaterialPropertyBlock();
    //    renderer.GetPropertyBlock(block);

    //    Color transparentColor = originalColors[wall];
    //    transparentColor.a = transparencyAlpha;
    //    block.SetColor("_Color", transparentColor);

    //    renderer.SetPropertyBlock(block);
    //    transparentWalls[wall] = block;

    //    // 设置渲染模式
    //    SetMaterialMode(renderer.material, true);
    //}

    /// <summary>
    /// 恢复墙体不透明
    /// </summary>
    //private void RestoreWallOpacity(GameObject wall)
    //{
    //    Renderer renderer = wall.GetComponent<Renderer>();
    //    if (renderer == null || !originalColors.ContainsKey(wall)) return;

    //    // 恢复原始颜色
    //    MaterialPropertyBlock block = new MaterialPropertyBlock();
    //    renderer.GetPropertyBlock(block);
    //    block.SetColor("_Color", originalColors[wall]);
    //    renderer.SetPropertyBlock(block);

    //    transparentWalls.Remove(wall);
    //    originalColors.Remove(wall);

    //    // 恢复渲染模式
    //    SetMaterialMode(renderer.material, false);
    //}

    /// <summary>
    /// 设置材质渲染模式
    /// </summary>
    //private void SetMaterialMode(Material material, bool transparent)
    //{
    //    if (transparent)
    //    {
    //        material.SetFloat("_Mode", 3);
    //        material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
    //        material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
    //        material.SetInt("_ZWrite", 0);
    //        material.DisableKeyword("_ALPHATEST_ON");
    //        material.EnableKeyword("_ALPHABLEND_ON");
    //        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
    //        material.renderQueue = 3000;
    //    }
    //    else
    //    {
    //        material.SetFloat("_Mode", 0);
    //        material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.One);
    //        material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.Zero);
    //        material.SetInt("_ZWrite", 1);
    //        material.DisableKeyword("_ALPHATEST_ON");
    //        material.DisableKeyword("_ALPHABLEND_ON");
    //        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
    //        material.renderQueue = -1;
    //    }
    //}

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