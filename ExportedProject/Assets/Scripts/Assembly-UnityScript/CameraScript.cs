using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class CameraScript : MonoBehaviour
{
	public Camera cam;
	public Color[] topColors;
	public Color[] centerColors;
	private Color tColor;
	private Color cColor;
	[NonSerialized]
	public static Color bColor = Color.black;
	private int gradientLayer = 7;
	private Camera gradientCam;
	private Mesh mesh;
	private GameObject gradientPlane;
	private Material mat;
	private Transform gc_t;
	private Transform t;
	private Transform timer;
	private Color sc;
	[NonSerialized]
	public static Color tc;
	private Color cc;
	[NonSerialized]
	public static Color bc;
	[NonSerialized]
	public static bool on;
	private Transform motor;
	[NonSerialized]
	public static Transform player;
	[NonSerialized]
	public static Transform target;
	[NonSerialized]
	public static float shakeMgt;
	private Vector3 shake;
	private float yAngle;
	[NonSerialized]
	public static float zAngle;
	private bool skyline;
	private Vector3 newPos;
	private int layerMask;
	private RaycastHit hit;
	private float x;
	private Transform root;
	private int sWidth;
	private int sHeight;
	private int index;
	public Material material;
	public Material gradient_material;
	private int sZ;
	private float shakeZ;
	private int shakeZInt;
	private float sin;
	private float ySin;
	private Quaternion rotation;
	private bool end;

	public virtual void Start()
	{
		t = transform;
		index = TitleScript.levelIndex;
		tColor = topColors[index];
		cColor = centerColors[index];
		sWidth = Screen.width;
		sHeight = Screen.height;
		GradientStart();
		player = GameObject.Find("Player").transform;
		motor = GameObject.Find("Motor").transform;
		root = t.root;
		newPos = new Vector3(0f, 60f, 10f);
		x = motor.position.x;
		layerMask = 2048;
	}

	public virtual void Update()
	{
		material.SetColor("_TintColor", new Color(1f, Mathf.Clamp01(0.1f + shakeMgt / 3.5f), 0f));
		skyline = Mathf.Abs(root.localEulerAngles.x) <= 10f;
		if (Input.GetKeyDown(KeyCode.O) && !CarScript.dead)
			on = !on;
		zAngle = Mathf.Lerp(zAngle, 0f, Time.deltaTime * 5f);
		if (shakeMgt > 0.2f)
			shakeMgt = shakeMgt < 4f ? shakeMgt - Time.deltaTime * (5 + index / 2) : 3.99f;
		else
			shakeMgt = 0.2f;

		shakeZ = Mathf.LerpAngle(shakeZ, 0f, Time.deltaTime * 15f);
		shake = new Vector3(UnityEngine.Random.Range(-shakeMgt, shakeMgt), UnityEngine.Random.Range(-shakeMgt, shakeMgt), shakeZ + UnityEngine.Random.Range(-shakeMgt, shakeMgt));
		t.localEulerAngles = shake;

		if (!target || CarScript.dead)
		{
			target = player;
		}
		else
		{
			if (target && target.transform.position.z < -10f)
				target = player;
			yAngle = 90f - Vector3.Angle(t.right, target.position - root.position);
			x = player.position.x - (target.position.x - root.position.x) / 5f;
		}

		if (on)
		{
			if (root.eulerAngles.x == 90f)
			{
				Vector3 ea = root.eulerAngles;
				ea.x = 45f;
				root.eulerAngles = ea;
				Vector3 p = root.position;
				p.z = -100f;
				root.position = p;
			}
			sin = Mathf.Lerp(sin, shakeMgt * 2f, Time.deltaTime);
			ySin = Mathf.Sin(Time.time + sin * 2.5f) * 0.25f;
			Vector3 pos = root.position;
			pos.x = Mathf.Lerp(pos.x, x, Time.deltaTime * 15f);
			pos.y = 1.5f + ySin;
			pos.z = Mathf.Lerp(pos.z, -2.5f + shakeMgt / 5f - shake.z / 180f, Time.unscaledDeltaTime * 5f);
			root.position = pos;

			Vector3 lp = t.localPosition;
			lp.x = Mathf.Clamp(5f, -5f, Mathf.Sin(Time.time * 2f) * sin * 2f);
			t.localPosition = lp;

			if (target && target.CompareTag("Rocket"))
			{
				rotation = Quaternion.LookRotation(target.position - root.position);
				root.rotation = Quaternion.Lerp(root.rotation, rotation, Time.deltaTime * 5f);
				bColor = Color.blue;
			}
			else
			{
				Vector3 ea = root.eulerAngles;
				ea.x = Mathf.LerpAngle(ea.x, 0f, Time.deltaTime * 5f);
				ea.y = Mathf.LerpAngle(ea.y, yAngle, Time.deltaTime * 5f);
				ea.z = Mathf.LerpAngle(ea.z, zAngle + Mathf.Sin(Time.time * 2.5f + shakeMgt) * 5f, Time.deltaTime * 2.5f);
				root.eulerAngles = ea;
				bColor = MotorScript.blocked ? Color.blue : Color.black;
			}
		}
		else
		{
			ySin = 0f;
			bColor = Color.black;
			Vector3 lp = t.localPosition;
			lp.x = Mathf.Lerp(lp.x, 0f, Time.deltaTime * 2.5f);
			t.localPosition = lp;

			Vector3 pos = root.position;
			pos.x = Mathf.Lerp(pos.x, motor.position.x, Time.deltaTime);
			pos.y = Mathf.Lerp(pos.y, newPos.y, Time.deltaTime * 5f);
			pos.z = 10f;
			root.position = pos;
			root.eulerAngles = new Vector3(90f, 0f, 0f);
		}

		cam.fieldOfView = on
			? Mathf.Lerp(cam.fieldOfView, index * 2.5f + 100f + Mathf.FloorToInt(TimerScript.lvlTimer / 15f) * 5 + (MotorScript.blocked ? 20 : 0), Time.deltaTime * 7.5f)
			: Mathf.Lerp(cam.fieldOfView, 45f, Time.deltaTime * 15f);

		if (t.position.y < 0f)
		{
			Vector3 tp = t.position;
			tp.y = 0f;
			t.position = tp;
		}
		Vector3 tlp = t.localPosition;
		tlp.y = Mathf.Lerp(tlp.y, 0f, Time.deltaTime * 2.5f);
		t.localPosition = tlp;

		GradientUpdate();
	}

	public virtual void GradientUpdate()
	{
		gradientCam.orthographicSize = skyline
			? Mathf.Lerp(gradientCam.orthographicSize, 0.5f - Mathf.Clamp01(Mathf.Abs(zAngle / 180f) * 0.6f), Time.deltaTime * 5f)
			: Mathf.Lerp(gradientCam.orthographicSize, 0.2f, Time.deltaTime * 2.5f);

		Rect rect = gradientCam.rect;
		rect.height = Mathf.Lerp(rect.height, on ? 0.8f : 1f, Time.unscaledDeltaTime * 7.5f);
		rect.y = (1f - rect.height) / 2f;
		gradientCam.rect = rect;

		if (on)
		{
			Vector3 ge = gc_t.eulerAngles;
			ge.z = t.eulerAngles.z;
			gc_t.eulerAngles = ge;
		}
		Vector3 gp = gc_t.position;
		gp.y = on ? 0f : -0.1f;
		gc_t.position = gp;

		if (!end && !MotorScript.blocked)
		{
			tc = Color.Lerp(tc, !on ? sc : tColor, Time.deltaTime * 2.5f);
			cc = Color.Lerp(cc, !on ? sc : cColor, Time.deltaTime * 2.5f);
			bc = Color.Lerp(bc, bColor, Time.deltaTime);
			if (index == 0) { tColor.r = 1f - Mathf.Clamp01(shakeMgt); tColor.g = 0.5f - Mathf.Clamp01(shakeMgt); cColor.b = Mathf.Clamp01(shakeMgt / 2f); }
			else if (index == 1) { tColor.b = 1f - Mathf.Clamp01(shakeMgt); cColor.b = Mathf.Clamp01(shakeMgt / 2f); }
			else if (index == 2) { tColor.g = 1f - Mathf.Clamp01(shakeMgt); tColor.r = 0.25f - Mathf.Clamp01(shakeMgt); cColor.b = Mathf.Clamp01(shakeMgt / 2f); }
			else if (index == 3) { tColor.r = 1f - Mathf.Clamp01(shakeMgt); cColor.b = Mathf.Clamp01(shakeMgt / 2f); }
			else if (index == 4 || index == 5) { cColor.r = 0.1f + Mathf.Clamp(shakeMgt / 2f, 0f, 0.9f); }
			else if (index == 6) { cColor.b = 0.1f + Mathf.Clamp(shakeMgt / 1.5f, 0f, 0.9f); }
		}
		else
		{
			tc = Color.Lerp(tc, Color.black, Time.deltaTime * 15f);
			cc = Color.Lerp(cc, Color.black, Time.deltaTime * 15f);
			bc = Color.Lerp(bc, !MotorScript.blocked ? Color.black : Color.blue, Time.deltaTime * 15f);
		}
		mesh.colors = new Color[10] { sc, sc, tc, tc, cc, cc, bc, bc, sc, sc };
	}

	public virtual void GradientStart()
	{
		gradientLayer = Mathf.Clamp(gradientLayer, 0, 31);
		cam.clearFlags = CameraClearFlags.Depth;
		cam.cullingMask &= ~(1 << gradientLayer);
		gradientCam = new GameObject("GradientCam", typeof(Camera)).GetComponent<Camera>();
		gradientCam.depth = cam.depth - 1f;
		gradientCam.farClipPlane = 2f;
		gradientCam.orthographic = true;
		gradientCam.orthographicSize = 0.01f;
		gradientCam.cullingMask = 1 << gradientLayer;
		gradientCam.backgroundColor = Color.black;
		mesh = new Mesh();
		mesh.vertices = new Vector3[10]
		{
			new Vector3(-4f, 4f, 1f), new Vector3(4f, 4f, 1f),
			new Vector3(-4f, 0.6f, 1f), new Vector3(4f, 0.6f, 1f),
			new Vector3(-4f, 0f, 1f), new Vector3(4f, 0f, 1f),
			new Vector3(-4f, -0.6f, 1f), new Vector3(4f, -0.6f, 1f),
			new Vector3(-4f, -4f, 1f), new Vector3(4f, -4f, 1f)
		};
		mesh.triangles = new int[24]
		{
			0, 1, 2, 1, 3, 2, 2, 3, 4, 3, 5, 4,
			4, 5, 6, 5, 7, 6, 6, 7, 8, 7, 9, 8
		};
		mat = gradient_material;
		gradientPlane = new GameObject("Gradient", typeof(MeshFilter), typeof(MeshRenderer));
		gradientPlane.GetComponent<MeshFilter>().mesh = mesh;
		gradientPlane.GetComponent<Renderer>().material = mat;
		gradientPlane.layer = gradientLayer;
		tc = cc = bc = Color.black;
		mesh.colors = new Color[10] { sc, sc, sc, sc, sc, sc, sc, sc, sc, sc };
		gc_t = gradientCam.transform;
		Intro();
	}

	public virtual void Intro()
	{
		sc = tc = cc = bc = Color.black;
	}

	public virtual IEnumerator Ending()
	{
		on = false;
		end = true;
		shakeMgt = 1.5f;
		yield return new WaitForSeconds(1f);
		SceneManager.LoadScene("Bridge");
	}

	public virtual void Main() { }
}
