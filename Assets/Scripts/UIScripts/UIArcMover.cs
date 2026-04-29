using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIArcMover : MonoBehaviour, IDragHandler, IBeginDragHandler, IEndDragHandler
{
    private MouseClick _mouseClick;
    //private CursorGrab _cursorGrab;

    [Header("UI组件")]
    [SerializeField] private Image targetImage;
    [SerializeField] private RectTransform canvasRect;

    [Header("旋转设置")]
    [SerializeField] private float rotationSpeed = 1f;
    [SerializeField] private bool invertRotation = false; //可控反向

    [SerializeField]
    private AngleRotation _angleRotation;

    [Tooltip("约束旋转的轴，通常是Y轴（垂直轴）")]
    public Vector3 constraintAxis = Vector3.up;
    //private Quaternion initialRotation;

    [Tooltip("起始角度（度），0°为右方向")]
    public float startAngle = 180f;

    [Tooltip("结束角度（度）")]
    public float endAngle = -180f;

    private RectTransform imageRect;
    private float lastAngle;

    public bool isOnDrag = false; //禁止相机运动
    void Start()
    {
        _mouseClick = FindObjectOfType<MouseClick>();
        _mouseClick.UIGetAngle.AddListener(GetAngle);
        _mouseClick.UIDestroyAngle.AddListener(DestroyAngle);
        //_mouseClick.allowRaycastTarget.AddListener(allowRaycast);
        //_mouseClick.ProhibitedRaycastTarget.AddListener(ProhibitedRaycast);

        //_cursorGrab = FindObjectOfType<CursorGrab>();
        //_cursorGrab.ProhibitedRaycastTarget.AddListener(ProhibitedRaycast);
        if (targetImage == null)
            targetImage = GetComponent<Image>();

        if (targetImage == null)
        {
            Debug.LogError("UIArcMover: 未找到目标Image组件!");
            enabled = false;
            return;
        }

        imageRect = targetImage.GetComponent<RectTransform>();

        if (canvasRect == null)
        {
            Canvas canvas = GetComponentInParent<Canvas>();
            if (canvas != null)
                canvasRect = canvas.GetComponent<RectTransform>();
            else
            {
                Debug.LogError("UIArcMover: 未找到Canvas组件!");
                enabled = false;
            }
        }

        //targetImage.raycastTarget = true;

        //initialRotation = transform.rotation;
    }
    private void GetAngle(GameObject obj)
    {
        if (_angleRotation == null)
        {
            _angleRotation = obj.GetComponent<AngleRotation>();
            Debug.Log("获取AngleRotation组件");
        }
    }

    private void DestroyAngle()
    {
        _angleRotation = null;
    }

    //private void allowRaycast()
    //{
    //    targetImage.raycastTarget = false;
    //    Debug.Log("关掉raycastTarget");
    //}

    //private void ProhibitedRaycast()
    //{
    //    targetImage.raycastTarget = true;
    //}
    void Update()
    {
        if (!isOnDrag)
        {
            // 1. 计算指向摄像机的方向
            Vector3 directionToCamera = Camera.main.transform.position - transform.position;

            // 2. 将方向投影到垂直于约束轴的平面上
            Vector3 projectedDirection = Vector3.ProjectOnPlane(directionToCamera, constraintAxis);

            // 3. 计算旋转（让物体的前方向指向投影方向）
            if (projectedDirection != Vector3.zero)
            {
                transform.rotation = Quaternion.LookRotation(transform.forward, projectedDirection);
            }
        }
        
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isOnDrag = true;
        // 记录开始拖拽时的角度
        Vector2 mousePos = GetLocalMousePosition(eventData);
        Vector2 imageCenter = imageRect.anchoredPosition;
        Vector2 relativePos = mousePos - imageCenter;
        lastAngle = Mathf.Atan2(relativePos.y, relativePos.x) * Mathf.Rad2Deg;
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 currentMousePos = GetLocalMousePosition(eventData);
        Vector2 imageCenter = imageRect.anchoredPosition;

        // 计算当前鼠标角度
        Vector2 currentRelative = currentMousePos - imageCenter;
        float currentAngle = Mathf.Atan2(currentRelative.y, currentRelative.x) * Mathf.Rad2Deg;

        // 计算角度差（处理360度环绕）
        float angleDelta = Mathf.DeltaAngle(lastAngle, currentAngle);


        // 限制单次最大旋转角度（防止高速旋转）
        float maxDelta = 15f; // 可根据需要调整
        angleDelta = Mathf.Clamp(angleDelta, -maxDelta, maxDelta);


        // 应用旋转
        float rotationAmount = angleDelta * rotationSpeed * (invertRotation ? -1 : 1);
        imageRect.localEulerAngles += new Vector3(0, 0, rotationAmount);
        //Debug.Log("角度差："+ angleDelta);
        _angleRotation?.getAngle(angleDelta);
        //_angleRotation.getAngle(angleDelta);

        // 更新记录的角度
        lastAngle = currentAngle;

    }

    public void OnEndDrag(PointerEventData eventData)
    {
        lastAngle = 0;
        isOnDrag = false;
    }

    private Vector2 GetLocalMousePosition(PointerEventData eventData)
    {
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            eventData.position,
            eventData.pressEventCamera,
            out localPoint
        );
        return localPoint;
    }


}