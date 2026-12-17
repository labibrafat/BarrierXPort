using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class Enemy : MonoBehaviour
{
	public Transform motor;
	private float strafeDir;
	private int newStrafeDir;
	public Transform t;
	public Rigidbody rb;
	public AudioSource a;
	private int index;
	private Vector3 rPose;
	public Transform[] rockets;
	private bool dead;
	public Transform target;
	public AudioClip[] enemySounds;

	public virtual void Start()
	{
		dead = false;
		index = TitleScript.levelIndex;
		for (int i = 0; i < rockets.Length; i++)
			rockets[i].parent = null;
	}

	public virtual void OnEnable()
	{
		dead = false;
		StartCoroutine(Rocket());
		rb.velocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;
		rb.useGravity = false;
		t.rotation = Quaternion.identity;
		Vector3 p = t.position;
		p.x = UnityEngine.Random.Range(-20, 20);
		t.position = p;
	}

	public virtual IEnumerator Rocket()
	{
		yield return new WaitForSeconds(UnityEngine.Random.Range(0.25f, 2.5f));
		if (CameraScript.target == t)
			CameraScript.target = CameraScript.player;

		while (!dead)
		{
			Transform oldMotor = null;
			if (!CarScript.dead && CameraScript.on && t.position.z > 5f && CameraScript.target.tag != "Rocket")
			{
				for (int i = 0; i < rockets.Length; i++)
				{
					if (!rockets[i].gameObject.activeInHierarchy && oldMotor != target.transform)
					{
						CameraScript.shakeMgt = 2f;
						CameraScript.bc = Color.red;
						rPose = t.position;
						rPose.y += 1f;
						rockets[i].gameObject.SetActive(true);
						rockets[i].position = rPose;
						rockets[i].rotation = Quaternion.identity;
						oldMotor = target.transform;
						yield return new WaitForSeconds(UnityEngine.Random.Range(0.1f, 1f));
					}
				}
			}
			yield return new WaitForSeconds(7f / (index + 0.01f));
		}
	}

	public virtual void Die()
	{
		if (dead) return;
		dead = true;
		GetComponent<ParticleSystem>().Play();
		rb.useGravity = true;
		rb.freezeRotation = false;
		rb.velocity = new Vector3(0f, 5f, 80f);
		Vector3 av = rb.angularVelocity;
		av.x = UnityEngine.Random.Range(-180, 180);
		rb.angularVelocity = av;
		for (int i = 0; i < rockets.Length; i++)
			rockets[i].gameObject.SetActive(false);
		if (CameraScript.on)
		{
			CameraScript.bc = Color.green;
			CameraScript.shakeMgt = 3f;
		}
		a.pitch = UnityEngine.Random.Range(0.5f, 1f);
		a.volume = UnityEngine.Random.Range(0.75f, 1f);
		a.Play();
		if (Mathf.Abs(motor.position.x - t.position.x) < 25f)
		{
			CameraScript.target = t;
			Time.timeScale = 0.1f;
		}
		if (!CarScript.dead)
			PlayerPrefs.SetInt("Enemy", PlayerPrefs.GetInt("Enemy") + 1);
	}

	public virtual void OnDisable()
	{
		Time.timeScale = 1f;
	}

	public virtual void FixedUpdate()
	{
		if (!dead)
		{
			Vector3 v = rb.velocity;
			v.x = strafeDir * 150f;
			v.y = Mathf.Lerp(v.y, 0f, Time.deltaTime * 10f);
			rb.velocity = v;
			rb.angularVelocity = Vector3.Lerp(rb.angularVelocity, Vector3.zero, Time.deltaTime * 10f);
		}
		else
		{
			rb.AddForce(Vector3.back * 500f * Time.deltaTime, ForceMode.VelocityChange);
		}
	}

	public virtual void Update()
	{
		if (!dead)
		{
			Vector3 p = t.position;
			p.y = Mathf.Lerp(p.y, 1f, Time.deltaTime * 5f);
			p.z = Mathf.Lerp(p.z, motor.position.z, Time.deltaTime * 2.5f);
			t.position = p;
			Vector3 ea = t.eulerAngles;
			ea.z = Mathf.LerpAngle(ea.z, newStrafeDir * 45, Time.deltaTime);
			t.eulerAngles = ea;
			newStrafeDir = (int)Mathf.Sign(motor.position.x - t.position.x);
			strafeDir = Mathf.Lerp(strafeDir, newStrafeDir, Time.deltaTime * 0.5f);
		}
		else if (t.position.z < -25f)
		{
			gameObject.SetActive(false);
		}
	}

	public virtual void Main() { }
}
