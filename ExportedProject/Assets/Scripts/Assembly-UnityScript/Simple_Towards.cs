using System;
using UnityEngine;

[Serializable]
public class Simple_Towards : MonoBehaviour
{
	public Transform t;

	public Transform child;

	public Transform child_2;

	public TitleScript ts;

	public virtual void Update()
	{
		if (!(child.localPosition.z <= 100f))
		{
			float z = child.localPosition.z - Time.deltaTime * 1000f;
			Vector3 localPosition = child.localPosition;
			float num = (localPosition.z = z);
			Vector3 vector = (child.localPosition = localPosition);
		}
		else
		{
			float z2 = 2000f * UnityEngine.Random.Range(1f, 1.5f);
			Vector3 localPosition2 = child.localPosition;
			float num2 = (localPosition2.z = z2);
			Vector3 vector3 = (child.localPosition = localPosition2);
			float y = UnityEngine.Random.Range(0.5f, 1.5f);
			Vector3 position = t.position;
			float num3 = (position.y = y);
			Vector3 vector5 = (t.position = position);
			ts.Shake();
		}
		if (!(child_2.localPosition.z <= 100f))
		{
			float z3 = child_2.localPosition.z - Time.deltaTime * 1000f;
			Vector3 localPosition3 = child_2.localPosition;
			float num4 = (localPosition3.z = z3);
			Vector3 vector7 = (child_2.localPosition = localPosition3);
			return;
		}
		float z4 = 2000f * UnityEngine.Random.Range(1f, 1.5f);
		Vector3 localPosition4 = child_2.localPosition;
		float num5 = (localPosition4.z = z4);
		Vector3 vector9 = (child_2.localPosition = localPosition4);
		float y2 = UnityEngine.Random.Range(0.5f, 1.5f);
		Vector3 position2 = t.position;
		float num6 = (position2.y = y2);
		Vector3 vector11 = (t.position = position2);
		ts.Shake();
	}

	public virtual void Main()
	{
	}
}
