using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using Unity.VisualScripting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class MouseClick : MonoBehaviour
{
    private TempObjectMove _tempObjectMove;
    private AngleRotation _angleRotation;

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
    public GameObject cameraTargetObjrct; //摄像头注视物体
    //public GameObject targetClickObject; //获取点击物体

    public Vector3 centerPosition;

    public string componentName = "CanvasParentChanger";

    public Transform targetParent;    // 目标父物体
    private Transform originalParent;    // 保存 Canvas 原本的父级，用于恢复

    public Canvas targetCanvas;   // 要操作的 Canvas

    private RenderMode originalRenderMode;    // 保存 Canvas 原本的渲染模式

    private int originalSortingOrder;    // 保存 Canvas 原本的 Sorting Order

    public UnityEvent<GameObject> UIGetAngle;
    public UnityEvent UIDestroyAngle;
    private void Start()
    {

        ScenesObject = GameObject.Find("ScenesObject");
        tempParent = CreateTempParent();


        GameObject objectUI = GameObject.Find("objectUI");
        if (objectUI == null)
        {
            //Debug.LogError("场景中没有找到名为 objectUI 的物体！");
            return;
        }

        originalParent = objectUI.transform;
        targetCanvas = originalParent.GetComponentInChildren<Canvas>();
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

                isSelectMove = true;
                selectMoveCameraLock = true;
                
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
                        isLeftShift = true;
                        ToggleSelection(hitObject, clickedObject);
                    }
                    else
                    {
                        DestroyTempParent(tempParent);
                        isLeftShift = false;

                        if (isSelectSingle)
                        {
                            isSelectSingle = false;
                        }
                        SelectSingle(hitObject, clickedObject);

                        if (hasHitImage)
                        {
                            hitImage.StartImage();
                        }
                    }

                }
            }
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
                _angleRotation = tempParent.AddComponent<AngleRotation>();
            }
        }

        foreach (GameObject obj in selectedObjects)
        {
            if (obj != null)
            {
                obj.transform.SetParent(tempParent.transform, true);
                ProhibitChlidComponent(obj);
            }
        }
        hasChildCount = true;
        

        UIDestroyAngle?.Invoke();
        UIGetAngle?.Invoke(tempParent);
    }

    private void ProhibitChlidComponent(GameObject obj)
    {
        AngleRotation childAngleRotation = obj.GetComponent<AngleRotation>();
        childAngleRotation.enabled = false;
    }

    private void allowChlidComponent(GameObject obj)
    {
        AngleRotation childAngleRotation = obj.GetComponent<AngleRotation>();
        childAngleRotation.enabled = true;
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
               allowChlidComponent(child);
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
        AddUIRotate(obj);

        cameraTargetObjrct = obj;

        AddToSelection(obj);
        HighLinelightObject(hitObject, obj);
        isSelectSingle = true;

        UIGetAngle?.Invoke(obj);
    }

    private void AddUIRotate(GameObject obj)
    {
        if (hasParentObj)
        {
            DetachCanvasFromTarget();
            targetParent = tempParent.transform;
            AttachCanvasToTarget();
        }
        else
        {
            targetParent = obj.transform;
            AttachCanvasToTarget();
        }
        
    }
    /// <summary>
    /// 连选：如果已选中则取消，否则添加
    /// </summary>

    private void ToggleSelection(SelectableObject hitObject, GameObject obj)
    {
        if (selectedObjects.Contains(obj))
        {
            DestroyTempParent(tempParent);
            
            DetachCanvasFromTarget();

            removeChoiceObject = obj;
            //RemoveChild();
            RemoveFromSelection(hitObject, obj);
            CreateTempParent();
            AddUIRotate(obj);
        }
        else
        {
            DestroyTempParent(tempParent);
            AddToSelection(obj);
            HighLinelightObject(hitObject, obj);
            CreateTempParent();
            AddUIRotate(obj);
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
        DetachCanvasFromTarget();

        SelectableObject[] selectableObjects = FindObjectsByType<SelectableObject>(
            FindObjectsInactive.Exclude,
            FindObjectsSortMode.None
            );

        foreach (SelectableObject obj in selectableObjects)
        {
            obj.ChangeSelectionStateCancel();
        }

        //foreach (GameObject obj in selectedObjects)
        //{
        //    RemoveComponent(obj);
        //}
        selectedObjects.Clear();
        Debug.Log("清空所有选择");
        UIDestroyAngle?.Invoke();
    }

    /// <summary>
    /// 高亮处理
    /// </summary>
    public void HighLinelightObject(SelectableObject hitObject, GameObject Object)
    {
        hitObject.ChangeSelectionState();
    }

    //private void ChangeComponent(GameObject obj)
    //{
    //    System.Type scriptType = System.Type.GetType(componentName);
    //    if (scriptType != null && obj.GetComponent(scriptType) == null)
    //    {
    //        obj.AddComponent(scriptType);
    //        //var temp = obj.GetComponent(scriptType);

    //        //_parentChanger.enabled = true;
    //        Debug.Log($"已为 {obj.name} 添加组件 {componentName}");
    //    }
    //    else
    //    {
    //        Debug.LogWarning("组件类型无效或已存在！");
    //    }
    //}

    //private  void RemoveComponent(GameObject obj)
    //{
    //    System.Type scriptType = System.Type.GetType(componentName);
    //    if (obj.GetComponent(scriptType) != null)
    //    {
    //        //_parentChanger.enabled = false;
    //        Destroy(obj.GetComponent(scriptType));
    //    }
    //}
    /// <summary>
    /// 将 Canvas 设置为指定物体的子物体
    /// </summary>
    public void AttachCanvasToTarget()
    {
        if (targetCanvas == null || targetParent == null)
        {
            Debug.LogWarning("Canvas 或 目标父物体未设置！");
            return;
        }

        // 保存原始状态
        originalParent = targetCanvas.transform.parent;
        originalRenderMode = targetCanvas.renderMode;
        originalSortingOrder = targetCanvas.sortingOrder;

        // 设置为子物体
        targetCanvas.transform.SetParent(targetParent);

        // 重置本地坐标和旋转，避免出现偏移
        targetCanvas.transform.localPosition = Vector3.zero;
        targetCanvas.transform.localRotation = Quaternion.identity;
        targetCanvas.transform.localRotation = Quaternion.Euler(90, 0, 0);
        targetCanvas.transform.localScale = Vector3.one;

        // 关键：如果 Canvas 是 Screen Space - Overlay，需要改为 World Space
        // 因为 Screen Space 模式的 Canvas 不能作为 3D 物体的子物体正常工作
        if (targetCanvas.renderMode == RenderMode.ScreenSpaceOverlay ||
            targetCanvas.renderMode == RenderMode.ScreenSpaceCamera)
        {
            targetCanvas.renderMode = RenderMode.WorldSpace;
        }
    }

    /// <summary>
    /// 将 Canvas 从子物体中移出，恢复到根层级
    /// </summary>
    public void DetachCanvasFromTarget()
    {
        if (targetCanvas == null)
        {
            Debug.LogWarning("Canvas 未设置！");
            return;
        }

        // 移出子物体，设置父级为originalParent
        targetCanvas.transform.SetParent(originalParent);
     
        // 恢复原始的渲染模式
        targetCanvas.renderMode = originalRenderMode;
        targetCanvas.sortingOrder = originalSortingOrder;

    }
}
