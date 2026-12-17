using System;
using System.Collections;
using UnityEngine;

[Serializable]
public class BarrierScript : MonoBehaviour
{
	private float x;
	public Transform motor;
	public Transform enemy;
	public AudioSource a;
	private int oldX;
	private int oldFirst;
	public Transform[] barriers;
	[NonSerialized]
	public static int enemyInt;
	private int enemyRate;
	private int index;
	private int eDelay;
	public TimerScript ts;
	[NonSerialized]
	public static bool playSound;
	private float z;
	private bool bStart;
	private bool eStart;

	public virtual void Start()
	{
		index = TitleScript.levelIndex;
		eDelay = index > 2 ? 1 : 61;
		enemyRate = 10;
		bStart = false;
		eStart = false;
		enemyInt = 0;
	}

	public virtual IEnumerator EnemySpawn()
	{
		StartCoroutine(ts.Info_Tut("be ready!"));
		while (true)
		{
			if (!CarScript.dead && CameraScript.on && !enemy.gameObject.activeInHierarchy)
			{
				playSound = true;
				enemy.gameObject.SetActive(true);
				CameraScript.target = enemy;
				enemy.position = new Vector3(motor.position.x + Mathf.Sign(UnityEngine.Random.Range(-2, 2)) * UnityEngine.Random.Range(10, 20), 0f, -5f);
				enemy.rotation = Quaternion.identity;
			}
			yield return new WaitForSeconds(UnityEngine.Random.Range(2.5f, 10f));
		}
	}

	public virtual IEnumerator BlockedTip()
	{
		motor.SendMessage("Blocked", true);
		yield return new WaitForSeconds(0.25f);
		PlayerPrefs.SetInt("BlockedTip", 0);
		Time.timeScale = 0.1f;
	}

	public virtual IEnumerator BarrierSpawn()
	{
		if (index == 0 && CameraScript.on)
		{
			TimerScript.time_warp = 2f;
			StartCoroutine(ts.Info_Tut("don't stay on the red lines"));
			barriers[0].position = new Vector3(motor.position.x, -1f, transform.position.z);
			barriers[0].rotation = Quaternion.identity;
			barriers[0].gameObject.SetActive(true);
			oldX = (int)barriers[0].position.x;
			yield return new WaitForSeconds(1f);
		}

		while (true)
		{
			if (!CarScript.dead)
			{
				z = transform.position.z;
				if (Mathf.Abs(MotorScript.engine) < 0.2f)
				{
					x = motor.transform.position.x;
				}
				else if (Mathf.Abs(MotorScript.engine) > 0.2f)
				{
					int newX = UnityEngine.Random.Range(0, 3) * 10;
					if (Mathf.Abs(MotorScript.engine) > 0.5f)
						newX += 10;
					x = motor.transform.position.x + newX * Mathf.Sign(MotorScript.h);
					z -= newX * 10;
				}
				else
				{
					x = motor.transform.position.x + UnityEngine.Random.Range(-3, 3) * 10;
				}

				if (index == 0 && PlayerPrefs.GetInt("BlockedTip") > 0 && TimerScript.lvlTimer > 5f)
					StartCoroutine(BlockedTip());

				int first;
				if (index != 0 && index != 3)
				{
					if (index == 2 || index == 5 || index == 6)
					{
						first = UnityEngine.Random.Range(0, barriers.Length);
						if (MotorScript.blocked && first == barriers.Length - 1)
							first = 0;
					}
					else if (!MotorScript.blocked)
					{
						first = UnityEngine.Random.Range(0, barriers.Length - 1);
					}
					else
					{
						first = 0;
					}
					if (oldFirst == first)
						first = UnityEngine.Random.Range(0, barriers.Length - 2);
				}
				else
				{
					first = UnityEngine.Random.Range(0, barriers.Length - 2);
				}

				oldFirst = first;
				if (first > 3)
				{
					if (first == 4 && barriers[5].gameObject.activeInHierarchy) first = 3;
					if (first == 5 && barriers[4].gameObject.activeInHierarchy) first = 3;
					if (!barriers[first].gameObject.activeInHierarchy && motor.position.x != oldX)
					{
						if (first == 4)
						{
							barriers[first].position = new Vector3(motor.position.x, -1f, z);
						}
						else if (first == 5)
						{
							x = motor.position.x + Mathf.Sign(UnityEngine.Random.Range(-1f, 1f)) * 10f;
							if (x == oldX)
								x += Mathf.Sign(motor.position.x - x) * 10f;
							barriers[first].position = new Vector3(x, -1f, z);
						}
						barriers[first].rotation = Quaternion.identity;
						barriers[first].gameObject.SetActive(true);
						oldX = (int)barriers[first].position.x;
					}
				}
				else
				{
					for (int i = 0; i < barriers.Length - 2; i++)
					{
						if (!barriers[i].gameObject.activeInHierarchy)
						{
							if (x == oldX)
								x += Mathf.Sign(UnityEngine.Random.Range(-1f, 1f)) * 10f;
							barriers[i].position = new Vector3(x, -1f, z);
							barriers[i].gameObject.SetActive(true);
							oldX = (int)barriers[i].position.x;
							break;
						}
					}
				}
			}
			yield return new WaitForSeconds(0.8f - 0.2f * MotorScript.speed / 45f);
		}
	}

	public virtual void Restart()
	{
		StopAllCoroutines();
		for (int i = 0; i < barriers.Length; i++)
			barriers[i].gameObject.SetActive(false);
		bStart = false;
		eStart = false;
	}

	public virtual void Stop_All()
	{
		StopAllCoroutines();
		eStart = false;
		bStart = false;
		for (int i = 0; i < barriers.Length; i++)
			barriers[i].gameObject.SetActive(false);
		if (enemy.gameObject.activeInHierarchy)
			enemy.SendMessage("Die");
	}

	public virtual IEnumerator Start_All()
	{
		if (!eStart && !bStart)
		{
			yield return new WaitForSeconds(1f);
			eStart = true;
			bStart = true;
			StartCoroutine(BarrierSpawn());
			StartCoroutine(EnemySpawn());
		}
	}

	public virtual void Update()
	{
		if (index != 6 || TimerScript.lvlTimer < 30f)
		{
			if (!bStart && TimerScript.lvlTimer > 0.5f)
			{
				bStart = true;
				StartCoroutine(BarrierSpawn());
			}
			if (!eStart && TimerScript.lvlTimer > eDelay)
			{
				eStart = true;
				StartCoroutine(EnemySpawn());
			}
		}
		if (playSound)
		{
			playSound = false;
			a.volume = UnityEngine.Random.Range(0.25f, 0.75f);
			a.pitch = UnityEngine.Random.Range(0.5f, 1f);
			a.Play();
		}
	}

	public virtual void Main() { }
}
