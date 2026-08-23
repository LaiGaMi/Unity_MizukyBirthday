using System.Collections; 
using System.Collections.Generic; 
using UnityEngine; 
using UnityEngine.UI; 
 
public class UI_ResultTime : MonoBehaviour 
{ 
    // ========================================================= 
    // 結算時間文字 
    // ========================================================= 
 
    [Header("結算時間")] 
 
    // 拖入要顯示時間的 UI Text 
    public Text timeText; 
 
 
    // ========================================================= 
    // 前後文字設定 
    // ========================================================= 
 
    [Header("中文")] 
 
    // 時間前面的文字 
    public string prefixText = "遊戲時間："; 
 
    // 時間後面的文字 
    public string suffixText = ""; 


    [Header("English")] 
 
    // 時間前面的文字 
    public string prefixTextEnglish = "Game Time: "; 
 
    // 時間後面的文字 
    public string suffixTextEnglish = ""; 


    [Header("日本語")] 
 
    // 時間前面的文字 
    public string prefixTextJapanese = "ゲーム時間："; 
 
    // 時間後面的文字 
    public string suffixTextJapanese = ""; 
 
 
    // ========================================================= 
    // 初始化 
    // ========================================================= 
 
    private void Start() 
    { 
        UpdateTimeText(); 
    } 
 
 
    // ========================================================= 
    // 更新時間文字 
    // ========================================================= 
 
    private void UpdateTimeText() 
    { 
        if (timeText == null) 
        { 
            return; 
        } 
 
 
        // ----------------------------------------------------- 
        // 取得 mizuki 記錄的秒數 
        // ----------------------------------------------------- 
 
        int totalSeconds = mizuki.Time; 
 
 
        // ----------------------------------------------------- 
        // 計算分鐘 
        // ----------------------------------------------------- 
 
        int minutes = totalSeconds / 60; 
 
 
        // ----------------------------------------------------- 
        // 計算剩餘秒數 
        // ----------------------------------------------------- 
 
        int seconds = totalSeconds % 60; 


        // ----------------------------------------------------- 
        // 根據語言選擇前後文字
        // ----------------------------------------------------- 

        string currentPrefix = prefixText;
        string currentSuffix = suffixText;

        switch (mizuki.language)
        {
            case 0:
                currentPrefix = prefixText;
                currentSuffix = suffixText;
                break;

            case 1:
                currentPrefix = prefixTextEnglish;
                currentSuffix = suffixTextEnglish;
                break;

            case 2:
                currentPrefix = prefixTextJapanese;
                currentSuffix = suffixTextJapanese;
                break;
        }
 
 
        // ----------------------------------------------------- 
        // 顯示 
        // ----------------------------------------------------- 
        // 
        // 例如： 
        // 
        // 中文：
        // 遊戲時間：02:05
        // 
        // English：
        // Game Time: 02:05
        // 
        // 日本語：
        // ゲーム時間：02:05
        // 
        // ----------------------------------------------------- 
 
        timeText.text = 
            currentPrefix + 
            minutes.ToString("00") + 
            ":" + 
            seconds.ToString("00") + 
            currentSuffix; 
    } 
}