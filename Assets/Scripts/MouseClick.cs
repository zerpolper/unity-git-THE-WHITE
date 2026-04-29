using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Net;
using Unity.VisualScripting;
//using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static UnityEngine.GraphicsBuffer;

public class MouseClick : MonoBehaviour
{
    private TempObjectMove _tempObjectMove;
    private AngleRotation _angleRotation;
    private UIPanelController _panelController;
    private SelectableObject UIHitDeleteObj;

    private HashSet<GameObject> selectedObjects = new HashSet<GameObject>();

    SelectableObject hitImage;
    [Header("一个物体移动许可：")]
    [SerializeField] private bool isSelectSingle = false; //是否执行过一次单选
    [SerializeField] private bool isLeftShift = false; //是否按住过LeftShift

    [Header("移动镜头锁定:")]
    public bool selectMoveCameraLock = false; //选择物体移动镜头锁定

    [Header("进入编辑页面")]
    [SerializeField] private bool editButtonEnable = false;

    [Header("其他：")]
    public bool hasChildCount = false; //是否有子物体
    public bool isSelectMove = false; //是否进行选择移动（单选）
    public bool isSelectManyMove = false; //是否进行选择移动（多选）
    
    private bool isClickUI = false; //是否再次点击UI
    public bool hasParentObj = false; //是否已经创建临时物体
    [SerializeField] private bool hasHitImage = false; //是否禁用图片UI

    private float tempScaleDistance = 0f; //临时物体的缩放
    private GameObject ScenesObject; //场景父物体
    private GameObject tempParent; //临时物体
    private GameObject removeChoiceObject; //寄存多选移除的物体
    public GameObject cameraTargetObjrct; //摄像头注视物体
    public GameObject UIToDeleteObj; //获取点击物体


    public Vector3 centerPosition;

    public string componentName = "CanvasParentChanger";

    public Transform targetParent;    // 目标父物体
    private Transform originalParent;    // 保存 Canvas 原本的父级，用于恢复

    public Canvas targetCanvas;   // 要操作的 Canvas

    private RenderMode originalRenderMode;    // 保存 Canvas 原本的渲染模式

    private int originalSortingOrder;    // 保存 Canvas 原本的 Sorting Order

    public UnityEvent<GameObject> UIGetAngle;
    public UnityEvent UIDestroyAngle;
    //public UnityEvent allowRaycastTarget;
    //public UnityEvent ProhibitedRaycastTarget;
    public Button deleteButton;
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

