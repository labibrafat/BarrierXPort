using System;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class FPS : MonoBehaviour
{
	public float updateInterval;

	private float accum;

	private int frames;

	private float timeleft;

	public Text text;

	public FPS()
	{
		updateInterval = 0.5f;
	}

	public virtual void Start()
	{
		timeleft = updateInterval;
	}

	public virtual void Update()
	{
		timeleft -= Time.deltaTime / (0.001f + Time.timeScale);
		accum += Time.timeScale / Time.deltaTime;
		frames++;
		if (!(timeleft > 0f))
		{
			text.text = string.Empty + (accum / (float)frames).ToString("f2");
			timeleft = updateInterval;
			accum = 0f;
			frames = 0;
		}
	}

	public virtual void Main()
	{
	}
}
