using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[Serializable]
public class TitleScript : MonoBehaviour
{
	private int gradientLayer = 7;
	private Camera gradientCam;
	private Mesh mesh;
	private GameObject gradientPlane;
	private Material mat;
	private Transform timer;
	private Color sc;
	private Color tc;
	private Color cc;
	private Color bc;
	[NonSerialized]
	public static bool on;
	private int current;
	private bool started;
	public Transform barriers;
	public AudioSource a_music;
	public AudioSource a;
	public AudioSource a_sparks;
	public ParticleSystem p_sparks;
	public AudioClip[] sounds;
	public Transform[] letters;
	private Renderer[] rend;
	private bool wait;
	private Transform t;
	private Camera c;
	private float ar;
	public CanvasGroup side_menu;
	private int index;
	private int i;
	[NonSerialized]
	public static int progressInt;
	private float xOffset;
	private float yOffset;
	private Vector3 offset;
	public GameObject sparks;
	public Material gradient_material;
	private int blinked;
	private float newFOV;
	private int newLevel;
	private bool loading;
	[NonSerialized]
	public static int levelIndex;
	public TextMesh text;
	private RaycastHit hit;
	private int y;
	private Vector3 shakeV;
	public float shakeMgt;
	private float x;
	private string newText;
	private bool off;
	public Material material;
	private float g_float;
	private string persents;

	public virtual void Leaderboard()
	{
		BroadcastMessage("Show_Leaderboard", current);
	}

	public virtual void PlaySound(int index)
	{
		a.clip = sounds[index];
		a.volume = UnityEngine.Random.Range(0.25f, 0.5f);
		a.pitch = UnityEngine.Random.Range(0.85f, 1f);
		a.Play();
	}

	public virtual void Start()
	{
		t = transform;
		c = GetComponent<Camera>();
		ar = 1.2f - Mathf.Clamp01(Screen.width * 1f / Screen.height - 1.3f) / 4f;
		BroadcastMessage("Check_All");
		rend = new Renderer[letters.Length];
		for (i = 0; i < letters.Length; i++)
			rend[i] = letters[i].GetComponent<Renderer>();
		material.SetColor("_TintColor", Color.black);
		sc = Color.black;
		off = false;
		Time.timeScale = 1f;
		Color col = text.color; col.a = 0f; text.color = col;
		c.orthographicSize = 0.1f;
		newFOV = ar - 0.2f;
		blinked = -1;
		progressInt = PlayerPrefs.GetInt("Progress Int");
		newText = progressInt == 0 ? "tap the first letter" : "super fast avoid-‘em-up";
		text.text = newText;
		wait = true;
		i = 0;
		TimerScript.oldM = 0;
		GradientStart();
	}

	public virtual IEnumerator Side_Menu(bool on)
	{
		wait = true;
		float new_x = !on ? 0f : -0.1f;
		int new_a = !on ? 0 : 1;
		if (on) BroadcastMessage("Update_Icons");
		side_menu.interactable = on;
		side_menu.blocksRaycasts = on;

		while (c.rect.x != new_x)
		{
			Rect r = c.rect; r.x = Mathf.MoveTowards(r.x, new_x, Time.deltaTime); c.rect = r;
			yield return null;
		}
		while (side_menu.alpha != new_a)
		{
			side_menu.alpha = Mathf.MoveTowards(side_menu.alpha, new_a, Time.deltaTime * 7.5f);
			yield return null;
		}
		if (!off) wait = false;
	}

	public virtual void GradientUpdate()
	{
		tc = Color.Lerp(tc, sc, Time.deltaTime * 2f);
		cc = Color.Lerp(cc, sc, Time.deltaTime * 2f);
		bc = Color.Lerp(bc, sc, Time.deltaTime * 2f);
		mesh.colors = new Color[6] { tc, tc, cc, cc, bc, bc };
		Vector3 ea = gradientCam.transform.eulerAngles;
		ea.z = x * 5f;
		gradientCam.transform.eulerAngles = ea;
	}

