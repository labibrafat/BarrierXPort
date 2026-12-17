using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[Serializable]
public class BridgeScriptNew : MonoBehaviour
{
	[NonSerialized]
	public static bool once;
	private int index;
	public Camera c;
	public Image img;
	public Text txt;
	public Sprite pinkapp_logo;
	public Color pinkapp_color;
	public Sprite noclip_logo;
	public string[] texts;

	public virtual void Start()
	{
		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 60;
		if (!once && TitleScript.levelIndex <= 0)
		{
			once = true;
			index = -1;
			StartCoroutine(Intro());
			return;
		}
		index = TitleScript.levelIndex;
		if (index != -1)
			SceneManager.LoadSceneAsync("S01");
		else
			SceneManager.LoadSceneAsync("Title");
	}

	public virtual IEnumerator Intro()
	{
		PlayerPrefs.SetInt("GlobalVolume", 1);
		AudioListener.volume = 1f;
		c.backgroundColor = pinkapp_color;
		yield return StartCoroutine(Image_Blink(pinkapp_logo));
		c.backgroundColor = Color.black;
		yield return StartCoroutine(Image_Blink(noclip_logo));

		int ad = PlayerPrefs.GetInt("AD_int");
		if (PlayerPrefs.GetFloat("NewRecord0") == 0f)
		{
			if (ad != -99) PlayerPrefs.SetInt("AD_int", 10);
			for (int i = 0; i < texts.Length; i++)
				yield return StartCoroutine(Text_Blink(texts[i]));
		}
		else if (ad != -99)
		{
			PlayerPrefs.SetInt("AD_int", 5);
		}
		BroadcastMessage("Sign_In");
	}

	public virtual IEnumerator Image_Blink(Sprite new_sprite)
	{
		img.sprite = new_sprite;
		while (img.color.a != 1f)
		{
			Color col = img.color;
			col.a = Mathf.MoveTowards(col.a, 1f, Time.deltaTime * 2.5f);
			img.color = col;
			yield return null;
		}
		yield return new WaitForSeconds(1.5f);
		while (img.color.a != 0f)
		{
			Color col = img.color;
			col.a = Mathf.MoveTowards(col.a, 0f, Time.deltaTime * 2.5f);
			img.color = col;
			yield return null;
		}
	}

	public virtual IEnumerator Text_Blink(string new_text)
	{
		txt.text = new_text;
		while (txt.color.a != 1f)
		{
			Color col = txt.color;
			col.a = Mathf.MoveTowards(col.a, 1f, Time.deltaTime * 2.5f);
			txt.color = col;
			yield return null;
		}
		yield return new WaitForSeconds(2.5f);
		while (txt.color.a != 0f)
		{
			Color col = txt.color;
			col.a = Mathf.MoveTowards(col.a, 0f, Time.deltaTime * 2.5f);
			txt.color = col;
			yield return null;
		}
	}

	public virtual IEnumerator Logo_End()
	{
		yield return SceneManager.LoadSceneAsync("Title");
	}

	public virtual void Main() { }
}
