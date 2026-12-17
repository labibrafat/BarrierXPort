using System;
using UnityEngine;

[Serializable]
public class Horz : MonoBehaviour
{
	public Mesh mesh;

	public Vector3[] vertices;

	public virtual void Start()
	{
		mesh = ((MeshFilter)GetComponent(typeof(MeshFilter))).mesh;
		vertices = mesh.vertices;
	}

	public virtual void FixedUpdate()
	{
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i].y = UnityEngine.Random.Range(-2f, 2f) + UnityEngine.Random.Range(0f, CameraScript.shakeMgt * 10f);
		}
		mesh.vertices = vertices;
		mesh.RecalculateBounds();
	}

	public virtual void Main()
	{
	}
}