        //_panelController = GetComponent<UIPanelController>();
        UIHitDeleteObj = FindObjectOfType<SelectableObject>();
        if (deleteButton == null)
        {
            return;
        }
        deleteButton.interactable = false;
    }
    private void Update()
    {
        if (editButtonEnable)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (!isClickUI)
                {
                    if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                    {
                        Debug.Log("点击在UI上，已阻止");
                        return;
                    }
                }

                HandleMouseInput();
            }
            if (Input.GetMouseButtonDown(1))
            {
                ClearSelection();
                DestroyTempParent(tempParent);
                isClickUI = false;

                if (hasHitImage)
                {
                    if (SelectableObject.currentActiveImage != null)
                    {
                        SelectableObject.currentActiveImage.EndImage();
                    }
                }
                hasHitImage = false;
                deleteButton.interactable = false;
            }
        }
        
    }

    /// <summary>
    /// 点击物体
    /// </summary>
    private void HandleMouseInput()
    {
        isClickUI = true;
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            hitImage = hit.collider.GetComponent<SelectableObject>();
            hasHitImage = true;

            GameObject clickedObject = hit.collider.gameObject;
            Debug.Log("点击的物体："+clickedObject.name);
            if (selectedObjects.Contains(clickedObject) && !isLeftShift && isSelectSingle)
            {
                //allowRaycastTarget?.Invoke();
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
                        isClickUI = false;
                        isLeftShift = true;
                        isSelectSingle = false;
                        ToggleSelection(hitObject, clickedObject);
                    }
                    else
                    {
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
        foreach (GameObject go in selectedObjects)
        {
            // 必须判空（Unity 必备）
            if (go != null)
            {
                Debug.Log("数组元素" + go.name);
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

            // 2. 计算所有子物体到中心的最大距离
            //foreach (GameObject obj in selectedObjects)
            //{
            //    float distance = Vector3.Distance(obj.transform.position, centerPosition);
            //    if (distance > tempScaleDistance)
            //    {
            //        tempScaleDistance = distance;
            //    }
            //    //tempScaleDistance = Mathf.Max(tempScaleDistance, distance);
            //}
            //Debug.Log(tempScaleDistance);
            //tempParent.transform.localScale = Vector3.one * (tempScaleDistance * 0.5f); // 直径 = 半径 * 2


            if (GetComponent<TempObjectMove>() == null)
            {
                _tempObjectMove = tempParent.AddComponent<TempObjectMove>();
                _angleRotation = tempParent.AddComponent<AngleRotation>();
                //_selectableObject = tempParent.AddComponent<SelectableObject>();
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

    //禁用子物体的AngleRotation
    private void ProhibitChlidComponent(GameObject obj)
    {
        AngleRotation childAngleRotation = obj.GetComponent<AngleRotation>();
        childAngleRotation.enabled = false;
    }

    //启用子物体的AngleRotation
    private void allowChlidComponent(GameObject obj)
    {
        if (obj == null) return;  // 添加物体空值检查

        AngleRotation childAngleRotation = obj.GetComponent<AngleRotation>();
        if (childAngleRotation != null)  // 添加组件空值检查
        {
            childAngleRotation.enabled = true;
        }
    }
    //销毁临时父物体并恢复所有子物体
    private void DestroyTempParent(GameObject tempParent)
    {
        if (tempParent == null)
        {
            hasParentObj = false;
            hasChildCount = false;
            return;
        }

        // 先检查 tempParent 是否还有效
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
        if (tempParent != null)
        {
            Destroy(tempParent);
        }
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
        //_panelController.getSelectObj(hitObject,obj);
        deleteButton.interactable = true; //启用UI的删除物体按钮
        UIgetSelectObj(hitObject, obj);//获取要删除物体
        if (hasParentObj)
        {
            DetachCanvasFromTarget();
            DestroyTempParent(tempParent);
            tempParent = null;  //清空引用
        }
        ClearSelection();
        
        cameraTargetObjrct = obj;

        AddToSelection(obj);
        HighLinelightObject(hitObject, obj);
        isSelectSingle = true;

        AddUIRotate(obj);
        //UIGetAngle?.Invoke(obj);
    }

    private void AddUIRotate(GameObject obj)
    {
        if (obj == null)
        {

            return;
        }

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

        // 确保触发 UI 事件
        UIDestroyAngle?.Invoke();
        UIGetAngle?.Invoke(obj);
    }
    /// <summary>
    /// 连选：如果已选中则取消，否则添加
    /// </summary>

    private void ToggleSelection(SelectableObject hitObject, GameObject obj)
    {
        if (selectedObjects.Contains(obj))
        {
            // 取消选中
            RemoveFromSelection(hitObject, obj);

            // 移除后更新临时父物体
            UpdateTempParent();
        }
        else
        {
            // 添加选中
            AddToSelection(obj);
            HighLinelightObject(hitObject, obj);

            // 添加后更新临时父物体
            UpdateTempParent();
        }
    }

    /// <summary>
    /// 根据当前选中的物体列表，更新临时父物体
    /// </summary>
    private void UpdateTempParent()
    {
        // 如果只剩一个物体，需要先销毁 TempParent 并释放子物体
        //if (selectedObjects.Count == 1 && hasParentObj && tempParent != null)
        if (selectedObjects.Count == 1)
        {
            // 先销毁 TempParent 并释放唯一的子物体
            DetachCanvasFromTarget();
            DestroyTempParent(tempParent);
            tempParent = null;
            hasParentObj = false;
            hasChildCount = false;

            // 单选时，UI 跟随单个物体
            isSelectSingle = true;
            isLeftShift = false;
            foreach (GameObject go in selectedObjects)
            {
                AddUIRotate(go);
                break;
            }

            return; // 提前返回，避免重复创建 TempParent
        }

        // 如果还有多个物体（>=2），需要重新创建 TempParent
        if (selectedObjects.Count >= 2)
        {
            // 先销毁现有的临时父物体
            if (hasParentObj && tempParent != null)
            {
                DetachCanvasFromTarget();
                DestroyTempParent(tempParent);
                tempParent = null;
                hasParentObj = false;
                hasChildCount = false;
            }

            // 重新创建临时父物体
            CreateTempParent();

            // 多选时，UI 跟随临时父物体
            AddUIRotate(tempParent);
        }
        else if (selectedObjects.Count == 0)
        {
            // 没有选中任何物体时，清空 UI
            if (hasParentObj && tempParent != null)
            {
                DetachCanvasFromTarget();
                DestroyTempParent(tempParent);
                tempParent = null;
                hasParentObj = false;
                hasChildCount = false;
            }
            UIDestroyAngle?.Invoke(); //去掉旋转UI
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
        targetCanvas.transform.localPosition = Vector3.zero + Vector3.up * 0.5f;//位置
        targetCanvas.transform.localRotation = Quaternion.identity;
        targetCanvas.transform.localRotation = Quaternion.Euler(90, 0, 0);//旋转
        //targetCanvas.transform.localScale = Vector3.one;//大小
        float originalY = targetParent.localScale.y;
        if (targetParent.localScale.x > targetParent.localScale.y)
        {
            targetCanvas.transform.localScale = new Vector3(targetParent.localScale.x + 6f, targetParent.localScale.x + 6f, targetParent.localScale.x);//大小
        }
        else
        {
            targetCanvas.transform.localScale = new Vector3(targetParent.localScale.y + 6f, targetParent.localScale.y + 6f, targetParent.localScale.y);
        }
        

        //如果 Canvas 是 Screen Space - Overlay，需要改为 World Space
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
        targetCanvas.transform.localPosition = Vector3.zero;
        targetCanvas.transform.localRotation = Quaternion.identity;
        targetCanvas.transform.localScale = Vector3.one;
        // 恢复原始的渲染模式
        //targetCanvas.renderMode = originalRenderMode;
        //targetCanvas.sortingOrder = originalSortingOrder;

    }
    public void UIgetSelectObj(SelectableObject hitObj, GameObject obj)
    {
        //UIHitDeleteObj = hitObj;
        UIToDeleteObj = obj;
    }
    public void deleteSelectObj()
    {
        if (selectedObjects.Count == 1)
        {
            GameObject delectSelectObject = UIToDeleteObj;

            //UIHitDeleteObj.ChangeSelectionStateCancel();
            ClearSelection();
            DestroyTempParent(tempParent);
            isClickUI = false;

            if (hasHitImage)
            {
                if (SelectableObject.currentActiveImage != null)
                {
                    SelectableObject.currentActiveImage.EndImage();
                }
            }
            hasHitImage = false;
            deleteButton.interactable = false;

            Destroy(delectSelectObject);
            Debug.Log($"删除物体：{delectSelectObject.name}");
        }

        if (selectedObjects.Count >= 2)
        {
            Debug.Log("多选删除");

            // 直接销毁临时父物体及其所有子物体
            if (tempParent != null)
            {
                // 清空选中集合
                selectedObjects.Clear();

                // 清理UI状态
                ClearSelection();
                UIDestroyAngle?.Invoke();
                deleteButton.interactable = false;

                // 直接销毁整个临时父物体（会自动销毁所有子物体）
                Destroy(tempParent);
                tempParent = null;

                // 重置状态
                hasParentObj = false;
                hasChildCount = false;
                isClickUI = false;
                hasHitImage = false;
            }
        }
    }

    public void enableEditButton()
    {
        editButtonEnable = true;
    }
    
    public void exitEditButton()
    {
        editButtonEnable = false;
    }
}
