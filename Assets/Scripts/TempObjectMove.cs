using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TempObjectMove : MonoBehaviour
{
    private UIArcMover _mover;

    private Vector3 _targetPos;
    private Vector3 _smoothVelocity = Vector3.zero;

    private float _smoothTime = 0.05f;
    public static TempObjectMove currentActiveImage { get; private set; }
    private void Awake()
    {
        _mover = FindObjectOfType<UIArcMover>();
        _targetPos = this.transform.position;
    }
    public void SetTargetParentPos(Vector3 targetPos)
    {
        _targetPos = targetPos;
    }
    void Update()
    {
        //Debug.Log("输出坐标："+transform.position);
        if (transform.position != _targetPos)
        {
            transform.position = Vector3.SmoothDamp(transform.position, _targetPos, ref _smoothVelocity, _smoothTime);
        }
    }

    public void StartUseImage()
    {
        if (_mover == null) return;
        //Debug.Log("图片");
        // 如果有其他物体正在显示图片，先关闭它
        if (currentActiveImage != null && currentActiveImage != this)
        {
            currentActiveImage.EndUseImage();
        }

        _mover.enabled = true;
        currentActiveImage = this; // 记录当前激活的物体
    }
    public void EndUseImage()
    {
        if (_mover == null)
        {
            //Debug.LogError("hitImage is null!");
            return;
        }

        _mover.enabled = false;
        //Debug.Log("禁用图片"+_mover.enabled);
        // 如果当前关闭的是激活的物体，清空记录
        if (currentActiveImage == this)
        {
            currentActiveImage = null;
        }
    }
}
//问题：1.把当子物体从父物体移除时出现位置抖动 —— 已解决
//2.把三个及以上物体作为父物体的子物体时出现位置移动 —— 已解决
//3.多选移动时UI的旋转功能被启用 —— 已解决
//4.取消多选重新单选时，所单选的物体旋转重置
