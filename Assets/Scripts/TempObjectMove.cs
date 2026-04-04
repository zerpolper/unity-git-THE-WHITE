using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TempObjectMove : MonoBehaviour
{
    private Vector3 _targetPos;
    private Vector3 _smoothVelocity = Vector3.zero;

    private float _smoothTime = 0.05f;

    private void Awake()
    {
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
}
//问题：1.把当子物体从父物体移除时出现位置抖动
//2.把三个及以上物体作为父物体的子物体时出现位置移动
