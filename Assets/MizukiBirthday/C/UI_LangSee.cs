using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UI_LangSee : MonoBehaviour
{
    // 0 = 中文
	// 1 = English
	// 2 = 日本語

	[Header("文字設定")]
	public bool useText = false;
	public Text text;
	
	[TextArea(3, 10)]
	public string[] texts = new string[3];


	[Header("圖片設定")]
	public bool useImage = false;
	public Image image;

	public Sprite[] images = new Sprite[3];


	void Start()
	{
		UpdateLanguage();
	}


	public void UpdateLanguage()
	{
		int language = mizuki.language;

		// 防止語言數值超出範圍
		if (language < 0 || language >= 3)
		{
			language = 0;
		}


		// =========================
		// 文字
		// =========================

		if (useText && text != null)
		{
			text.text = texts[language];
		}


		// =========================
		// 圖片
		// =========================

		if (useImage && image != null)
		{
			image.sprite = images[language];
		}
	}
}
