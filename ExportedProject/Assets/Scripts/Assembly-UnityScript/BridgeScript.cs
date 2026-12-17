using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

[Serializable]
public class BridgeScript : MonoBehaviour
{
	private int index;
	[NonSerialized]
	public static bool t;
	public GameObject[] letters;
	private int i;
	public Transform p;

	public virtual IEnumerator Logo()
	{
		for (i = 0; i < letters.Length; i++)
		{
			letters[i].transform.eulerAngles = Vector3.zero;
			yield return new WaitForSeconds(0.02f);
		}
		p.GetComponent<ParticleSystem>().Play();
		yield return new WaitForSeconds(2f);
		for (i = 0; i < letters.Length; i++)
		{
			letters[i].transform.eulerAngles = new Vector3(180f, 0f, 0f);
			yield return new WaitForSeconds(0.04f);
		}
		yield return new WaitForSeconds(0.25f);
		BroadcastMessage("Sign_In");
	}

	public virtual IEnumerator Logo_End()
	{
		yield return SceneManager.LoadSceneAsync("Title");
	}

	public virtual void Start()
	{
		if (!t)
		{
			index = -1;
			t = true;
			StartCoroutine(Logo());
			return;
		}
		index = TitleScript.levelIndex;
		if (index != -1)
			SceneManager.LoadSceneAsync("S01");
		else
			SceneManager.LoadSceneAsync("Title");
	}

	public virtual void Main() { }
}
