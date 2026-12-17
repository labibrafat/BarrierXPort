using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class TimerScript : MonoBehaviour
{
	public GameObject UnityAnalytics_obj;
	[NonSerialized]
	public static float lvlTimer;
	[NonSerialized]
	public static int oldM;
	public string[] track_name;
	public AudioClip[] sounds;
	public Transform motor;
	private Transform t;
	public LineRenderer line;
	public TextMesh tMesh;
	public TextMesh info_tm;
	public Transform info_t;
	private bool timeWarp;
	public LensFlare lens;
	public Transform lens_t;
	private bool on;
	private int fSize;
	private bool openNewLevel;
	private int index;
	private float newRecord;
	private int stageInt;
	[NonSerialized]
	public static bool slowDown;
	private int minutes;
	private int seconds;
	private string s;
	private string m;
	private string text;
	private Vector3 screenPos;
	public AudioSource a;
	public AudioSource a_tut;
	public AudioSource a_15;
	public BarrierScript barrier_Script;
	public Camera cam;
	public Transform cam_box;
	public float time;
	private bool tutorial;
	public Text tut;
	public string[] creText;
	public GameObject enemy;
	public GameObject player;
	private int times;
	public Transform explode;
	[NonSerialized]
	public static float time_warp;
	private float blockedTimer;
	public string[] one;
	public string[] two;
	public string[] three;
	public string[] four;
	private string[] temp;
	public Image fire_button;
	public Text music_text;
	public Image music_bar;

	public virtual void Music()
	{
		int num = UnityEngine.Random.Range(0, sounds.Length);
		if (num == oldM)
			num = num + 1 != sounds.Length ? num + 1 : 0;
		a.clip = sounds[num];
		if (num == 1) a.time = 15f;
		a.Play();
		music_text.text = track_name[num];
		oldM = num;
	}

	public virtual void Music_Next()
	{
		int num;
		for (num = 0; num < sounds.Length && a.clip != sounds[num]; num++) { }
		num++;
		if (num >= sounds.Length) num = 0;
		a.clip = sounds[num];
		a.time = num == 1 ? 15f : 0f;
		a.pitch = 2f;
		a.Play();
		music_text.text = track_name[num];
		oldM = num;
	}

	public virtual IEnumerator Info_Tut(string new_text)
	{
		info_tm.text = new_text;
		Color col = info_tm.color; col.a = 0f; info_tm.color = col;
		on = true;
		yield return new WaitForSeconds(2.5f);
		on = false;
	}

	public virtual void StopInfo()
	{
		StopCoroutine("Info_Tut");
		info_tm.text = string.Empty;
		Color col = info_tm.color; col.a = 0f; info_tm.color = col;
		on = false;
		Time.timeScale = 1f;
	}

	public virtual void Start()
	{
		t = transform;
		index = TitleScript.levelIndex;
		UnityAnalytics_obj.SendMessage("Level_Unlocked", index);
		a.volume = 0f;
		lvlTimer = 0f;
		openNewLevel = false;
		times = 0;
		StopInfo();
		float num = PlayerPrefs.GetFloat("NewRecord" + index);
		if (num <= 1f)
		{
			StartCoroutine(New_Tutorial());
			return;
		}
		Music();
		Go();
	}

	public virtual void Next()
	{
		slowDown = false;
		StopInfo();
		StartCoroutine(Info_Tut("speed up!"));
		cam.fieldOfView = 160f;
		Vector3 cp = cam_box.position; cp.z = 2f; cam_box.position = cp;
		Time.timeScale = 0.05f;
		if (lvlTimer >= 30f && !openNewLevel)
		{
			openNewLevel = true;
			if (PlayerPrefs.GetInt("Progress Int") < index + 1 && PlayerPrefs.GetInt("Progress Int") < 7)
			{
				PlayerPrefs.SetInt("Progress Int", index + 1);
				if (index == 6)
					StartCoroutine(New_Credits());
			}
		}
		a_15.pitch = 0.5f + 0.1f * Mathf.FloorToInt(lvlTimer / 15f);
		a_15.Play();
		a.pitch = 0.25f;
		CameraScript.tc = new Color(0f, 0.25f, 1f);
		CameraScript.bc = Color.black;
		CameraScript.shakeMgt = 2.25f;
	}

	public virtual void Text()
	{
		minutes = Mathf.FloorToInt(lvlTimer);
		seconds = Mathf.FloorToInt(lvlTimer * 100f) - minutes * 100;
		s = seconds < 10 ? "0" : null;
		m = minutes < 10 ? "0" : null;
		text = m + minutes + ":" + s + seconds;
	}

	public virtual void Shake()
	{
		explode.position = motor.position;
		explode.GetComponent<ExplodeScript>().Boom();
		CameraScript.shakeMgt = 2f;
		CameraScript.bc = Color.blue;
	}

	public virtual void Update()
	{
		if (!CameraScript.on)
		{
			Vector2 ap = music_text.rectTransform.anchoredPosition;
			ap.x = 800f - music_text.rectTransform.sizeDelta.x / 2f - 16f;
			music_text.rectTransform.anchoredPosition = ap;
			music_bar.fillAmount = Mathf.Clamp01(a.time / a.clip.length);
		}
		Color col = info_tm.color;
		col.a = Mathf.MoveTowards(col.a, on ? 1 : 0, Time.unscaledDeltaTime * 5f);
		info_tm.color = col;
		Vector3 lp = info_t.localPosition;
		lp.y = Mathf.Lerp(lp.y, !on ? 0f : -1.5f, Time.unscaledDeltaTime * 2.5f);
		info_t.localPosition = lp;

		if (Input.GetKeyDown(KeyCode.Escape))
		{
			if (tutorial)
			{
				StopAllCoroutines();
				Go();
			}
			else if (!CarScript.dead)
			{
				player.SendMessage("Death");
			}
		}

		if (!CarScript.dead)
		{
			if (!tutorial) lvlTimer += Time.deltaTime;
			Text();
			a.pitch = (MotorScript.blocked || CarScript.dead || !CameraScript.on)
				? Mathf.Lerp(a.pitch, 0.5f, Time.unscaledDeltaTime * 5f)
				: Mathf.Lerp(a.pitch, 1f, Time.unscaledDeltaTime * 5f);

			if (CameraScript.on)
			{
				if (!MotorScript.blocked)
				{
					if (blockedTimer != 0f) blockedTimer = 0f;
					tMesh.text = text;
				}
				else
				{
					tMesh.text = "blocked";
				}
			}
			else
			{
				tMesh.text = string.Empty;
			}

			stageInt = Mathf.FloorToInt(lvlTimer / 15f);
			if ((stageInt != 0 && times != stageInt) || slowDown) Next();
			times = stageInt;

			line.SetPosition(0, t.position);
			line.SetPosition(1, lens_t.position);
			line.startWidth = 10f;
			line.endWidth = !CameraScript.on ? 10f : 0f;

			Vector3 tp = t.position;
			tp.x = Mathf.Lerp(tp.x, motor.position.x, Time.unscaledDeltaTime * 5f);
			t.position = tp;

			if (Time.timeScale > 0.75f)
			{
				if (timeWarp)
				{
					timeWarp = false;
					CameraScript.shakeMgt += 1.5f;
					CameraScript.bc = Color.blue;
				}
			}
			else if (!timeWarp)
			{
				timeWarp = true;
			}
		}
		else
		{
			if (times != 0) times = 0;
			tMesh.text = string.Empty;
			a.pitch = 0.5f;
			line.startWidth = 0f;
			line.endWidth = 0f;
		}

		if (time_warp <= 0f)
		{
			if (Time.timeScale < 1f)
				Time.timeScale = Mathf.MoveTowards(Time.timeScale, 1f, Time.unscaledDeltaTime);
		}
		else
		{
			Time.timeScale = Mathf.MoveTowards(Time.timeScale, 0.1f, Time.deltaTime * 4f);
			time_warp -= Time.unscaledDeltaTime / 5f;
		}

		a.volume = !CarScript.dead ? Mathf.Lerp(a.volume, 1f, Time.deltaTime * 10f) : 0.5f;
		lens.brightness = !CameraScript.on ? 0f : Mathf.Lerp(lens.brightness, 0.75f, Time.deltaTime);
		if (Time.frameCount % 30 == 0) GC.Collect();
	}

	public virtual IEnumerator New_Tutorial()
	{
		StopInfo();
		tut.gameObject.SetActive(true);
		if (index < 4)
		{
			if (index == 0)
			{
				a.clip = sounds[3];
				music_text.text = track_name[3];
				a.time = 0f;
				a.Play();
				oldM = sounds.Length - 1;
			}
			else
			{
				Music();
			}
			tutorial = true;
			tut.text = string.Empty;
			temp = index == 0 ? one : index == 1 ? two : index == 2 ? three : four;

			for (int n = 0; n < temp.Length; n++)
			{
				if (n == temp.Length - 1) a.Stop();
				else Shake();
				tut.text = string.Empty;

				for (int i = 0; i < temp[n].Length; i++)
				{
					tut.text += temp[n][i] == '\\' ? "\n" : temp[n][i].ToString();
					a_tut.pitch = UnityEngine.Random.Range(1.25f, 0.75f);
					a_tut.Play();
					if (index == 3 && n == 1)
					{
						Color fc = fire_button.color; fc.a = 1f; fire_button.color = fc;
					}
					yield return new WaitForSeconds(UnityEngine.Random.Range(0.15f, 0.05f));
				}
				yield return new WaitForSeconds(temp[n].Length / 15);
			}
			yield return new WaitForSeconds(1f);
			a.time = 0f;
			a.Play();
			Go();
		}
		else
		{
			Music();
			Go();
		}
	}

	public virtual IEnumerator New_Credits()
	{
		StopInfo();
		tMesh.text = string.Empty;
		info_tm.text = string.Empty;
		barrier_Script.Stop_All();
		Time.timeScale = 0f;
		tut.gameObject.SetActive(true);
		CameraScript.on = false;
		tutorial = true;
		a.Stop();
		Shake();
		yield return new WaitForSeconds(1.5f);

		tut.text = string.Empty;
		temp = creText;
		for (int n = 0; n < temp.Length; n++)
		{
			if (n == 0)
			{
				a.clip = sounds[sounds.Length - 2];
				music_text.text = track_name[sounds.Length - 2];
				Vector3 ap = music_text.rectTransform.anchoredPosition3D;
				ap.x = music_text.rectTransform.rect.width;
				music_text.rectTransform.anchoredPosition3D = ap;
				a.Play();
				oldM = sounds.Length - 1;
			}
			Shake();
			tut.text = string.Empty;
			for (int i = 0; i < temp[n].Length; i++)
			{
				tut.text += temp[n][i] == '\\' ? "\n" : temp[n][i].ToString();
				a_tut.pitch = UnityEngine.Random.Range(1.25f, 0.75f);
				a_tut.Play();
				yield return new WaitForSeconds(UnityEngine.Random.Range(0.15f, 0.05f));
			}
			yield return new WaitForSeconds(temp[n].Length / 15);
		}
		yield return new WaitForSeconds(5f);
		StartCoroutine(barrier_Script.Start_All());
		a.time = 0f;
		a.Play();
		Go();
	}

	public virtual void Go()
	{
		StopInfo();
		tut.gameObject.SetActive(false);
		Shake();
		tutorial = false;
		CameraScript.on = true;
		CameraScript.tc = Color.green;
		CameraScript.bc = Color.green / 2f;
		CameraScript.zAngle = 90f * Mathf.Sign(UnityEngine.Random.Range(-2, 2));
		CameraScript.shakeMgt = 2f;
		cam.fieldOfView = 160f;
		Vector3 cp = cam_box.position; cp.z = 10f; cam_box.position = cp;
	}

	public virtual void Main() { }
}
