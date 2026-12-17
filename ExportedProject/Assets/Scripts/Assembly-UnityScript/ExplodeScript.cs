using System;
using UnityEngine;

[Serializable]
public class ExplodeScript : MonoBehaviour
{
	public AudioSource a;

	public ParticleSystem p;

	public virtual void Boom()
	{
		a.pitch = UnityEngine.Random.Range(0.75f, 1.25f);
		a.volume = UnityEngine.Random.Range(0.75f, 1f);
		a.Play();
		p.Emit(5);
	}

	public virtual void Main()
	{
	}
}
