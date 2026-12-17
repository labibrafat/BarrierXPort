using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class RocketScript : MonoBehaviour
{
	public Transform target;
	public float damping;
	public int speed;
	public AudioSource a;
	public AudioClip[] rocketSounds;
	public Transform explode;
	public Transform t;
	public Rigidbody rb;
	public TrailRenderer tr;
	private bool follow;
	private float timer;

	public virtual void OnEnable()
	{
		follow = false;
		tr.time = 0f;
		tr.endWidth = UnityEngine.Random.Range(2.5f, 5f);
		rb.velocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;
		timer = 0f;
		damping = UnityEngine.Random.Range(1, 10);
		speed = UnityEngine.Random.Range(40, 50);
		StartCoroutine(Activate());
	}

	public virtual IEnumerator Activate()
	{
		yield return null;
		PlaySound(0);
		rb.AddForce(new Vector3(UnityEngine.Random.Range(-10, 10), 7.5f, UnityEngine.Random.Range(1f, 2.5f)), ForceMode.Impulse);
		rb.AddTorque(Vector3.one * UnityEngine.Random.Range(-360, 360), ForceMode.VelocityChange);
		yield return new WaitForSeconds(UnityEngine.Random.Range(0.75f, 1f));
		if (!target.gameObject.activeInHierarchy)
		{
			RocketDeath();
		}
		else
		{
			tr.time = 1f;
			follow = true;
			PlaySound(1);
			GetComponent<ParticleSystem>().Play();
			rb.velocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;
		}
	}

	public virtual void Update()
	{
		if (follow)
		{
			timer += Time.deltaTime;
			damping += Time.deltaTime * 10f;
			t.Translate(Vector3.forward * Time.deltaTime * speed);
			if (target)
			{
				Quaternion b = Quaternion.LookRotation(target.position - t.position);
				t.rotation = Quaternion.Slerp(t.rotation, b, Time.deltaTime * damping);
			}
		}
		if (timer > 2.5f || target.position.z < 5f)
			RocketDeath();
	}

	public virtual void PlaySound(int i)
	{
		a.clip = rocketSounds[i];
		a.pitch = UnityEngine.Random.Range(0.75f, 1.1f);
		a.Play();
	}

	public virtual void OnCollisionEnter(Collision c)
	{
		if (c.transform.root.tag == "Enemy")
		{
			c.transform.root.SendMessage("Die");
			RocketDeath();
		}
		else if (c.transform.root.tag == "Rock")
		{
			RocketDeath();
		}
	}

	public virtual void RocketDeath()
	{
		explode.position = new Vector3(t.position.x, 1f, t.position.z);
		explode.GetComponent<ExplodeScript>().Boom();
		follow = false;
		timer = 0f;
		gameObject.SetActive(false);
	}

	public virtual void Main() { }
}
