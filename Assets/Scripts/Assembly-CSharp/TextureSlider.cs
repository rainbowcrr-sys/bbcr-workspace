using UnityEngine;

public class TextureSlider : MonoBehaviour
{
	public Material material;

	private Vector4 offset;

	public Vector2 speed;

	private void Update()
	{
		offset.x = Time.time * speed.x;
		offset.y = Time.time * speed.y;
		material.SetVector("_TextureOffset", offset);
	}
}
