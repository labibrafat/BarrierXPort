using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[Serializable]
public class Crashed : MonoBehaviour
{
	public TimerScript timer_script;
	public CameraScript cam_script;
	public CarScript player_script;
	public Transform[] letters;
	public Renderer[] rend;
	public TextMesh textMesh;
	public Transform textMesh_t;
	public Transform t;
	public Camera c;
	public AudioSource a;
	public AudioSource a_sparks;
	public AudioSource music;
	public GameObject push;
	private float s_height;
	private float ar;
	public Button noads_button;
	public bool music_ui;
	public CanvasGroup music_cg;
	private float old_time;
	private float new_time;
	private int current;
	private bool newRec;
	public AudioClip[] sounds;
	public int selected;
	public TimerScript ts;
	private int i;
	private Vector3 shakeV;
	private float shakeMgt;
	private int y;
	public Transform sparks;
	public int newrec_int;
	private string recordName;
	public Color redColor;
	private int blinked;
	private RaycastHit hit;
	private bool wait;
	private float wait_timer;
	private bool off;
	private Vector3 offset;
	private float xOffset;
	private float yOffset;
	public int ad_counter;
	private bool with_intro;
	public Transform timer;
	private float x;
	private float newFOV;
	private string newText;
	private int newZ;
	public float zRandom;
	public float rec_float;
	private float g_float;
	public Transform t_ac;
	public CanvasGroup cg;
	public CanvasGroup cg_side;
	public TextMesh tm;
	public ParticleSystem ps;
	public ParticleSystem nr_ps;
	public Image[] top_icons;
	public Text[] top_labels;
	public int top_alpha;
	public int side_alpha;
	public float rect_x;

	public virtual void Start()
	{
		s_height = Screen.height;
		current = TitleScript.levelIndex;
		Refresh_Top_Menu();
	}

	public virtual void NO_ADS()
	{
		PlayerPrefs.SetInt("AD_int", -99);
		Refresh_Top_Menu();
	}

	public virtual void Music()
	{
		if (!music_ui)
		{
			top_labels[3].text = "next";
			music_ui = true;
			StartCoroutine(Music_Alpha());
		}
		else
		{
			ts.Music_Next();
			music_cg.alpha = 0f;
			StartCoroutine(Music_Alpha());
		}
	}

	public virtual IEnumerator Music_Alpha()
	{
		while (music_cg.alpha != 1f)
		{
			music_cg.alpha = Mathf.MoveTowards(music_cg.alpha, 1f, Time.deltaTime * 5f);
			yield return null;
		}
	}

	public virtual void Refresh_Top_Menu()
	{
		int num = PlayerPrefs.GetInt("AD_int");
		Color c1 = current > 3 ? Color.gray / 2f : Color.gray;
		top_icons[1].color = c1;
		top_labels[1].color = c1;

		Color c2 = num != -99 ? Color.gray : Color.gray / 2f;
		top_icons[2].color = c2;
		top_labels[2].color = c2;
		top_icons[0].color = c2;
		top_labels[0].color = c2;
	}

	public virtual void PlaySound(int index)
	{
		a.clip = sounds[index];
		a.volume = UnityEngine.Random.Range(0.75f, 1f);
		a.pitch = UnityEngine.Random.Range(0.85f, 1f);
		a.Play();
	}

	public virtual void Leaderboard()
	{
		BroadcastMessage("Show_Leaderboard", selected);
	}

	public virtual void OnEnable()
	{
		t = transform;
		c = GetComponent<Camera>();
		ar = 1.2f - Mathf.Clamp01(Screen.width * 1f / Screen.height - 1.3f) / 2f;
		newrec_int = 0;
		current = TitleScript.levelIndex;
		recordName = "NewRecord" + current;
		old_time = PlayerPrefs.GetFloat(recordName);
		new_time = TimerScript.lvlTimer;
		if (old_time <= new_time)
			PlayerPrefs.SetFloat(recordName, new_time);
		BroadcastMessage("Check_All");
		blinked = -1;
		PlaySound(0);
		zRandom = UnityEngine.Random.Range(-5f, 5f);
		for (i = 0; i < letters.Length; i++)
		{
			letters[i].eulerAngles = new Vector3(0f, 180f, 0f);
			Color col1 = rend[i].materials[1].color; col1.a = 1f; rend[i].materials[1].color = col1;
			Color col0 = rend[i].materials[0].color; col0.a = 1f; rend[i].materials[0].color = col0;
		}
		Crash();
	}

