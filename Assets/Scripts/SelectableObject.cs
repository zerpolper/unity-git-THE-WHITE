using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectableObject : MonoBehaviour
{
    private SimpleOutline _outline;

    private UIArcMover _mover;
    private Image rotateImage;

    private Vector3 _targetPos;
    private Vector3 _position;
    private Vector3 _smoothVelocity = Vector3.zero;

    private float _smoothTime = 0.05f;

    public static SelectableObject currentActiveImage { get; private set; }
    private void Awake()
    {
        _outline = GetComponent<SimpleOutline>();

        rotateImage = GetComponentInChildren<Image>(true);
        if (rotateImage != null)
        {
            Debug.Log("成功找到 RatateImage: " + rotateImage.name);
            _mover = rotateImage.GetComponent<UIArcMover>();
            //rotateImage.color = Color.red; // 测试：把它变红
        }
        else
        {
            Debug.LogError("未找到 Image 组件");
        }
        //_mover = rectTransform.GetComponent<UIArcMover>();

        _outline.enabled = false;

        _mover.enabled = false;
        _targetPos = transform.position;
    }

    private Transform Find(string v)
    {
        throw new NotImplementedException();
    }

    public void ChangeSelectionState()
    {
        if (_outline == null) return;
        _outline.enabled = !_outline.enabled;
    }

    public void ChangeSelectionStateCancel()
    {
        if (_outline == null) return;
        _outline.enabled = false;
    }

    public void StartImage()
    {
        if (_mover == null) return;

        // 如果有其他物体正在显示图片，先关闭它
        if (currentActiveImage != null && currentActiveImage != this)
        {
            currentActiveImage.EndImage();
        }

        _mover.enabled = true;
        currentActiveImage = this; // 记录当前激活的物体
    }
    public void EndImage()
    {
        if (_mover == null)
        {
            Debug.LogError("hitImage is null!");
            return;
        }
            
        _mover.enabled = false;
        Debug.Log("禁用图片"+_mover.enabled);
        // 如果当前关闭的是激活的物体，清空记录
        if (currentActiveImage == this)
        {
            currentActiveImage = null;
        }
    }

    public void SetTargetPos(Vector3 targetPos)
    {
        _targetPos = targetPos;
    }

    private void Update()
    {
        _position = transform.position;
        // 如果有父物体，不进行位置更新，让父物体控制位置
        if (transform.parent.name == "TempParent")
        {
            if (_position != _targetPos)
            {
                _targetPos = transform.position;
            }
            return;
        }
        //Debug.Log(this.gameObject.name);
        //Debug.Log("输出坐标：" + transform.position);
        else
        {
            if (transform.position != _targetPos)
            {
                transform.position = Vector3.SmoothDamp(transform.position, _targetPos, ref _smoothVelocity, _smoothTime);
            }
        }

    }
}
