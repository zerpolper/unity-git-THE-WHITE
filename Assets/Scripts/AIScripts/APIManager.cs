using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;
using System.IO;
using System.Text;

public class APIManager : MonoBehaviour
{
    public string temp_token;
    public string current_token;
    [System.Serializable]
    public class TokenResponse
    {
        // 根据实际API返回的JSON结构添加字段
        public string access_token;
        public string token_type;
        public int expires_in;
        // 添加其他可能返回的字段
    }

    void Start()
    {
        // 使用协程发送异步请求
        StartCoroutine(PostRequestAndSave());
    }

    IEnumerator PostRequestAndSave()
    {
        string url = "https://api.hitem3d.ai/open-api/v1/auth/token";

        string client_id = "ak_a6393bdc2f83438baab7cc5198a8d790";
        string client_secret = "sk_eb0e1a634d5c49b8b4ede4085705a4de";
        string credentials = client_id + ":" + client_secret;
        string basicAuth = "Basic " + System.Convert.ToBase64String(Encoding.UTF8.GetBytes(credentials));

        // 创建UnityWebRequest (POST请求)
        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            // 设置请求头
            request.SetRequestHeader("Authorization", basicAuth);
            request.SetRequestHeader("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/147.0.0.0 Safari/537.36 Edg/147.0.0.0");
            request.SetRequestHeader("Content-Type", "application/json");
            request.SetRequestHeader("Accept", "text/html,application/xhtml+xml,application/xml;q=0.9,image/avif,image/webp,image/apng,*/*;q=0.8,application/signed-exchange;v=b3;q=0.7");
            request.SetRequestHeader("Host", "api.hitem3d.ai");
            request.SetRequestHeader("Connection", "keep-alive");

            // 创建空的请求体（对应Python中的payload={}）
            byte[] bodyRaw = new byte[0];
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);

            // 设置响应处理器
            request.downloadHandler = new DownloadHandlerBuffer();

            // 发送请求
            yield return request.SendWebRequest();

            // 处理响应
            if (request.result == UnityWebRequest.Result.Success)
            {
                Debug.Log("请求成功！");
                Debug.Log("响应内容: " + request.downloadHandler.text);

                // 保存JSON数据到文件
                SaveJsonToFile(request.downloadHandler.text);
                current_token = request.downloadHandler.text;
                // 可选：解析JSON数据
                ParseJsonResponse(request.downloadHandler.text);
            }
            else
            {
                Debug.LogError($"请求失败: {request.error}");
                Debug.LogError($"响应内容: {request.downloadHandler.text}");
            }
        }
    }


    void SaveJsonToFile(string jsonData)
    {
        // 保存到持久化路径 (Application.persistentDataPath 在不同平台会自动适配)
        string filePath = Path.Combine(Application.persistentDataPath, "token_response.json");

        try
        {
            File.WriteAllText(filePath, jsonData);
            Debug.Log($"JSON数据已保存到: {filePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"保存文件失败: {e.Message}");
        }

#if UNITY_EDITOR
        string editorPath = Path.Combine(Application.dataPath, "/temp_token_response.json");
        File.WriteAllText(editorPath, jsonData);
        Debug.Log($"编辑器环境下也保存到: {editorPath}");
#endif
    }

    void ParseJsonResponse(string jsonData)
    {
        try
        {
            // 解析JSON
            TokenResponse tokenData = JsonUtility.FromJson<TokenResponse>(jsonData);

            if (tokenData != null)
            {
                Debug.Log($"Access Token: {tokenData.access_token}");
                Debug.Log($"Token Type: {tokenData.token_type}");
                Debug.Log($"Expires In: {tokenData.expires_in}秒");
                temp_token = tokenData.access_token;
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"解析JSON失败: {e.Message}");
        }

    }
}