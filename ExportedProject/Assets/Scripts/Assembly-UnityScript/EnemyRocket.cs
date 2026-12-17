using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class EnemyRocket : MonoBehaviour
{
	public Transform target;
	public Transform t;
	public Rigidbody rb;
	public TrailRenderer tr;
	public AudioSource a;
	private float damping;
	public float speed = 5f;
	public AudioClip[] rocketSounds;
	public Transform explode;
	public Transform mark;
	private Vector3 targetPos;
	private bool follow;
	private float timer;
	private bool dead;

	public virtual void Start()
	{
		t.parent = null;
		mark.parent = null;
	}

	public virtual void OnEnable()
	{
		tr.time = 0f;
		rb.isKinematic = false;
		rb.useGravity = true;
		rb.velocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;
		damping = UnityEngine.Random.Range(8f, 12f);
		dead = false;
		follow = false;
		timer = 0f;
		speed = UnityEngine.Random.Range(75, 100);
		StartCoroutine(Activate());
	}

	public virtual IEnumerator Activate()
	{
		rb.AddForce(new Vector3(0f, UnityEngine.Random.Range(0.75f, 1.25f), UnityEngine.Random.Range(0.5f, 1f)) * 15f, ForceMode.Impulse);
		rb.AddTorque(Vector3.left * UnityEngine.Random.Range(250, 500));
		yield return new WaitForSeconds(1f);
		transform.rotation = Quaternion.identity;
		tr.time = 1f;
		rb.useGravity = false;
		rb.isKinematic = true;
		targetPos = target.position;
		targetPos.z = -1f;
		mark.position = new Vector3(targetPos.x, -1f, 1f);
		mark.gameObject.SetActive(true);
		mark.GetComponent<Animation>().Play();
		GetComponent<ParticleSystem>().Play();
		tr.time = 2f;
		follow = true;
	}

	public virtual void Update()
	{
		if (follow)
		{
			if (!dead && t.position.z < 0f)
				Death();
			damping += Time.deltaTime * 2.5f;
			t.Translate(Vector3.forward * Time.deltaTime * speed);
			Quaternion b = Quaternion.LookRotation(targetPos - t.position);
			t.rotation = Quaternion.Slerp(t.rotation, b, Time.deltaTime * damping);
		}
	}

	public virtual void PlaySound(int i)
	{
		a.clip = rocketSounds[i];
		a.pitch = UnityEngine.Random.Range(0.8f, 1.2f);
		a.Play();
	}

	public virtual void Death()
	{
		CameraScript.shakeMgt = 2f;
		int num = (int)(target.position.x - targetPos.x);
		if (Mathf.Abs(num) > 0)
			CameraScript.zAngle += UnityEngine.Random.Range(25, 75) * Mathf.Sign(num);
		if (num == 0 && Vector3.Distance(t.position, target.position) < 5f)
			CameraScript.player.gameObject.SendMessage("Death");
		dead = true;
		follow = false;
		explode.position = new Vector3(t.position.x, 0f, t.position.z);
		explode.GetComponent<ExplodeScript>().Boom();
		mark.gameObject.SetActive(false);
		gameObject.SetActive(false);
	}

	public virtual void OnDisable()
	{
		if (mark && mark.gameObject.activeInHierarchy)
			mark.gameObject.SetActive(false);
	}

	public virtual void Main() { }
}
