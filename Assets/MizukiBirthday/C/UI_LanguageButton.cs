using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_LanguageButton : MonoBehaviour
{
    [Header("語言設定")]

    // 是否使用指定語言
    // false = 正常循環切換
    // true = 直接切換到指定語言
    public bool useSpecifiedLanguage = false;

    // 指定語言
    // 0 = 中文
    // 1 = English
    // 2 = 日本語
    [Range(0, 2)]
    public int specifiedLanguage = 0;


    [Header("UI")]

    public Text languageText;


    // =========================================================
    // 切換語言
    // =========================================================

    public void ChangeLanguage()
    {
        // =====================================================
        // 如果開啟「指定語言」
        // =====================================================

        if (useSpecifiedLanguage)
        {
            mizuki.language = specifiedLanguage;
        }

        // =====================================================
        // 正常循環切換
        // 0 → 1 → 2 → 0
        // =====================================================

        else
        {
            mizuki.language++;

            if (mizuki.language >= 3)
            {
                mizuki.language = 0;
            }
        }


        // 更新按鈕文字
        //UpdateLanguageText();
    }


    // =========================================================
    // 更新語言文字
    // =========================================================

    public void UpdateLanguageText()
    {
		if(useSpecifiedLanguage)
		{
			return;
		}
        switch (mizuki.language)
        {
            case 0:
                languageText.text = "中文";
                break;

            case 1:
                languageText.text = "English";
                break;

            case 2:
                languageText.text = "日本語";
                break;

            default:
                mizuki.language = 0;
                languageText.text = "中文";
                break;
        }
    }


    // =========================================================
    // Unity
    // =========================================================

    private void Start()
    {
        UpdateLanguageText();
    }
}