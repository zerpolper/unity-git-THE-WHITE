using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIPanelController : MonoBehaviour
{
    public GameObject panelToControl_1;
    public GameObject panelToControl_2; // 要控制的UI面板
    public GameObject Button1_Panel;
    public GameObject Button2_Panel;
    public GameObject Button3_Panel;
    public GameObject Button4_Panel;

    public Button targetButton1;  // 要显示为按下状态的按钮
    // 显示面板1
    public void ShowPanel_1()
    {
        panelToControl_1.SetActive(true);
    }

    // 隐藏面板1
    public void HidePanel_1()
    {
        panelToControl_1.SetActive(false);
    }

    // 显示面板2
    public void ShowPanel_2()
    {
        panelToControl_2.SetActive(true);
        // 模拟按钮按下状态
        EventSystem.current.SetSelectedGameObject(targetButton1.gameObject);
    }

    // 隐藏面板2
    public void HidePanel_2()
    {
        panelToControl_2.SetActive(false);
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
    public void TogglePanel()
    {
        panelToControl_2.SetActive(!panelToControl_2.activeSelf);
    }
}