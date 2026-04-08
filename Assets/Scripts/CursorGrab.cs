using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class CursorGrab : MonoBehaviour
{
    private MouseClick _mouseClick;
    private SelectableObject _pickUpObj;
    private TempObjectMove _pickUpManyObj;

    [SerializeField] private LayerMask _groundLayer;

    private void Awake()
    {

    }

    private void Start()
    {
        _mouseClick = FindObjectOfType<MouseClick>();
    }
    private void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Input.GetMouseButtonDown(0))
        {
            //Debug.Log(_mouseClick.isSelectMove);
            if (_mouseClick.isSelectMove)
            {
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    SelectableObject hitObject = hit.collider.GetComponent<SelectableObject>();
                    _pickUpObj = hitObject;
                }
            }
            if (_mouseClick.isSelectManyMove && _mouseClick.hasParentObj)
            {
                if (Physics.Raycast(ray, out RaycastHit hit))
                {
                    GameObject clickObject = hit.collider.gameObject;
                    Transform parentTransform = clickObject.transform.parent; // 获取父物体
                    if (parentTransform != null)
                    {
                        GameObject parentObject = parentTransform.gameObject;
                        TempObjectMove teHitObject = parentObject.GetComponent<TempObjectMove>();
                        _pickUpManyObj = teHitObject;
                    }
                }
            }
        }
        if (Input.GetMouseButtonUp(0))
        {
            _mouseClick.isSelectMove = false;
            _mouseClick.selectMoveCameraLock = false;
            _mouseClick.isSelectManyMove = false;
            _pickUpObj = null;
            _pickUpManyObj = null;
        }

        if (_pickUpObj != null)
        {
            if (Physics.Raycast(ray, out RaycastHit groundHit, 100, _groundLayer))
            {
                _pickUpObj.SetTargetPos(groundHit.point + Vector3.up * 0.5f);
            }
        }

        if (_pickUpManyObj != null)
        {
            if (Physics.Raycast(ray, out RaycastHit groundHit, 100, _groundLayer))
            {
                _pickUpManyObj.SetTargetParentPos(groundHit.point + Vector3.up * 0.5f);
            }
        }
    }
}
