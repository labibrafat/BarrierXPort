using System;
using UnityEngine;
using UnityEngine.EventSystems;

[Serializable]
public class MotorScript : MonoBehaviour
{
	private int sWidth;

	private int sHeight;

	private int startSpeed;

	[NonSerialized]
	public static float speed;

	private Transform player;

	public Transform cam_box;

	public Transform tr;

	public AudioSource a;

	public TimerScript ts;

	private int level_index;

	public float newSmooth;

	public int newH;

	private bool canMove;

	[NonSerialized]
	public static float engine;

	[NonSerialized]
	public static bool blocked;

	public AudioClip[] sSounds;

	private float wait_timer;

	public Touch t;

	[NonSerialized]
	public static float h;

	public MotorScript()
	{
		startSpeed = 65;
		newSmooth = 15f;
	}

	public virtual void Start()
	{
		player = tr.root;
		tr.parent = null;
		level_index = TitleScript.levelIndex;
		newH = 0;
		h = 0f;
		startSpeed += level_index * 5;
		speed = startSpeed;
		engine = 0f;
		blocked = false;
		int width = Screen.width;
		sWidth = Screen.width;
		sHeight = Screen.height;
	}

	public virtual void Blocked()
	{
		if (!CarScript.dead && CameraScript.on)
		{
			blocked = true;
			float z = Camera.main.transform.root.position.z - 10f;
			Vector3 position = Camera.main.transform.root.position;
			float num = (position.z = z);
			Vector3 vector = (Camera.main.transform.root.position = position);
			StartCoroutine_Auto(ts.Info_Tut("left + right"));
			a.pitch = 1f;
			a.clip = sSounds[0];
			a.loop = true;
			a.Play();
			CameraScript.shakeMgt = 3f;
			CameraScript.bColor = Color.blue;
		}
	}

	public virtual void Touch_Control()
	{
		if (Input.touchCount == 1)
		{
			Touch touch = default(Touch);
			touch = Input.GetTouch(0);
			if (CarScript.dead || blocked || EventSystem.current.IsPointerOverGameObject(touch.fingerId) || touch.phase != TouchPhase.Began || !canMove || blocked || Mathf.Abs(engine) >= 0.5f)
			{
				return;
			}
			if (!(touch.position.x <= (float)(sWidth / 2)))
			{
				TimerScript.time_warp = 0f;
				tr.Translate(Vector3.right * 10f, Space.World);
				CameraScript.zAngle = 90f;
				h = 1f;
				if (!(engine >= 0f) && !(CameraScript.shakeMgt <= 1f))
				{
					CameraScript.shakeMgt -= 0.75f;
				}
				engine++;
			}
			else
			{
				TimerScript.time_warp = 0f;
				tr.Translate(-Vector3.right * 10f, Space.World);
				CameraScript.zAngle = -90f;
				h = -1f;
				if (!(engine <= 0f) && !(CameraScript.shakeMgt <= 1f))
				{
					CameraScript.shakeMgt -= 0.75f;
				}
				engine += -1f;
			}
		}
		else
		{
			newH = 0;
		}
	}

	public virtual void Update()
	{
		if (level_index < 6)
		{
			speed = (float)(startSpeed + Mathf.FloorToInt(TimerScript.lvlTimer / 15f) * 5) + Mathf.Abs(engine) * 30f;
		}
		else
		{
			speed = (float)startSpeed + (float)Mathf.FloorToInt(TimerScript.lvlTimer / 15f) * 2.5f + Mathf.Abs(engine) * 30f;
		}
		if (!blocked && a.loop)
		{
			a.Stop();
		}
		if ((Input.GetButtonDown("Fire2") || Input.GetKeyDown(KeyCode.X)) && blocked)
		{
			blocked = false;
			float z = cam_box.position.z - 20f;
			Vector3 position = cam_box.position;
			float num = (position.z = z);
			Vector3 vector = (cam_box.position = position);
			CameraScript.bc = Color.blue;
			CameraScript.tc = Color.blue;
			CameraScript.shakeMgt = 2f;
			ts.StopInfo();
			a.loop = false;
			a.clip = sSounds[1];
			a.pitch = UnityEngine.Random.Range(0.75f, 1f);
			a.Play();
		}
		if (blocked && CarScript.dead)
		{
			blocked = false;
		}
		if (!(Mathf.Abs(tr.position.x - player.position.x) >= 5f))
		{
			canMove = true;
		}
		else
		{
			canMove = false;
		}
		if (Mathf.Sign(engine) != Mathf.Sign(h) && engine != 0f)
		{
			engine = 0f;
		}
		else
		{
			engine = Mathf.Lerp(engine, 0f, Time.deltaTime * 5f);
		}
		float z2 = h * 90f;
		Vector3 eulerAngles = tr.eulerAngles;
		float num2 = (eulerAngles.z = z2);
		Vector3 vector3 = (tr.eulerAngles = eulerAngles);
		h = Mathf.Lerp(h, newH, Time.deltaTime * 5f);
		if (CarScript.tablet)
		{
			Touch_Control();
		}
		else
		{
			if (!canMove || blocked || Mathf.Abs(engine) >= 0.5f)
			{
				return;
			}
			if (Input.GetKeyDown(KeyCode.LeftArrow))
			{
				h += -1f;
				TimerScript.time_warp = 0f;
				if (!(engine <= 0f) && !(CameraScript.shakeMgt <= 1f))
				{
					CameraScript.shakeMgt -= 0.25f;
				}
				engine += -1f;
				CameraScript.zAngle = 45f;
				tr.Translate(Vector3.left * 10f, Space.World);
			}
			if (Input.GetKeyDown(KeyCode.RightArrow))
			{
				h++;
				TimerScript.time_warp = 0f;
				if (!(engine >= 0f) && !(CameraScript.shakeMgt <= 1f))
				{
					CameraScript.shakeMgt -= 0.25f;
				}
				engine++;
				CameraScript.zAngle = -45f;
				tr.Translate(-Vector3.left * 10f, Space.World);
			}
		}
	}

	public virtual void Main()
	{
	}
}
