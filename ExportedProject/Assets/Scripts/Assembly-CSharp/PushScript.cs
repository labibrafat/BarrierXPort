using System.Collections;
using UnityEngine;

public class PushScript : MonoBehaviour
{
	public CanvasGroup cg;

	private void OnEnable()
	{
		StartCoroutine(FadeIn());
	}

	public void Fade()
	{
		StopAllCoroutines();
		StartCoroutine(FadeOut());
	}

	private IEnumerator FadeIn()
	{
		while (cg.alpha != 1f)
		{
			cg.alpha = Mathf.MoveTowards(cg.alpha, 1f, Time.deltaTime * 5f);
			yield return null;
		}
	}

	private IEnumerator FadeOut()
	{
		while (cg.alpha != 0f)
		{
			cg.alpha = Mathf.MoveTowards(cg.alpha, 0f, Time.deltaTime * 5f);
			yield return null;
		}
		base.gameObject.SetActive(false);
	}
}