	public virtual void GradientStart()
	{
		gradientLayer = Mathf.Clamp(gradientLayer, 0, 31);
		c.clearFlags = CameraClearFlags.Depth;
		c.cullingMask &= ~(1 << gradientLayer);
		gradientCam = new GameObject("GradientCam", typeof(Camera)).GetComponent<Camera>();
		gradientCam.depth = c.depth - 2f;
		gradientCam.farClipPlane = 2f;
		gradientCam.orthographic = true;
		gradientCam.orthographicSize = 2.5f;
		gradientCam.cullingMask = 1 << gradientLayer;
		gradientCam.backgroundColor = Color.black;
		mesh = new Mesh();
		mesh.vertices = new Vector3[6]
		{
			new Vector3(-10f, 4f, 1f), new Vector3(10f, 4f, 1f),
			new Vector3(-10f, 0f, 1f), new Vector3(10f, 0f, 1f),
			new Vector3(-10f, -4f, 1f), new Vector3(10f, -4f, 1f)
		};
		mesh.triangles = new int[12] { 0, 1, 2, 1, 3, 2, 2, 3, 4, 3, 5, 4 };
		mat = gradient_material;
		gradientPlane = new GameObject("Gradient", typeof(MeshFilter), typeof(MeshRenderer));
		gradientPlane.GetComponent<MeshFilter>().mesh = mesh;
		gradientPlane.GetComponent<Renderer>().material = mat;
		gradientPlane.layer = gradientLayer;
		mesh.colors = new Color[6] { sc, sc, sc, sc, sc, sc };
		StartCoroutine(Intro());
	}

	public virtual IEnumerator Intro()
	{
		newFOV = ar - 0.1f;
		progressInt = PlayerPrefs.GetInt("Progress Int");
		t = transform;
		Vector3 p0 = t.position; p0.y = 1f; t.position = p0;
		shakeMgt = 1f;
		yield return new WaitForSeconds(0.25f);

		for (i = 6; i > -1; i--)
		{
			PlaySound(UnityEngine.Random.Range(0, 2));
			Vector3 lp = letters[i].localPosition; lp.y = 0.5f; letters[i].localPosition = lp;
			yield return new WaitForSeconds(0.05f);
			rend[i].materials[1].color = new Color(0.1f, 0.1f, 0.1f);
			rend[i].materials[0].color = Color.black;
		}
		yield return new WaitForSeconds(0.25f);

		xOffset = Mathf.Sign(UnityEngine.Random.Range(-1, 1)) * UnityEngine.Random.Range(10, 20);
		yOffset = Mathf.Sign(UnityEngine.Random.Range(-1, 1)) * UnityEngine.Random.Range(10, 15);
		offset = new Vector3(xOffset, yOffset, 0f);

		for (i = 0; i < letters.Length; i++)
		{
			rend[i].materials[1].color = Color.white;
			yield return new WaitForSeconds(0.05f);
			PlaySound(UnityEngine.Random.Range(0, 2));
			rend[i].materials[1].color = new Color(0.1f, 0.1f, 0.1f);
		}
		yield return new WaitForSeconds(0.5f);

		PlaySound(3);
		text.color = Color.white;
		c.orthographicSize = 0.1f;
		for (i = 6; i > -1; i--)
		{
			if (i <= progressInt)
			{
				float r = PlayerPrefs.GetFloat("NewRecord" + i);
				if (r >= 60f) rend[i].materials[0].color = Color.yellow;
				else if (r != 0f) rend[i].materials[0].color = Color.cyan;
				else
				{
					rend[i].materials[0].color = Color.green;
					blinked = i;
				}
			}
			else
			{
				rend[i].materials[0].color = Color.black;
			}
			letters[i].eulerAngles = new Vector3(0f, 180f, 0f) + offset;
			rend[i].materials[1].color = Color.white;
		}
		shakeMgt = 0.75f;
		a_music.Play();
		p_sparks.Emit(50);
		a_sparks.pitch = UnityEngine.Random.Range(0.75f, 1.25f);
		a_sparks.Play();
		newFOV = ar;
		tc = Color.green;
		cc = new Color(0f, 0f, UnityEngine.Random.Range(1f, 0.75f));
		bc = Color.black;
		material.SetColor("_TintColor", new Color(1f, 0.2f, 0f));
		Vector3 p1 = t.position; p1.y = 0.9f; t.position = p1;
		a_music.pitch = 1f;
		wait = false;
		shakeMgt = 2f;
		Vector3 bp = barriers.position; bp.x = 0f; barriers.position = bp;
	}

	public virtual void Shake()
	{
		if (!wait)
		{
			p_sparks.Emit(5);
			cc = new Color(UnityEngine.Random.Range(0f, 0.25f), 0f, UnityEngine.Random.Range(0.75f, 0.5f));
			bc = new Color(UnityEngine.Random.Range(1f, 0.75f), 0f, UnityEngine.Random.Range(0f, 0.125f));
			shakeMgt = UnityEngine.Random.Range(0.5f, 1.25f);
		}
	}

