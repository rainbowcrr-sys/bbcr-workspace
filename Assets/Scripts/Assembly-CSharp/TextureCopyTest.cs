using UnityEngine;

public class TextureCopyTest : MonoBehaviour
{
	[SerializeField]
	private Texture2D toCopy;

	private void Start()
	{
		Texture2D texture2D = new Texture2D(256, 256, TextureFormat.RGB24, mipChain: false, linear: false);
		texture2D.filterMode = FilterMode.Point;
		Color[] pixels = toCopy.GetPixels();
		texture2D.SetPixels(0, 0, 128, 128, pixels);
		texture2D.Apply();
		GetComponent<MeshRenderer>().material.SetTexture("_MainTex", texture2D);
	}
}
