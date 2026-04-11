using System;
using System.Collections;
using System.Collections.Generic;
using System.Net;
using Unity.VisualScripting;
using UnityEngine;

public class MouseClick : MonoBehaviour
{
    private TempObjectMove _tempObjectMove;

    private HashSet<GameObject> selectedObjects = new HashSet<GameObject>();

    SelectableObject hitImage;

    private bool isSelectSingle = false; //是否执行过一次单选
    private bool isLeftShift = false; //是否按住过LeftShift
    public bool hasChildCount = false; //是否有子物体
    public bool isSelectMove = false; //是否进行选择移动（单选）
    public bool isSelectManyMove = false; //是否进行选择移动（多选）
    public bool selectMoveCameraLock = false; //选择物体移动镜头锁定
    public bool hasParentObj = false; //是否已经创建临时物体
    [SerializeField] private bool hasHitImage = false; //是否禁用图片UI

    private GameObject ScenesObject; //场景父物体
    private GameObject tempParent; //临时物体
    private GameObject removeChoiceObject; //寄存多选移除的物体
    public GameObject cameraTargetObjrct;

    public Vector3 centerPosition;
    private void Start()
    {
        ScenesObject = GameObject.Find("ScenesObject");
        tempParent = CreateTempParent();
    }
    private void Update()
    {

        //hastempParent = GameObject.Find("TempParent");
        if (Input.GetMouseButtonDown(0))
        {
            HandleMouseInput();
        }
        if (Input.GetMouseButtonDown(1))
        {
            ClearSelection();
            DestroyTempParent(tempParent);

            if (hasHitImage)
            {
                if (SelectableObject.currentActiveImage != null)
                {
                    SelectableObject.currentActiveImage.EndImage();
                }
            }
            hasHitImage = false;
            //MouseInputSelectImage(isSeeImage);

        }
    }

    /// <summary>
    /// 点击物体
    /// </summary>
    private void HandleMouseInput()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            hitImage = hit.collider.GetComponent<SelectableObject>();
            hasHitImage = true;

