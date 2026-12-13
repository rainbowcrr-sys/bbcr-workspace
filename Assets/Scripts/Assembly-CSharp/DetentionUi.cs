using TMPro;
using UnityEngine;

public class DetentionUi : MonoBehaviour
{
	private EnvironmentController ec;

	[SerializeField]
	private Canvas canvas;

	[SerializeField]
	private TMP_Text timer;

	private float time;

	private int roundedTime;

	private void Update()
	{
		time -= Time.deltaTime * ec.EnvironmentTimeScale;
		if (time <= 0f)
		{
			Object.Destroy(base.gameObject);
		}
		if (roundedTime != Mathf.CeilToInt(time))
		{
			roundedTime = Mathf.CeilToInt(time);
			timer.text = roundedTime.ToString();
		}
	}

	public void Initialize(Camera cam, float time, EnvironmentController ec)
	{
		canvas.worldCamera = cam;
		this.time = time;
		this.ec = ec;
	}
}