	public virtual IEnumerator Refresh()
	{
		wait = true;
		text.text = string.Empty;
		x = 0f;
		Vector3 p0 = t.position; p0.x -= UnityEngine.Random.Range(0f, 0.25f); t.position = p0;
		a_music.pitch = 0.5f;
		p_sparks.Emit(25);
		a_sparks.pitch = UnityEngine.Random.Range(0.5f, 1.25f);
		a_sparks.Play();
		cc = new Color(UnityEngine.Random.Range(0f, 0.5f), 0f, UnityEngine.Random.Range(1f, 0.75f));
		tc = new Color(UnityEngine.Random.Range(1f, 0.75f), 0f, UnityEngine.Random.Range(0f, 0.25f));
		bc = Color.black;
		newFOV = ar;
		shakeMgt = UnityEngine.Random.Range(1.25f, 1.75f);
		xOffset = Mathf.Sign(UnityEngine.Random.Range(-1, 1)) * UnityEngine.Random.Range(10, 20);
		yOffset = Mathf.Sign(UnityEngine.Random.Range(-1, 1)) * UnityEngine.Random.Range(10, 15);
		offset = new Vector3(xOffset, yOffset, 0f);

		for (i = 6; i > -1; i--)
		{
			PlaySound(UnityEngine.Random.Range(0, 2));
			letters[i].eulerAngles = new Vector3(0f, 180f, 0f);
			rend[i].materials[1].color = Color.black;
			yield return new WaitForSeconds(0.05f);

			letters[i].eulerAngles = new Vector3(0f, 180f, 0f) + offset;
			rend[i].materials[1].color = Color.white;
			if (i <= progressInt)
			{
				float r = PlayerPrefs.GetFloat("NewRecord" + i);
				if (r > 30f && PlayerPrefs.GetInt("Progress Int") < i + 1)
				{
					PlayerPrefs.SetInt("Progress Int", i + 1);
					progressInt = i + 1;
				}
				if (r >= 60f) rend[i].materials[0].color = Color.yellow;
				else if (r != 0f) rend[i].materials[0].color = Color.cyan;
				else
				{
					rend[i].materials[0].color = Color.yellow;
					if (i != levelIndex) blinked = i;
				}
			}
			else
			{
				rend[i].materials[0].color = Color.black;
			}
		}
		newText = "super fast avoid-‘em-up";
		StartCoroutine(Side_Menu(false));
	}

	public virtual IEnumerator SelectLevel()
	{
		wait = true;
		text.text = string.Empty;
		p_sparks.Emit(15);
		if (x == 0f) a_music.pitch = 0.5f;
		text.lineSpacing = 0f;
		Transform hitObj = hit.transform;
		shakeMgt += UnityEngine.Random.Range(0f, 0.5f);

		if (hitObj.GetComponent<Renderer>().materials[0].color == Color.gray)
		{
			StartCoroutine(Refresh());
			yield break;
		}

		if (hitObj.GetComponent<Renderer>().materials[0].color == Color.green)
		{
			off = true;
			StartCoroutine(Side_Menu(false));
			Vector3 bp = barriers.position; bp.x = -500f; barriers.position = bp;
			PlaySound(1);
			bc = cc = tc = Color.black;
			material.SetColor("_TintColor", Color.black);
			for (y = 0; y < 7; y++)
			{
				if (hitObj == letters[y])
				{
					levelIndex = y;
					blinked = y;
				}
			}
			newFOV = ar - 0.5f;
			Color col = text.color; col.a = 0f; text.color = col;
			shakeMgt = 0.5f;

			for (i = 6; i > -1; i--)
			{
				PlaySound(UnityEngine.Random.Range(0, 2));
				if (letters[i] != hitObj)
				{
					Vector3 lp = letters[i].localPosition; lp.y = 0.4f; letters[i].localPosition = lp;
					yield return new WaitForSeconds(0.05f);
					rend[i].materials[1].color = new Color(0.1f, 0.1f, 0.1f);
					rend[i].materials[0].color = Color.black;
					letters[i].localEulerAngles = new Vector3(0f, 180f, 0f);
				}
				yield return new WaitForSeconds(0.01f);
			}
			yield return new WaitForSeconds(1f);

			for (i = 6; i > -1; i--)
			{
				PlaySound(UnityEngine.Random.Range(0, 2));
				if (i == blinked) blinked = -1;
				rend[i].materials[0].color = Color.clear;
				rend[i].materials[1].color = Color.clear;
				yield return new WaitForSeconds(0.05f);
			}
			SceneManager.LoadScene("Bridge");
			yield break;
		}

		for (y = 0; y < 7; y++)
		{
			if (rend[y].materials[0].color != new Color(0f, 0.9f, 0f) || rend[y].materials[0].color != Color.gray)
			{
				letters[y].localEulerAngles = new Vector3(0f, 180f, 0f) + offset;
				rend[y].materials[1].color = Color.white;
				if (y <= progressInt)
				{
					float r = PlayerPrefs.GetFloat("NewRecord" + y);
					if (r >= 60f) rend[y].materials[0].color = Color.yellow;
					else if (r != 0f) rend[y].materials[0].color = Color.cyan;
					else
					{
						rend[y].materials[0].color = Color.green;
						blinked = y;
					}
				}
				else
				{
					rend[y].materials[0].color = Color.black;
				}
			}
			if (hitObj == letters[y])
			{
				current = y;
				PlaySound(2);
				letters[y].eulerAngles = new Vector3(10f, 180f, 0f);
				rend[y].materials[1].color = Color.white;
				x = letters[y].position.x;
				newFOV = ar - 0.25f;
				index = y;
				if (y <= progressInt)
				{
					bc = Color.green;
					rend[y].materials[0].color = Color.green;
					float rec = PlayerPrefs.GetFloat("NewRecord" + y);
					float mins = Mathf.Floor(rec);
					float secs = Mathf.Floor(rec * 100f) - mins * 100f;
					string sec = secs < 10f ? "0" : null;
					if (rec != 0f) newText = "^\nbest " + mins + ":" + sec + secs;
					else if (progressInt == 0) newText = "^\nand again";
					else newText = "^\nnew";
				}
				else
				{
					bc = Color.gray;
					cc = Color.black;
					tc = Color.black;
					newText = "^\nlocked";
					rend[y].materials[0].color = Color.gray;
				}
				StartCoroutine(Side_Menu(true));
			}
			else
			{
				wait = false;
			}
		}
	}

