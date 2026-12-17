using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class MotorEnemy : MonoBehaviour
{
	public float offsetX = 8f;
	private float newX;
	public GameObject bolide;
	public float z;
	private float randomX;
	public Rigidbody bol;
	public float motorZ = 30f;
	public float motorY;
	public float minRandomX = 2f;
	public float maxRandomX = 4f;

	public virtual void Start()
	{
		Vector3 p = transform.position;
		p.z = 20f;
		transform.position = p;
		bolide = GameObject.Find("Motor");
		transform.parent = null;
		StartCoroutine(MotorRandomX());
	}

	public virtual IEnumerator MotorRandomX()
	{
		while (true)
		{
			newX = bolide.transform.position.x + UnityEngine.Random.Range(-1, 1) * 5;
			if (newX != bolide.transform.position.x)
			{
				Vector3 p = transform.position;
				p.x = bolide.transform.position.x + UnityEngine.Random.Range(-2, 2) * 10;
				transform.position = p;
			}
			yield return new WaitForSeconds(UnityEngine.Random.Range(0.1f, 1f));
		}
	}

	public virtual void Update()
	{
		Vector3 p = transform.position;
		p.y = motorY;
		transform.position = p;
	}

	public virtual void FixedUpdate()
	{
		Vector3 ea = transform.eulerAngles;
		ea.z = 0f;
		transform.eulerAngles = ea;
	}

	public virtual void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawWireCube(transform.position, Vector3.one);
	}

	public virtual void Main() { }
}
