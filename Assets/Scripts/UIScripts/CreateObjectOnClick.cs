using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.UIElements;

public class CreateObjectOnClick : MonoBehaviour, IPointerClickHandler
{
    private GameObject ScenesObject; //场景父物体
    public GameObject prefabToCreate; // 要创建的预制体

    public LayerMask groundLayer;  // 指定地面所在的层

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        ScenesObject = GameObject.Find("ScenesObject");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        SpawnObjectAboveTarget();
    }

    void SpawnObjectAboveTarget()
    {
        // 从屏幕中心发射射线
        Ray ray = mainCamera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        GameObject newObj;

        // 如果射线击中了目标物体
        if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayer))
        {
            newObj = Instantiate(prefabToCreate, hit.point, Quaternion.identity);
            newObj.transform.SetParent(ScenesObject.transform, true);
        }
        else
        {
            Debug.Log("超出范围！");
        }

    }
}