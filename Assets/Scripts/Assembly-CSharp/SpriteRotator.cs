using UnityEngine;

public class SpriteRotator : MonoBehaviour
{
	private Transform cam;

	[SerializeField]
	private SpriteRenderer spriteRenderer;

	[SerializeField]
	private Sprite[] sprites = new Sprite[0];

	private float angleRange;

	private void Start()
	{
		angleRange = 360 / sprites.Length;
		cam = Camera.main.transform;
	}

	private void Update()
	{
		float num = Mathf.Atan2(cam.position.z - base.transform.position.z, cam.position.x - base.transform.position.x) * 57.29578f;
		num += base.transform.eulerAngles.y;
		if (num < 0f)
		{
			num += 360f;
		}
		else if (num >= 360f)
		{
			num -= 360f;
		}
		int i;
		for (i = Mathf.RoundToInt(num / angleRange); i < 0 || i >= sprites.Length; i += (int)((float)(-1 * sprites.Length) * Mathf.Sign(i)))
		{
		}
		spriteRenderer.sprite = sprites[i];
	}
}
