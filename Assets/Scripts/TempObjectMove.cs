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

        if (transform.position != _targetPos)
        {
            transform.position = Vector3.SmoothDamp(transform.position, _targetPos, ref _smoothVelocity, _smoothTime);
        }
    }

    public void StartUseImage()
    {
        if (_mover == null) return;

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

        // 如果当前关闭的是激活的物体，清空记录
        if (currentActiveImage == this)
        {
            currentActiveImage = null;
        }
    }
}

