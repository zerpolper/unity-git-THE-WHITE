using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SelectableObject : MonoBehaviour
{
    private SimpleOutline _outline;

    private Vector3 _targetPos;
    private Vector3 _position;
    private Vector3 _smoothVelocity = Vector3.zero;

    private float _smoothTime = 0.05f;
    private void Awake()
    {
        _outline = GetComponent<SimpleOutline>();

        _outline.enabled = false;
        _targetPos = transform.position;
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
