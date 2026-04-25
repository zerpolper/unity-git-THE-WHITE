using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CreateObjectOnClick : MonoBehaviour, IPointerClickHandler
{
    public GameObject prefabToCreate; // 要创建的预制体
    public Transform spawnPoint; // 生成位置（可选，不设置则在固定位置生成）
    public Vector3 spawnPosition = new Vector3(0, 0, 0); // 默认生成位置
    public bool useCameraRaycast = false; // 是否使用射线检测放置物体

    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
    }

    // 当点击UI Image时调用
    public void OnPointerClick(PointerEventData eventData)
    {
        if (useCameraRaycast)
        {
            CreateObjectAtMousePosition();
        }
        else
        {
            CreateObjectAtFixedPosition();
        }
    }

    // 在指定位置创建物体
    void CreateObjectAtFixedPosition()
    {
        Vector3 position = spawnPoint != null ? spawnPoint.position : spawnPosition;
        Instantiate(prefabToCreate, position, Quaternion.identity);
    }

    // 使用射线检测在点击位置创建物体（3D场景）
    void CreateObjectAtMousePosition()
    {
        Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Instantiate(prefabToCreate, hit.point, Quaternion.identity);
        }
        else
        {
            // 如果没有碰撞到任何物体，在固定距离处创建
            Vector3 worldPosition = mainCamera.ScreenToWorldPoint(
                new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10f)
            );
            Instantiate(prefabToCreate, worldPosition, Quaternion.identity);
        }
    }
}