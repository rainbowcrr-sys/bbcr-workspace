using System.Collections;
using UnityEngine;

public class ChalkEraser : Item
{
	public EnvironmentController ec;

	private Vector3 pos;

	[SerializeField]
	private float setTime = 60f;

	public override bool Use(PlayerManager pm)
	{
		IntVector2 gridPosition = IntVector2.GetGridPosition(pm.transform.position);
		ec = pm.ec;
		pos.x = (float)gridPosition.x * 10f + 5f;
		pos.z = (float)gridPosition.z * 10f + 5f;
		pos.y = ec.transform.position.y + 5f;
		base.transform.localPosition = pos;
		return true;
	}

	private void Start()
	{
		StartCoroutine(Timer(setTime));
	}

	private IEnumerator Timer(float time)
	{
		while (time > 0f)
		{
			time -= Time.deltaTime * ec.EnvironmentTimeScale;
			yield return null;
		}
		Object.Destroy(base.gameObject);
	}
}