	public virtual void FixedUpdate()
	{
		GradientUpdate();
	}

	public virtual void Update()
	{
		text.characterSize = x == 0f ? 0.02f : 0.015f;
		text.lineSpacing = Mathf.Lerp(text.lineSpacing, 0.5f, Time.deltaTime * 7.5f);
		a_music.pitch = Mathf.Lerp(a_music.pitch, 1f, Time.deltaTime * 5f);
		a_music.volume = !wait ? (newFOV - 0.1f) : 0.5f;
		c.orthographicSize = Mathf.Lerp(c.orthographicSize, newFOV, Time.deltaTime * 15f);
		shakeMgt = shakeMgt > 0.15f ? shakeMgt - Time.deltaTime * 2.5f : 0.15f;
		shakeV = new Vector3(Mathf.Abs(x) + UnityEngine.Random.Range(-shakeMgt, shakeMgt), 180f + UnityEngine.Random.Range(-shakeMgt, shakeMgt), x * 10f + UnityEngine.Random.Range(-shakeMgt, shakeMgt));
		t.eulerAngles = shakeV;

		Vector3 tp = text.transform.position; tp.x = x; text.transform.position = tp;
		Vector3 cp = t.position; cp.x = Mathf.Lerp(cp.x, x / 2f, Time.deltaTime * 5f); cp.z = Mathf.Lerp(cp.z, 2f, Time.deltaTime * 5f); t.position = cp;

		if (((newText != "^\nnew" && newText != "^\nand again") || off) && blinked > -1)
			letters[blinked].GetComponent<Renderer>().materials[0].color = new Color(UnityEngine.Random.Range(0, 2), 0f, UnityEngine.Random.Range(0, 2));

		if (!wait)
		{
			if (text.text != newText) text.text = newText;
			if (Input.touchCount > 0)
			{
				Touch touch = Input.GetTouch(0);
				if (touch.phase == TouchPhase.Began && !EventSystem.current.IsPointerOverGameObject(touch.fingerId))
				{
					if (Physics.Raycast(c.ScreenToWorldPoint(touch.position), -Vector3.forward, out hit, 10f))
						StartCoroutine(SelectLevel());
					else
						StartCoroutine(Refresh());
				}
			}
			else if (Input.GetButtonUp("Fire1") && !EventSystem.current.IsPointerOverGameObject())
			{
				if (Physics.Raycast(c.ScreenToWorldPoint(Input.mousePosition), -Vector3.forward, out hit, 10f))
					StartCoroutine(SelectLevel());
				else if (x != 0f)
					StartCoroutine(Refresh());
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
		if (Mathf.RoundToInt(g_float) > 0.1f)
		{
			text.text = "%" + UnityEngine.Random.Range(0f, 100f);
			g_float = 0f;
		}
	}

	public virtual void Main() { }
}
