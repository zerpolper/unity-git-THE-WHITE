using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using SFB;
using static APIManager;
using System.IO;
using System.Text;
using UnityEngine.Networking;
using System.Collections;
using System;
public class UIPanelController : MonoBehaviour
{
    [System.Serializable]
    public class TaskResponse
    {
        public int code;
        public string msg;
        public TaskData data;
    }

    [System.Serializable]
    public class TaskData
    {
        public string task_id;
        public string status;
    }

    
    private APIManager _apiManager;

    public GameObject editButton;
    public GameObject objectPanel; // 要控制的UI面板
    public GameObject deleteObj;
    public GameObject Button1_Panel;
    public GameObject Button2_Panel;
    public GameObject Button3_Panel;
    public GameObject Button4_Panel;
    public GameObject AIButtonPanel;

    public Button targetButton1;  // 要显示为按下状态的按钮
    public Button clipButton;
    public Button objButton;

    public InputField inputField;

    public bool startAIpanel = false;

    private string apiUrl = "https://api.hitem3d.ai/open-api/v1/submit-task";
    private string authToken = "-1CHKuNi9IKx-Zkb*pWn4hMpiOBpOOBy3YCH0iKC-_f_KMpiDJh-n6lLZBMbA5-SPnaR1NuWIp9UUO1h8q09Si7ga7LRuOoZ48d-_wK9i9VGtvDON1wQt1LutaU2EgxhlmIbgWKs_nMcgoOJB0lVnBhApoSQTg4IO6vvtmRRQsgF1uQAKGJpId4gxlUACEgsqjmMdFHFjrgh7K1LUVWfZa4TfHKUMwqdjQE7s2s8Iw3M0e2VZaytgTsg3SyJv1UK6HoDLredkALgWfGbY10HvgEKScBEu6lU4zWP9_eHfclo3v6acF7WgbXfFOx0fQUNT9EFXxUabFs8USghFIJiP89zcmHPAISpsiSZwzEm2DhAAlw316QfNgwGBX6e-XJ19n2MeUQ==*koyhzTZq_JZiOnekcILYNOzhMzbNUmVUqjhz8J4SwNg=";
    private string url = "https://api.hitem3d.ai/open-api/v1/query-task?task_id=14fb7ecb7b3b467f80cd4bb16e4a44cd.jjewelry-aigc-merchant-api.ZCqTyPcTwV";
    //private string OToken;
    //private string authToken;
    private void Start()
    {
        _apiManager = FindObjectOfType<APIManager>();

        clipButton.onClick.AddListener(OpenFilePanel);
        objButton.onClick.AddListener(OpenobjFilePanel);
    }
    //private void getToken()
    //{
    //    OToken = _apiManager.current_token;
    //    authToken = OToken.Substring(35,525);
    //    Debug.Log("UI获取authToken:" + authToken);
    //}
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

    // 显示面板b4
    public void ShowAIPanel()
    {
        startAIpanel = true;
        AIButtonPanel.SetActive(true);
        //getToken();
    }

    // 隐藏面板b4
    public void HideAIPanel()
    {
        startAIpanel = false;
        AIButtonPanel.SetActive(false);
    }

    public void InputText(string text)
    {
        print(text);
    }

    public void submitClick()
    {
        // 在按钮点击时获取
        string userInput = inputField.text;
        Debug.Log("用户输入: " + userInput);
 
    }

    //导入物体
    void OpenobjFilePanel()
    {
        // 配置文件筛选规则
        var extensions = new[] {
            new ExtensionFilter("支持的文件", "obj","fbx"),
        };

        // 打开文件窗口（支持多文件/单文件）
        string[] paths = StandaloneFileBrowser.OpenFilePanel(
            "选择文件",
            "",
            extensions,
            false  // false=单选  true=多选
        );

        // 处理选中的文件
        if (paths.Length > 0)
        {
            string path = paths[0];
            Debug.Log("运行时选中路径：" + path);
        }
    }

