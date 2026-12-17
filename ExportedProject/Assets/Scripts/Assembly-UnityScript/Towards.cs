using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class Towards : MonoBehaviour
{
	public Transform player;
	public CarScript player_script;
	public MotorScript motor_script;
	private bool zero;
	private float dist;
	public bool sideBarrier;
	public bool trap;
	public Transform trapBroke;
	private int left;
	public Transform mark;
	public Transform t;
	public GameObject motor;

	public virtual void Start()
	{
		t.localScale = new Vector3(left, 0f, 1f);
		if (sideBarrier || trap)
		{
			mark = t.Find("Choice");
			mark.parent = null;
			Vector3 mp = mark.position; mp.y = 1f; mark.position = mp;
			mark.localScale = new Vector3(left, 1f, 1f);
		}
	}

	public virtual void OnEnable()
	{
		StartCoroutine(CheckZ());
		zero = false;
		left = (int)Mathf.Sign(UnityEngine.Random.Range(-2, 2));
		t.localScale = new Vector3(left, 0f, 1f);
		Vector3 new_scale = new Vector3(left, UnityEngine.Random.Range(1f, 3f), 1f);
		if (gameObject.activeInHierarchy)
			StartCoroutine(Scaled(new_scale));

		if (sideBarrier || trap)
		{
			mark.gameObject.SetActive(true);
			Vector3 mp = mark.position; mp.z = 5f; mp.x = t.position.x; mark.position = mp;
			mark.localScale = new Vector3(left, 1f, 1f);
			mark.GetComponent<AudioSource>().pitch = UnityEngine.Random.Range(0.45f, 1f);
			CameraScript.target = mark;
		}
	}

	public virtual IEnumerator Scaled(Vector3 new_scale)
	{
		while (t.localScale.y != new_scale.y)
		{
			Vector3 ls = t.localScale;
			ls.y = Mathf.MoveTowards(ls.y, new_scale.y, Time.deltaTime * 5f);
			t.localScale = ls;
			yield return null;
		}
	}

	public virtual void OnDisable()
	{
		StopAllCoroutines();
		if (mark && (sideBarrier || trap))
			mark.gameObject.SetActive(false);
	}

	public virtual IEnumerator CheckZ()
	{
		while (true)
		{
			if (t.position.z < -25f)
				gameObject.SetActive(false);
			yield return new WaitForSeconds(1f);
		}
	}

	public virtual void Update()
	{
		t.Translate(-Vector3.forward * Time.deltaTime * MotorScript.speed * 12f);
		if (zero || t.position.z >= -5f) return;

		zero = true;
		if (sideBarrier || trap)
		{
			mark.gameObject.SetActive(false);
			if (CameraScript.target == mark)
				CameraScript.target = CameraScript.player;
		}

		if (!CarScript.dead)
		{
			dist = player.position.x - t.position.x;
			if (!trap)
			{
				if (Mathf.Abs(dist) < 5f)
				{
					player_script.StartCoroutine("Death");
					gameObject.SetActive(false);
				}
				else if (Mathf.Abs(dist) < 10.5f)
				{
					if (Time.timeScale == 1f) CameraScript.bc = Color.blue;
					CameraScript.shakeMgt = UnityEngine.Random.Range(1f, 2f);
					CameraScript.zAngle = UnityEngine.Random.Range(60, 90) * Mathf.Sign(dist);
					BarrierScript.playSound = true;
				}
				if (!sideBarrier) return;

				if (!MotorScript.blocked && ((left == 1 && dist < 5f) || (left == -1 && dist > -5f)))
				{
					motor_script.Blocked();
					CameraScript.bc = Color.red;
					CameraScript.zAngle = 90f * Mathf.Sign(dist);
					return;
				}
				CameraScript.bc = Color.blue;
				CameraScript.tc = Color.blue;
				CameraScript.shakeMgt = UnityEngine.Random.Range(1.5f, 1.75f);
				CameraScript.zAngle = 135f * Mathf.Sign(dist);
				BarrierScript.playSound = true;
			}
			else if (Mathf.Abs(dist) < 7.5f)
			{
				BarrierScript.playSound = true;
				player.GetComponent<ParticleSystem>().Play();
				Camera.main.fieldOfView = 140f;
				CameraScript.bc = Color.blue;
				CameraScript.tc = Color.green / UnityEngine.Random.Range(1.5f, 2f);
				trapBroke.transform.position = new Vector3(t.position.x, 1f, 0f);
				trapBroke.GetComponent<ExplodeScript>().Boom();
				CameraScript.shakeMgt = 3f;
				CameraScript.zAngle = UnityEngine.Random.Range(-90, 90);
			}
			else if (!MotorScript.blocked)
			{
				motor_script.Blocked();
				CameraScript.bc = Color.red;
			}
		}
		else if (mark)
		{
			mark.gameObject.SetActive(false);
		}
	}

	public virtual void Main() { }
}
