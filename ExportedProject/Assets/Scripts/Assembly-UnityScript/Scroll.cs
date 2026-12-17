using System;
using UnityEngine;

[Serializable]
public class Scroll : MonoBehaviour
{
	private Transform t;

	private Transform root;

	public virtual void Start()
	{
		t = transform;
		root = t.root;
		t.parent = null;
	}

	public virtual void FixedUpdate()
	{
		if ((bool)root)
		{
			float x = root.position.x;
			Vector3 position = t.position;
			float num = (position.x = x);
			Vector3 vector = (t.position = position);
		}
		else
		{
			UnityEngine.Object.Destroy(gameObject);
		}
	}

	public virtual void Main()
	{
	}
}
