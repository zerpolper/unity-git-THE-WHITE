using UnityEngine;

public class ScaleByValue : MonoBehaviour
{
    [Header("缩放控制")]
    [Tooltip("正值放大，负值缩小")]
    [Range(-2f, 2f)]
    public float scaleDelta = 0f;  // 缩放增量

    [Header("缩放设置")]
    public float maxScale = 3f;     // 最大缩放倍数
    public float minScale = 0.2f;   // 最小缩放倍数
    public float scaleSpeed = 2f;   // 缩放速度

    private Vector3 originalScale;
    private float totalScaleMultiplier = 1f;  // 总缩放倍数
    private float previousDelta = 0f;

    void Start()
    {
        originalScale = transform.localScale;
        previousDelta = scaleDelta;
        totalScaleMultiplier = 1f;
    }

    void Update()
    {
        // 当变量值改变时
        if (scaleDelta != previousDelta)
        {
            // 计算缩放增量
            float scaleChange = scaleDelta - previousDelta;

            // 更新总缩放倍数
            float newMultiplier = totalScaleMultiplier + scaleChange;

            // 限制缩放范围
            newMultiplier = Mathf.Clamp(newMultiplier, minScale, maxScale);

            // 应用缩放
            ApplyScale(newMultiplier);

            // 更新总缩放倍数
            totalScaleMultiplier = newMultiplier;

            // 更新上一次的值
            previousDelta = scaleDelta;
        }
    }

    void ApplyScale(float multiplier)
    {
        Vector3 newScale = new Vector3(
            originalScale.x * multiplier,
            originalScale.y * multiplier,
            originalScale.z * multiplier
        );

        transform.localScale = newScale;
    }

    // 重置缩放
    public void ResetScale()
    {
        totalScaleMultiplier = 1f;
        scaleDelta = 0f;
        previousDelta = 0f;
        transform.localScale = originalScale;
    }
}