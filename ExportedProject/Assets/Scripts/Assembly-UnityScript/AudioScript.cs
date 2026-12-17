using System;
using UnityEngine;

[Serializable]
public class AudioScript : MonoBehaviour
{
	public virtual void OnEnable()
	{
		GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.5f, 1f);
		GetComponent<AudioSource>().volume = UnityEngine.Random.Range(0.8f, 1f);
		GetComponent<AudioSource>().Play();
	}

	public virtual void Update()
	{
	}

	public virtual void Main()
	{
	}
}