            GameObject clickedObject = hit.collider.gameObject;
            if (selectedObjects.Contains(clickedObject) && !isLeftShift && isSelectSingle)
            {
                Debug.Log("再次选中");

                //if (hasHitImage)
                //{
                //    hitImage.EndImage();
                //    hasHitImage = false;
                //}

                isSelectMove = true;
                selectMoveCameraLock = true;
                //Debug.Log(isSelectMove);
                
            }
            if (hasChildCount && selectedObjects.Contains(clickedObject) && Input.GetKey(KeyCode.F))
            {
                Debug.Log("再次选中(多选)");
                isSelectManyMove = true;
                selectMoveCameraLock = true;
            }
            else
            {
                SelectableObject hitObject = hit.collider.GetComponent<SelectableObject>();

                if (hitObject != null)
                {
                    if (Input.GetKey(KeyCode.LeftShift))
                    {
                        Debug.Log("按住SHIFT");

                        isLeftShift = true;
                        ToggleSelection(hitObject, clickedObject);
                    }
                    else
                    {
                        DestroyTempParent(tempParent);
                        isLeftShift = false;
                        //Debug.Log("松开SHIFT");

                        if (isSelectSingle)
                        {
                            isSelectSingle = false;
                        }
                        SelectSingle(hitObject, clickedObject);


                        if (hasHitImage)
                        {
                            hitImage.StartImage();
                            Debug.Log("执行这个");
                        }
                    }

                }
            }
        }
        foreach (GameObject gameObjects in selectedObjects)
        {
            Debug.Log(gameObjects);
        }
    }

    /// <summary>
    /// 创建临时物体
    /// </summary>
    private GameObject CreateTempParent()
    {
        if (selectedObjects.Count == 0)
        {
            Debug.LogWarning("没有选中的物体可以设置为子物体");
            return null;
        }

        // 创建一个临时的空物体
        tempParent = new GameObject("TempParent");


        BoxCollider boxCollider = tempParent.AddComponent<BoxCollider>();
        tempParent.transform.SetParent(ScenesObject.transform, true);
        hasParentObj = true; //已经创建临时物体
        tempParentPosition();
        return tempParent;
    }

    /// <summary>
    /// 设置临时物体位置
    /// </summary>
    private void tempParentPosition()
    {
        //设置临时父物体的位置为所有子物体的中心点
        centerPosition = Vector3.zero;
        foreach (GameObject obj in selectedObjects)
        {
            if (obj != null)
            {
                centerPosition += obj.transform.position;
            }
        }
        if (centerPosition != Vector3.zero)
        {
            centerPosition /= selectedObjects.Count;
            Debug.Log("中点坐标: " + centerPosition);
            tempParent.transform.position = centerPosition;
            if (GetComponent<TempObjectMove>() == null)
            {
                _tempObjectMove = tempParent.AddComponent<TempObjectMove>();
            }
        }

        foreach (GameObject obj in selectedObjects)
        {
            if (obj != null)
            {
                obj.transform.SetParent(tempParent.transform, true);
            }
        }
        hasChildCount = true;
    }

    //销毁临时父物体并恢复所有子物体
    private void DestroyTempParent(GameObject tempParent)
    {
        if (tempParent == null) return;

        //先获取所有子物体
        List<GameObject> children = new List<GameObject>();
        foreach (Transform child in tempParent.transform)
        {
            children.Add(child.gameObject);
        }

        //将子物体从临时父物体中分离
        foreach (GameObject child in children)
        {
            if (child != null)
            {
                child.transform.SetParent(ScenesObject.transform);
            }
        }
        hasChildCount = false;
        hasParentObj = false;
        // 销毁临时父物体
        Destroy(tempParent);
    }

    //恢复单个子物体
    private void RemoveChild()
    {
        if (tempParent != null)
        {
            removeChoiceObject.transform.SetParent(ScenesObject.transform);
        }
    }

    /// <summary>
    /// 单选：先清空，再选中新物体
    /// </summary>
    private void SelectSingle(SelectableObject hitObject, GameObject obj)
    {
        ClearSelection();
        cameraTargetObjrct = obj;

        AddToSelection(obj);
        HighLinelightObject(hitObject, obj);
        isSelectSingle = true;

        //isSeeImage = true;
    }

    /// <summary>
    /// 连选：如果已选中则取消，否则添加
    /// </summary>

    private void ToggleSelection(SelectableObject hitObject, GameObject obj)
    {
        if (selectedObjects.Contains(obj))
        {
            removeChoiceObject = obj;
            RemoveChild();
            RemoveFromSelection(hitObject, obj);
        }
        else
        {
            DestroyTempParent(tempParent);
            AddToSelection(obj);
            HighLinelightObject(hitObject, obj);
            CreateTempParent();
        }
    }

    /// <summary>
    /// 添加物体到选中列表
    /// </summary>
    private void AddToSelection(GameObject obj)
    {
        selectedObjects.Add(obj);
        Debug.Log("选中: " + obj.name);
    }

    /// <summary>
    /// 从选中列表移除物体
    /// </summary>
    public void RemoveFromSelection(SelectableObject hitObject, GameObject obj)
    {
        Debug.Log("取消选中: " + obj.name);
        HighLinelightObject(hitObject, obj);
        selectedObjects.Remove(obj);

    }

    /// <summary>
    /// 清空所有物体的描边
    /// </summary>
    private void ClearSelection()
    {
        SelectableObject[] selectableObjects = FindObjectsByType<SelectableObject>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
            );

        foreach (SelectableObject obj in selectableObjects)
        {
            obj.ChangeSelectionStateCancel();
        }
        selectedObjects.Clear();
        Debug.Log("清空所有选择");
    }

    /// <summary>
    /// 高亮处理
    /// </summary>
    public void HighLinelightObject(SelectableObject hitObject, GameObject Object)
    {
        hitObject.ChangeSelectionState();
    }

    public void NotSeeImage(SelectableObject hitObject)
    {
        hitObject.EndImage();
    }

    public void SeeImage(SelectableObject hitObject)
    {
        hitObject.StartImage();
    }
}
