using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIPanelController : MonoBehaviour
{
    //private SelectableObject hitObject;

    public GameObject editButton;
    public GameObject objectPanel; // 要控制的UI面板
    public GameObject deleteObj;
    public GameObject Button1_Panel;
    public GameObject Button2_Panel;
    public GameObject Button3_Panel;
    public GameObject Button4_Panel;

    public Button targetButton1;  // 要显示为按下状态的按钮

    private void Start()
    {
        //hitObject = FindObjectOfType<SelectableObject>();
    }
    // 显示面板1
    public void ShoweditButton()
    {
        editButton.SetActive(true);
    }

    // 隐藏面板1
    public void HideeditButton()
    {
        editButton.SetActive(false);
    }

    // 显示面板2
    public void ShowobjectPanel()
    {
        objectPanel.SetActive(true);
        // 模拟按钮按下状态
        EventSystem.current.SetSelectedGameObject(targetButton1.gameObject);
    }

    // 隐藏面板2
    public void HideobjectPanel()
    {
        objectPanel.SetActive(false);
    }

    // 显示面板b1
    public void ShowButton1_Panel()
    {
        Button1_Panel.SetActive(true);
    }

    // 隐藏面板b1
    public void HideButton1_Panel()
    {
        Button1_Panel.SetActive(false);
    }

    // 显示面板b2
    public void ShowButton2_Panel()
    {
        Button2_Panel.SetActive(true);

    }

    // 隐藏面板b2
    public void HideButton2_Panel()
    {
        Button2_Panel.SetActive(false);
    }

    // 显示面板b3
    public void ShowButton3_Panel()
    {
        Button3_Panel.SetActive(true);
    }

    // 隐藏面板b3
    public void HideButton3_Panel()
    {
        Button3_Panel.SetActive(false);
    }

    // 显示面板b4
    public void ShowButton4_Panel()
    {
        Button4_Panel.SetActive(true);
    }

    // 隐藏面板b4
    public void HideButton4_Panel()
    {
        Button4_Panel.SetActive(false);
    }
    // 切换显示/隐藏
    //public void TogglePanel()
    //{
    //    objectPanel.SetActive(!objectPanel.activeSelf);
    //}

    //public void getSelectObj(SelectableObject hitObj,GameObject obj)
    //{
    //    hitObject = hitObj;
    //    deleteObj = obj;
    //    Debug.Log("删除所选物体：" + obj.name);
    //}
    //public void deleteSelectObj()
    //{
    //    GameObject delectSelectObject = deleteObj;
    //    Debug.Log("点击删除按钮删除物体：" + deleteObj.name);
    //    hitObject.ChangeSelectionStateCancel();
    //}
}