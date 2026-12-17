using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class TitleLine : MonoBehaviour
{
	public MeshFilter mf;
	private Mesh mesh;
	private Vector3[] vertices;

	public virtual void Start()
	{
		StartCoroutine(New());
	}

	public virtual IEnumerator New()
	{
		while (true)
		{
			mesh = mf.mesh;
			vertices = mesh.vertices;
			for (int i = 0; i < vertices.Length; i++)
				vertices[i].y = UnityEngine.Random.Range(0f, UnityEngine.Random.Range(-0.25f, 0.25f));
			mesh.vertices = vertices;
			mesh.RecalculateBounds();
			yield return new WaitForFixedUpdate();
		}
	}

	public virtual void Main() { }
}