	public virtual void OnDisable()
	{
		c.orthographicSize = 0.1f;
		StopAllCoroutines();
	}

	public virtual void Crash()
	{
		wait = true;
		Refresh_Top_Menu();
		TimerScript.time_warp = 0f;
		Time.timeScale = 1f;
		top_labels[3].text = "music";
		music_ui = false;
		music_cg.alpha = 0f;
		newRec = false;
		PlayerScore();
		Time.timeScale = 1f;
		newFOV = 0.1f;
		Color tc = textMesh.color; tc.a = 1f; textMesh.color = tc;
		c.orthographicSize = 0.1f;
		TitleScript.progressInt = PlayerPrefs.GetInt("Progress Int");
		shakeMgt = 1.5f;
		for (i = 0; i < letters.Length; i++)
		{
			rend[i].materials[1].color = Color.clear;
			rend[i].materials[0].color = !newRec ? Color.white : Color.green;
		}
		for (i = 0; i < letters.Length; i++)
		{
			PlaySound(UnityEngine.Random.Range(0, 2));
			xOffset = UnityEngine.Random.Range(-5, 5);
			yOffset = UnityEngine.Random.Range(-5, 5);
			offset = new Vector3(xOffset, yOffset, 0f);
			letters[i].eulerAngles = new Vector3(0f, 180f, 0f) + offset;
			Vector3 lp = letters[i].localPosition;
			lp.y = UnityEngine.Random.Range(0.5f, 0.55f);
			letters[i].localPosition = lp;
		}
		off = false;
		StartCoroutine(Refresh());
	}

	public virtual IEnumerator Refresh()
	{
		wait = true;
		Side_Menu(false);
		textMesh.text = string.Empty;
		newFOV = ar;
		PlayerScore();
		a_sparks.pitch = UnityEngine.Random.Range(0.75f, 1.25f);
		a_sparks.Play();
		sparks.GetComponent<ParticleSystem>().Play();
		x = 0f;
		shakeMgt = UnityEngine.Random.Range(0.75f, 1.25f);
		zRandom = UnityEngine.Random.Range(-5f, 5f);

		for (i = 0; i < letters.Length; i++)
		{
			PlaySound(UnityEngine.Random.Range(0, 2));
			xOffset = Mathf.Sign(UnityEngine.Random.Range(-1, 1)) * UnityEngine.Random.Range(10, 20);
			yOffset = Mathf.Sign(UnityEngine.Random.Range(-1, 1)) * UnityEngine.Random.Range(10, 20);
			offset = new Vector3(xOffset, yOffset, 0f);
			rend[i].materials[1].color = Color.white;
			if (newRec) rend[i].materials[0].color = Color.green;
			else letters[i].eulerAngles = new Vector3(0f, 180f, 0f);

			Vector3 lp = letters[i].localPosition;
			lp.y = UnityEngine.Random.Range(0.5f, 0.55f);
			letters[i].localPosition = lp;

			yield return new WaitForSeconds(0.05f);

			letters[i].eulerAngles = new Vector3(0f, 180f, 0f) + offset;
			rend[i].materials[1].color = Color.white;
			if (i <= TitleScript.progressInt)
			{
				float r = PlayerPrefs.GetFloat("NewRecord" + i);
				if (r > 30f && PlayerPrefs.GetInt("Progress Int") < i + 1)
				{
					PlayerPrefs.SetInt("Progress Int", i + 1);
					TitleScript.progressInt = i + 1;
				}
				if (r >= 60f) rend[i].materials[0].color = Color.yellow;
				else
				{
					rend[i].materials[0].color = Color.cyan;
					if (r == 0f && i != TitleScript.levelIndex) blinked = i;
				}
			}
			else
			{
				rend[i].materials[0].color = Color.black;
			}
		}
		wait = false;
	}