    //导入图片
    void OpenFilePanel()
    {
        // 配置文件筛选规则
        var extensions = new[] {
            new ExtensionFilter("支持的文件", "jpeg","jpg"),
            //new ExtensionFilter("所有文件", "*"),
        };

        // 打开文件窗口（支持多文件/单文件）
        string[] paths = StandaloneFileBrowser.OpenFilePanel(
            "选择文件",
            "",
            extensions,
            false  // false=单选  true=多选
        );

        // 处理选中的文件
        if (paths.Length > 0)
        {
            string path = paths[0];
            Debug.Log("运行时选中路径：" + path);
            ImportFile(path);
        }
    }

    void ImportFile(string path)
    {
        string content = System.IO.File.ReadAllText(path);
        Debug.Log(content);

        StartCoroutine(SubmitTask(path));
    }

    //创建
    IEnumerator SubmitTask(string imagePath)
    {
        // 读取图片文件
        byte[] imageData = File.ReadAllBytes(imagePath);

        // 创建表单数据
        WWWForm form = new WWWForm();

        // 添加图片文件
        form.AddBinaryData("images", imageData, Path.GetFileName(imagePath), "image/jpeg");

        // 添加其他参数
        form.AddField("request_type", "1");
        form.AddField("resolution", "1536");
        form.AddField("face", "2000000");
        form.AddField("model", "hitem3dv2.0");
        form.AddField("format", "1");
        form.AddField("callback_url", "http://callback.com");

        // 创建请求
        using (UnityWebRequest request = UnityWebRequest.Post(apiUrl, form))
        {
            // 设置请求头
            request.SetRequestHeader("Authorization", "Bearer " + authToken);
            request.SetRequestHeader("Accept", "*/*");
            request.SetRequestHeader("User-Agent", "Unity/1.0.0");

            // 发送请求
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("请求成功！");
                //Debug.Log($"响应内容: {request.downloadHandler.text}");
                Debug.Log("已获取图片，正在生成模型...");

                // 保存JSON响应到文件
                SaveJsonResponse(request.downloadHandler.text);
                // 解析获取真实的 task_id
                TaskResponse response = JsonUtility.FromJson<TaskResponse>(request.downloadHandler.text);
                if (response != null && response.data != null)
                {
                    string realTaskId = response.data.task_id;
                    Debug.Log($"获取到真实任务ID: {realTaskId}");

                    // 等待几秒后再查询
                    yield return new WaitForSeconds(3f);

                    // 使用真实的 task_id 查询
                    StartCoroutine(FetchData(realTaskId));
                }
            }
            else
            {
                Debug.LogError($"请求失败: {request.error}");
                Debug.LogError($"响应码: {request.responseCode}");
                Debug.LogError($"响应内容: {request.downloadHandler.text}");

                // 保存错误响应
                SaveJsonResponse(request.downloadHandler.text, "error_response.json");
            }
        }
    }

    // 方法1：保存JSON到持久化路径
    void SaveJsonResponse(string jsonContent, string fileName = "response.json")
    {
        string filePath = Path.Combine(Application.persistentDataPath, fileName);

        try
        {
            File.WriteAllText(filePath, jsonContent);
            Debug.Log($"JSON已保存到: {filePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"保存JSON失败: {e.Message}");
        }
    }

    IEnumerator FetchData(string taskId)
    {
        string queryUrl = $"https://api.hitem3d.ai/open-api/v1/query-task?task_id={taskId}";
        // ... 其余代码 ...
        using (UnityWebRequest request = UnityWebRequest.Get(queryUrl))
        {
            // 设置请求头
            request.SetRequestHeader("Authorization", "Bearer " + authToken);
            request.SetRequestHeader("Appid", "20009998");
            request.SetRequestHeader("Accept", "*/*");

            // 发送请求
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                string jsonResponse = request.downloadHandler.text;
                //Debug.Log("Response: " + jsonResponse);
                Debug.Log("生成成功");

                // 保存JSON数据
                SaveJsonData(jsonResponse);
            }
            else
            {
                Debug.LogError($"Error: {request.error}");
                Debug.LogError($"Response Code: {request.responseCode}");
            }

        }
    }

    void SaveJsonData(string jsonData)
    {
        string filePath = Path.Combine(Application.persistentDataPath, "task_data.json");

        try
        {
            File.WriteAllText(filePath, jsonData);
            Debug.Log($"JSON data saved to: {filePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to save JSON data: {e.Message}");
        }
    }
}