using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Slider))]
public class ArcSlider : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    [Header("弧形参数")]
    [Tooltip("圆弧中心点（世界坐标）")]
    public Transform Center;

    [Header("弧形参数")]
    [Tooltip("圆弧半径")]
    public float radius = 200f;

    [Tooltip("起始角度（度），0°为右方向")]
    public float startAngle = -90f;

    [Tooltip("结束角度（度）")]
    public float endAngle = 90f;

    [Header("旋转模式")]
    [Tooltip("滑块旋转模式")]
    public RotationMode rotationMode = RotationMode.Tangent;

    [Tooltip("旋转偏移（度）")]
    public float rotationOffset = 0f;

    [Header("组件引用")]
    [Tooltip("滑块RectTransform")]
    public RectTransform handleRect;

    [Header("调试")]
    [Tooltip("在Scene视图绘制弧形轨迹")]
    public bool drawGizmos = true;

    private Slider slider;
    private RectTransform containerRect;
    private Vector2 arcCenter;


    public enum RotationMode
    {
        Tangent,        // 切线方向（垂直于半径）
        RadialOutward,  // 径向向外（指向圆心外侧）
        RadialInward,   // 径向向内（指向圆心）
        Fixed           // 固定角度
    }

    void Awake()
    {
        slider = GetComponent<Slider>();
        if (handleRect == null)
            handleRect = slider.handleRect;

        containerRect = transform as RectTransform;
        arcCenter = Vector2.zero;

        // 监听Slider值变化
        slider.onValueChanged.AddListener(OnSliderValueChanged);
    }

    void Start()
    {
        UpdateHandlePositionAndRotation(slider.value);
    }

    void OnDestroy()
    {
        if (slider != null)
            slider.onValueChanged.RemoveListener(OnSliderValueChanged);
    }

    private void OnSliderValueChanged(float value)
    {
        UpdateHandlePositionAndRotation(value);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateByDrag(eventData);
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        UpdateByDrag(eventData);
    }

    void UpdateByDrag(PointerEventData eventData)
    {
        // 转换屏幕坐标到容器局部坐标
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            containerRect,
            eventData.position,
            eventData.pressEventCamera,
            out Vector2 localPoint);

        // 计算相对圆弧中心的方向
        Vector2 dir = localPoint - arcCenter;

        // 计算当前角度
        float angle = Mathf.Atan2(-dir.y, dir.x) * Mathf.Rad2Deg;

        // 限制角度范围
        float clampedAngle = Mathf.Clamp(angle, startAngle, endAngle);

        // 映射到Slider的value
        float t = Mathf.InverseLerp(startAngle, endAngle, clampedAngle);
        slider.SetValueWithoutNotify(t);

        // 更新位置和旋转
        UpdateHandlePositionAndRotation(t);
    }

    void UpdateHandlePositionAndRotation(float value)
    {
        if (handleRect == null) return;

        // 计算当前角度
        float currentAngle = Mathf.Lerp(startAngle, endAngle, value);
        float rad = currentAngle * Mathf.Deg2Rad;

        // 计算位置
        Vector2 pos = new Vector2(
            arcCenter.x + Mathf.Cos(rad) * radius,
            arcCenter.y - Mathf.Sin(rad) * radius
        );
        handleRect.anchoredPosition = pos;

        // 计算旋转角度
        float rotationAngle = CalculateRotationAngle(currentAngle);
        handleRect.localRotation = Quaternion.Euler(0, 0, rotationAngle);

    }


    float CalculateRotationAngle(float angleDeg)
    {
        switch (rotationMode)
        {
            case RotationMode.Tangent:
                // 切线方向 = 半径方向 + 90°
                return angleDeg + 90f + rotationOffset;

            case RotationMode.RadialOutward:
                // 径向向外 = 指向圆心的反方向
                return angleDeg + 180f + rotationOffset;

            case RotationMode.RadialInward:
                // 径向向内 = 指向圆心
                return angleDeg + rotationOffset;

            case RotationMode.Fixed:
                // 固定角度
                return rotationOffset;

            default:
                return angleDeg;
        }
    }

    // 编辑器下实时预览
    void OnValidate()
    {
        if (slider != null && handleRect != null && Application.isPlaying == false)
        {
            UpdateHandlePositionAndRotation(slider.value);
        }
    }

    // 公共方法：设置值并更新旋转
    public void SetValue(float value)
    {
        slider.value = Mathf.Clamp01(value);
        UpdateHandlePositionAndRotation(slider.value);
    }

    // 公共方法：获取当前角度
    public float GetCurrentAngle()
    {
        return Mathf.Lerp(startAngle, endAngle, slider.value);
    }

    void OnDrawGizmos()
    {
        if (!drawGizmos) return;

        if (Center == null) return;

        Gizmos.color = Color.green;

        // 绘制圆弧轨迹
        Vector3 center = Center.position;
        int segments = 50;

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            float angle = Mathf.Lerp(startAngle, endAngle, t);
            float rad = angle * Mathf.Deg2Rad;

            Vector3 pos = center + new Vector3(
                Mathf.Cos(rad) * radius,
                Mathf.Sin(rad) * radius,
                0
            );

            if (i > 0)
            {
                float prevT = (i - 1) / (float)segments;
                float prevAngle = Mathf.Lerp(startAngle, endAngle, prevT);
                float prevRad = prevAngle * Mathf.Deg2Rad;
                Vector3 prevPos = center + new Vector3(
                    Mathf.Cos(prevRad) * radius,
                    Mathf.Sin(prevRad) * radius,
                    0
                );
                Gizmos.DrawLine(prevPos, pos);
            }
        }

        // 绘制中心点
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(center, 5f);
    }
}