	public virtual void PlayerScore()
	{
		newRec = false;
		float num = Mathf.Floor(old_time);
		float num2 = Mathf.Floor(old_time * 100f) - num * 100f;
		string text = num2 < 10f ? "0" : null;
		string text2 = num < 10f ? "0" : null;
		float num3 = Mathf.Floor(new_time);
		float num4 = Mathf.Floor(new_time * 100f) - num3 * 100f;
		string text3 = num4 < 10f ? "0" : null;
		string text4 = num3 < 10f ? "0" : null;

		if (TitleScript.levelIndex == 0 && num3 < 7.5f)
		{
			newText = "tap on black";
		}
		else if (old_time <= new_time)
		{
			newText = "new record " + text4 + num3 + ":" + text3 + num4;
			newRec = true;
			nr_ps.Play();
		}
		else
		{
			newText = "time " + text4 + num3 + ":" + text3 + num4 + "<color=cyan>/" + text2 + num + ":" + text + num2 + "</color>";
		}

		if (newRec)
		{
			CameraScript.tc = Color.green;
			CameraScript.bc = new Color(1f, 0.25f, 0f);
		}
		else
		{
			CameraScript.tc = Color.blue;
			CameraScript.bc = Color.red;
		}
	}

	public virtual void SelectLevel()
	{
		wait = true;
		textMesh.text = string.Empty;
		textMesh.lineSpacing = 0f;
		CameraScript.tc = Color.gray;
		shakeMgt += UnityEngine.Random.Range(0f, 0.25f);
		Transform trHit = hit.transform;
		if (trHit.GetComponent<Renderer>().materials[0].color == Color.green)
		{
			PlaySound(1);
			for (y = 0; y < letters.Length; y++)
			{
				if (trHit == letters[y])
				{
					if (y != current)
					{
						TitleScript.levelIndex = y;
						cam_script.StartCoroutine("Ending");
						StartCoroutine(Quit());
					}
					else
					{
						AD();
					}
					return;
				}
			}
		}
		if (trHit.GetComponent<Renderer>().materials[0].color == Color.gray)
		{
			StartCoroutine(Refresh());
			return;
		}
		for (y = 0; y < letters.Length; y++)
		{
			if (rend[y].materials[0].color == Color.green || rend[y].materials[0].color == Color.gray)
			{
				xOffset = Mathf.Sign(UnityEngine.Random.Range(-1, 1)) * UnityEngine.Random.Range(10, 20);
				yOffset = Mathf.Sign(UnityEngine.Random.Range(-1, 1)) * UnityEngine.Random.Range(10, 20);
				offset = new Vector3(xOffset, yOffset, 0f);
				letters[y].localEulerAngles = new Vector3(0f, 180f, 0f) + offset;
				rend[y].materials[1].color = Color.white;
				if (y <= TitleScript.progressInt)
				{
					float num = PlayerPrefs.GetFloat("NewRecord" + y);
					if (num >= 60f) rend[y].materials[0].color = Color.yellow;
					else
					{
						rend[y].materials[0].color = Color.cyan;
						if (num == 0f && y != TitleScript.levelIndex) blinked = y;
					}
				}
				else
				{
					rend[y].materials[0].color = Color.black;
				}
			}
			if (trHit == letters[y])
			{
				PlaySound(2);
				Side_Menu(true);
				letters[y].eulerAngles = new Vector3(10f, 180f, 0f);
				rend[y].materials[1].color = Color.white;
				x = letters[y].position.x;
				newFOV = ar - 0.2f;
				if (y <= TitleScript.progressInt)
				{
					selected = y;
					rend[y].materials[0].color = Color.green;
					float num2 = PlayerPrefs.GetFloat("NewRecord" + y);
					if (num2 > 0f)
					{
						if (y == current)
						{
							newText = "^\ncurrent";
						}
						else
						{
							float num3 = Mathf.Floor(num2);
							float num4 = Mathf.Floor(num2 * 100f) - num3 * 100f;
							string text = num4 < 10f ? "0" : null;
							string text2 = num3 < 10f ? "0" : null;
							newText = "^\nbest " + text2 + num3 + ":" + text + num4;
						}
					}
					else
					{
						newText = "^\nnew";
					}
				}
				else
				{
					rend[y].materials[0].color = Color.gray;
					newText = "^\nlocked";
				}
			}
		}
		wait = false;
	}

	public virtual void AD()
	{
		wait = true;
		StartCoroutine(Restart(with_intro));
	}

	public virtual void Off()
	{
		if (ad_counter >= 4 && PlayerPrefs.GetInt("PUSH_Status") != 1)
		{
			push.SetActive(true);
			ad_counter = 0;
			PlayerPrefs.SetInt("PUSH_Status", 1);
		}
		else
		{
			ad_counter++;
		}
		wait = false;
	}

