using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Level : MonoBehaviour
{
    // =========================================================
    // 語言設定
    // =========================================================

    [Header("Language Settings")]

    // 是否為原始 Level
    public bool isOriginal = true;

    // 0 = 中文
    // 1 = 英文
    // 2 = 日文
    [Range(0, 2)]
    public int languageType = 0;


    // 原始 Level 專用
    [Header("Language Level References")]

    public Level englishLevel;
    public Level japaneseLevel;


    // =========================================================
    // EXP 設定
    // =========================================================

    public List<int> expRequired = new List<int>()
    {
        100,
        250,
        450,
        700,
        1000
    };


    // =========================================================
    // 技能資料
    // =========================================================

    public List<SkillData> skills = new List<SkillData>();


    // =========================================================
    // 升級 UI
    // =========================================================

    public GameObject upgradeUI;


    [System.Serializable]
    public class SkillUI
    {
        public Image icon;
        public Text skillName;
        public Text description;
        public Button confirmButton;
    }


    public SkillUI[] skillUI = new SkillUI[3];


    private List<int> selectedSkills = new List<int>();


    // =========================================================
    // 取得目前語言的 Level
    // =========================================================

    private Level GetLanguageLevel()
    {
        // 如果自己不是原始 Level
        // 就直接使用自己
        if (!isOriginal)
        {
            return this;
        }


        switch (mizuki.language)
        {
            case 0:
                // 中文
                return this;

            case 1:
                // 英文
                if (englishLevel != null)
                    return englishLevel;
                break;

            case 2:
                // 日文
                if (japaneseLevel != null)
                    return japaneseLevel;
                break;
        }


        // 如果找不到語言 Level
        // 就使用原始中文
        return this;
    }


    // =========================================================
    // 偵測是否可以升級
    // =========================================================

    public void CheckLevelUp()
    {
        // 非原始 Level 不執行遊戲邏輯
        if (!isOriginal)
            return;


        if (mizuki.level >= expRequired.Count)
        {
            return;
        }


        if (mizuki.exp >= expRequired[mizuki.level])
        {
            LevelUp();
        }
    }


    public void WaveCompleted()
    {
        // 非原始 Level 不執行
        if (!isOriginal)
            return;

        LevelUp();
    }


    // =========================================================
    // 升級
    // =========================================================

    private void LevelUp()
    {
        mizuki.level++;

        Debug.Log("升級！目前 Level：" + mizuki.level);

        ShowSkillChoices();

        upgradeUI.SetActive(true);

        Time.timeScale = 0f;
    }


    // =========================================================
    // 抽取三個技能
    // =========================================================

    private void ShowSkillChoices()
    {
        selectedSkills.Clear();

        List<int> availableSkills = new List<int>();


        for (int i = 0; i < 7; i++)
        {
            int skillLevel = GetSkillLevel(i);

            if (skillLevel < 3)
            {
                availableSkills.Add(i);
            }
        }


        while (selectedSkills.Count < 3 && availableSkills.Count > 0)
        {
            int randomIndex = Random.Range(0, availableSkills.Count);

            selectedSkills.Add(availableSkills[randomIndex]);

            availableSkills.RemoveAt(randomIndex);
        }


        for (int i = 0; i < 3; i++)
        {
            if (i < selectedSkills.Count)
            {
                ShowSkill(i, selectedSkills[i]);

                skillUI[i].confirmButton.gameObject.SetActive(true);
            }
            else
            {
                skillUI[i].confirmButton.gameObject.SetActive(false);
            }
        }
    }


    // =========================================================
    // 顯示技能資料
    // =========================================================

    private void ShowSkill(int uiIndex, int skillIndex)
    {
        int currentLevel = GetSkillLevel(skillIndex);


        // ⭐ 根據目前語言取得 Level
        Level languageLevel = GetLanguageLevel();


        // ⭐ 從對應語言 Level 取得技能
        SkillData skill = languageLevel.skills[skillIndex];


        // =====================================================
        // 圖示
        // =====================================================

        skillUI[uiIndex].icon.sprite = skill.icon;


        // =====================================================
        // 名稱與說明
        // =====================================================

        SkillLevelData nextLevel =
            skill.levels[currentLevel + 1];


        skillUI[uiIndex].skillName.text =
            nextLevel.skillName;

        skillUI[uiIndex].description.text =
            nextLevel.description;


        // =====================================================
        // Button
        // =====================================================

        skillUI[uiIndex].confirmButton.onClick.RemoveAllListeners();


        int selectedSkill = skillIndex;


        skillUI[uiIndex].confirmButton.onClick.AddListener(
            () => ConfirmSkill(selectedSkill)
        );
    }


    // =========================================================
    // 玩家確認選擇
    // =========================================================

    private void ConfirmSkill(int skillIndex)
    {
        AddSkillLevel(skillIndex);


        Debug.Log(
            "選擇技能：" +
            skills[skillIndex].skillID +
            "，目前等級：" +
            GetSkillLevel(skillIndex)
        );


        upgradeUI.SetActive(false);

        Time.timeScale = 1f;
    }


    // =========================================================
    // 取得技能等級
    // =========================================================

    private int GetSkillLevel(int index)
    {
        switch (index)
        {
            case 0: return mizuki.att01;
            case 1: return mizuki.att02;
            case 2: return mizuki.att03;
            case 3: return mizuki.att04;
            case 4: return mizuki.att05;
            case 5: return mizuki.att06;
            case 6: return mizuki.att07;
        }

        return 0;
    }


    // =========================================================
    // 技能等級 +1
    // =========================================================

    private void AddSkillLevel(int index)
    {
        switch (index)
        {
            case 0:
                mizuki.att01++;
                break;

            case 1:
                mizuki.att02++;
                break;

            case 2:
                mizuki.att03++;
                break;

            case 3:
                mizuki.att04++;
                break;

            case 4:
                mizuki.att05++;
                break;

            case 5:
                mizuki.att06++;
                break;

            case 6:
                mizuki.att07++;
                break;
        }
    }
}