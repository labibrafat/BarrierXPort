using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class CarScript : MonoBehaviour
{
	public Transform motor;
	private float smooth;
	[NonSerialized]
	public static bool dead;
	public GameObject rocketPrefab;
	private Vector3 rPose;
	[NonSerialized]
	public static bool tablet;
	public AudioSource a;
	public Transform tr;
	public MeshRenderer mr;
	public Transform[] rockets;
	public Transform explode;
	public Transform car_pieces;
	public BarrierScript bs;
	public GameObject crash_cam;
	public TimerScript ts;
	[NonSerialized]
	public static bool enemyAhead;
	private ParticleSystem p;
	public ParticleSystem p_01;
	public ParticleSystem p_02;
	private GameObject ground;
	public Color[] colors;
	private Color particleColor;
	public GameObject target;
	private Transform target_t;
	public Image rocket_img;
	public CanvasGroup rocket_cg;
	public int sign;

	public virtual void Start()
	{
		TimerScript.lvlTimer = 0f;
		target_t = target.transform;
		ground = GameObject.Find("Ground");
		smooth = 5f;
		dead = false;
		tablet = false;
		particleColor = colors[TitleScript.levelIndex];
		p = GetComponent<ParticleSystem>();
		var m1 = p_01.main; m1.startColor = particleColor;
		var m2 = p_02.main; m2.startColor = particleColor;
		for (int i = 0; i < rockets.Length; i++)
		{
			rockets[i].gameObject.SetActive(false);
			rockets[i].parent = null;
		}
	}

	public virtual void Rocket()
	{
		if (MotorScript.blocked) return;
		Color c = rocket_img.color;
		c.a = 0.5f;
		rocket_img.color = c;
		rPose = tr.position;
		rPose.y++;
		CameraScript.shakeMgt = 1.5f;
		CameraScript.bc = Color.blue;
		CameraScript.tc = Color.blue;
		for (int i = 0; i < rockets.Length; i++)
		{
			if (!rockets[i].gameObject.activeInHierarchy)
			{
				rockets[i].gameObject.SetActive(true);
				rockets[i].position = rPose;
				rockets[i].rotation = Quaternion.identity;
				break;
			}
		}
	}

	public virtual void Restart()
	{
		TimerScript.lvlTimer = 0f;
		MotorScript.blocked = false;
		dead = false;
		bs.Restart();
		explode.position = transform.position;
		explode.SendMessage("Boom");
		p.Play();
	}

	public virtual IEnumerator Death()
	{
		if (!dead && CameraScript.on)
		{
			dead = true;
			int deathCount = PlayerPrefs.GetInt("Death") + 1;
			PlayerPrefs.SetInt("Death", deathCount);
			ts.StopInfo();
			a.pitch = UnityEngine.Random.Range(0.5f, 1f);
			a.volume = UnityEngine.Random.Range(0.9f, 1f);
			a.Play();
			p.Play();
			CameraScript.shakeMgt = 2f;
			CameraScript.zAngle = 90f;
			CameraScript.bc = new Color(UnityEngine.Random.Range(1f, 0.75f), 0f, UnityEngine.Random.Range(0f, 0.25f));
			CameraScript.tc = new Color(UnityEngine.Random.Range(1f, 0.75f), 0f, UnityEngine.Random.Range(0f, 0.25f));
			Time.timeScale = 0.05f;
			explode.position = transform.position;
			explode.SendMessage("Boom");
			car_pieces.position = tr.position;
			car_pieces.SendMessage("Boom");
			Vector3 cp = Camera.main.transform.root.position;
			cp.z -= 10f;
			Camera.main.transform.root.position = cp;
			mr.enabled = false;
			yield return new WaitForSeconds(0.1f);
			if (ground.activeInHierarchy) ground.SetActive(false);
			mr.enabled = false;
			CameraScript.on = false;
			p.Play();
			if (target.activeInHierarchy) target.SendMessage("Die");
			crash_cam.SetActive(true);
		}
	}

	public virtual void Update()
	{
		if (Input.GetKeyDown(KeyCode.UpArrow))
			Rocket();

		if (!dead && target.activeInHierarchy && !MotorScript.blocked && CameraScript.on)
		{
			Color c = rocket_img.color;
			c.a = Mathf.MoveTowards(c.a, 1f, Time.unscaledDeltaTime * 5f);
			rocket_img.color = c;
			rocket_cg.interactable = true;
			rocket_cg.blocksRaycasts = true;
		}
		else
		{
			Color c = rocket_img.color;
			c.a = Mathf.MoveTowards(c.a, 0f, Time.unscaledDeltaTime * 5f);
			rocket_img.color = c;
			rocket_cg.interactable = false;
			rocket_cg.blocksRaycasts = false;
		}

		if (!tablet && Input.touchCount > 0)
			tablet = true;

		if (!dead)
		{
			if (!ground.activeInHierarchy)
			{
				ground.SetActive(true);
				mr.enabled = true;
			}
			tr.rotation = Quaternion.Lerp(tr.rotation, motor.rotation, Time.deltaTime * 15f);
			tr.position = Vector3.Lerp(tr.position, motor.position, Time.unscaledDeltaTime * 15f);
		}
	}

	public virtual void Main() { }
}