	public virtual IEnumerator Restart(bool intro)
	{
		wait = true;
		Menu_Off();
		nr_ps.Stop();
		if (!music.isPlaying) music.Play();
		for (i = 0; i < letters.Length; i++)
		{
			PlaySound(UnityEngine.Random.Range(0, 2));
			rend[i].materials[1].color = Color.white;
			rend[i].materials[0].color = Color.white;
			yield return new WaitForSeconds(0.025f);
			rend[i].materials[1].color = Color.clear;
			letters[i].eulerAngles = new Vector3(0f, 180f, 0f);
		}
		if (intro)
		{
			yield return new WaitForSeconds(0.1f);
			timer_script.StartCoroutine("New_Tutorial");
			player_script.Restart();
		}
		else
		{
			yield return new WaitForSeconds(0.025f);
			ps.Emit(5);
			yield return new WaitForSeconds(0.05f);
			player_script.Restart();
			ts.Go();
		}
		with_intro = false;
		gameObject.SetActive(false);
	}

	public virtual IEnumerator Quit()
	{
		wait = true;
		Menu_Off();
		nr_ps.Stop();
		music.Pause();
		for (i = 0; i < letters.Length; i++)
		{
			PlaySound(UnityEngine.Random.Range(0, 2));
			rend[i].materials[1].color = Color.white;
			rend[i].materials[0].color = Color.white;
			yield return new WaitForSeconds(0.025f);
			rend[i].materials[1].color = Color.clear;
			letters[i].eulerAngles = new Vector3(0f, 180f, 0f);
		}
		gameObject.SetActive(false);
	}

	public virtual void Intro()
	{
		if (!wait && current < 4)
		{
			with_intro = true;
			AD();
		}
	}

	public virtual IEnumerator Tutorial()
	{
		wait = true;
		Menu_Off();
		nr_ps.Stop();
		for (i = 0; i < letters.Length; i++)
		{
			PlaySound(UnityEngine.Random.Range(0, 2));
			rend[i].materials[1].color = Color.white;
			rend[i].materials[0].color = Color.white;
			yield return new WaitForSeconds(0.025f);
			rend[i].materials[1].color = Color.clear;
			letters[i].eulerAngles = new Vector3(0f, 180f, 0f);
		}
		yield return new WaitForSeconds(0.1f);
		timer_script.StartCoroutine("New_Tutorial");
		player_script.Restart();
		gameObject.SetActive(false);
	}

	public virtual void Update()
	{
		if (!wait) wait_timer = 0f;
		else
		{
			wait_timer += Time.deltaTime;
			if (wait_timer > 2f) { wait = false; wait_timer = 0f; }
		}

		if (newRec)
		{
			if (rec_float > 0f) rec_float -= Time.deltaTime;
			else
			{
				rec_float = UnityEngine.Random.Range(0.02f, 0.25f);
				CameraScript.bc = new Color(UnityEngine.Random.Range(1f, 0.75f), UnityEngine.Random.Range(0.25f, 0f), 0f);
			}
		}

		if (!off) Side_Menu_Update();
		textMesh.characterSize = x == 0f ? 0.02f : 0.015f;

		shakeV = new Vector3(UnityEngine.Random.Range(-shakeMgt, shakeMgt), 180f + UnityEngine.Random.Range(-shakeMgt, shakeMgt), zRandom + x * 10f + UnityEngine.Random.Range(-shakeMgt, shakeMgt));
		c.orthographicSize = Mathf.Lerp(c.orthographicSize, newFOV, Time.deltaTime * 15f);
		Vector3 pos = t.position;
		pos.x = Mathf.Lerp(pos.x, x / 2.5f, Time.deltaTime * 5f);
		t.position = pos;
		t.eulerAngles = shakeV;
		shakeMgt = shakeMgt > 0.035f ? shakeMgt - Time.deltaTime * 2.5f : 0.035f;

		Vector3 tp = textMesh_t.position;
		tp.x = x;
		textMesh_t.position = tp;
		textMesh.lineSpacing = Mathf.Lerp(textMesh.lineSpacing, 0.5f, Time.deltaTime * 7.5f);

		if (!wait)
		{
			if (Input.GetKeyDown(KeyCode.Escape))
			{
				TitleScript.levelIndex = -1;
				cam_script.StartCoroutine("Ending");
				StartCoroutine(Quit());
			}
			if (newText != "^\nnew" && blinked > -1)
				letters[blinked].GetComponent<Renderer>().materials[0].color = new Color(UnityEngine.Random.Range(0, 2), 0f, UnityEngine.Random.Range(0, 2));
			textMesh.text = newText;

			if (Input.touchCount > 0)
			{
				Touch touch = Input.GetTouch(0);
				if (touch.phase == TouchPhase.Began && touch.position.y < s_height * 0.9f && !EventSystem.current.IsPointerOverGameObject(touch.fingerId))
				{
					if (Physics.Raycast(c.ScreenToWorldPoint(touch.position), -Vector3.forward, out hit, 10f)) SelectLevel();
					else if (x == 0f) AD();
					else StartCoroutine(Refresh());
				}
			}
			else if (Input.GetMouseButtonDown(0) && Input.mousePosition.y < s_height * 0.9f && !EventSystem.current.IsPointerOverGameObject())
			{
				if (Physics.Raycast(c.ScreenToWorldPoint(Input.mousePosition), -Vector3.forward, out hit, 10f)) SelectLevel();
				else if (x == 0f) AD();
				else StartCoroutine(Refresh());
			}
		}
		else
		{
			TextGlitch();
		}
	}

