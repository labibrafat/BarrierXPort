using UnityEngine;
using UnityEngine.UI;

public class MasterSoundScript : MonoBehaviour
{
	public Image img;

	public Sprite[] sprites;

	private void Start()
	{
		int num = PlayerPrefs.GetInt("GlobalVolume");
		AudioListener.volume = num;
		img.sprite = sprites[num];
	}

	public void SoundSwitcher()
	{
		if (AudioListener.volume == 1f)
		{
			AudioListener.volume = 0f;
			img.sprite = sprites[0];
			PlayerPrefs.SetInt("GlobalVolume", 0);
		}
		else
		{
			AudioListener.volume = 1f;
			img.sprite = sprites[1];
			PlayerPrefs.SetInt("GlobalVolume", 1);
		}
	}
}