	public virtual void TextGlitch()
	{
		g_float += Time.deltaTime * 20f;
		if (Mathf.RoundToInt(g_float) > 0.5f)
		{
			textMesh.text = "%" + UnityEngine.Random.Range(0f, 100f);
			g_float = 0f;
		}
	}

	public virtual void Main_Menu()
	{
		TitleScript.levelIndex = -1;
		cam_script.StartCoroutine("Ending");
		StartCoroutine(Quit());
	}

	public virtual void Side_Menu(bool side)
	{
		if (side) BroadcastMessage("Update_Icons");
		rect_x = !side ? 0f : -0.1f;
		top_alpha = !side ? 1 : 0;
		side_alpha = side ? 1 : 0;
		cg.interactable = !side;
		cg.blocksRaycasts = !side;
		cg_side.interactable = side;
		cg_side.blocksRaycasts = side;
	}

	public virtual void Side_Menu_Update()
	{
		Rect rect = c.rect;
		rect.x = Mathf.MoveTowards(rect.x, rect_x, Time.deltaTime);
		c.rect = rect;
		cg.alpha = Mathf.MoveTowards(cg.alpha, top_alpha, Time.deltaTime * 5f);
		cg_side.alpha = Mathf.MoveTowards(cg_side.alpha, side_alpha, Time.deltaTime * 5f);
	}

	public virtual void Menu_Off()
	{
		off = true;
		cg.alpha = 0f;
		cg_side.alpha = 0f;
		cg.interactable = false;
		cg.blocksRaycasts = false;
		cg_side.interactable = false;
		cg_side.blocksRaycasts = false;
		Rect rect = c.rect; rect.x = 0f; c.rect = rect;
		Color col = textMesh.color; col.a = 0f; textMesh.color = col;
		shakeMgt = UnityEngine.Random.Range(0.5f, 0.75f);
	}

	public virtual IEnumerator Top_Menu(bool side)
	{
		wait = true;
		float new_x = side ? -0.1f : 0f;
		int top_a = side ? 0 : 1;
		int side_a = side ? 1 : 0;
		if (side) BroadcastMessage("Update_Icons");
		cg.interactable = !side;
		cg.blocksRaycasts = !side;
		cg_side.interactable = side;
		cg_side.blocksRaycasts = side;

		if (side)
		{
			cg.alpha = top_a;
			while (c.rect.x != new_x)
			{
				Rect rect = c.rect; rect.x = Mathf.MoveTowards(rect.x, new_x, Time.deltaTime); c.rect = rect;
				yield return null;
			}
			while (cg_side.alpha != side_a)
			{
				cg_side.alpha = Mathf.MoveTowards(cg_side.alpha, side_a, Time.deltaTime * 7.5f);
				yield return null;
			}
		}
		else
		{
			cg_side.alpha = side_a;
			while (c.rect.x != new_x)
			{
				Rect rect = c.rect; rect.x = Mathf.MoveTowards(rect.x, new_x, Time.deltaTime); c.rect = rect;
				yield return null;
			}
			while (cg.alpha != top_a)
			{
				cg.alpha = Mathf.MoveTowards(cg.alpha, top_a, Time.deltaTime * 7.5f);
				yield return null;
			}
		}
		wait = false;
	}

	public virtual void Main() { }
}
