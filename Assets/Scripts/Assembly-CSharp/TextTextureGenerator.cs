using TMPro;
using UnityEngine;

public class TextTextureGenerator : MonoBehaviour
{
	private RenderTexture renderTexture;

	[SerializeField]
	private Camera renderCamera;

	public TMP_Text[] textureTMPPre = new TMP_Text[4];

	private TMP_Text _textMesh;

	private PosterTextData _data;

	private Rect _readRect = new Rect(0f, 0f, 256f, 256f);

	private Vector3 _pos;

	private Vector2 _size;

	public Texture2D GenerateTextTexture(PosterObject poster)
	{
		if (renderTexture == null)
		{
			renderTexture = new RenderTexture(256, 256, 32, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
			renderCamera.targetTexture = renderTexture;
		}
		Texture2D texture2D = new Texture2D(256, 256, TextureFormat.ARGB32, mipChain: false);
		Texture2D texture2D2 = new Texture2D(256, 256, TextureFormat.ARGB32, mipChain: false);
		texture2D.filterMode = FilterMode.Point;
		texture2D2.filterMode = FilterMode.Point;
		Color[] pixels = poster.baseTexture.GetPixels();
		Color[] array = new Color[0];
		LoadPosterData(poster);
		renderCamera.Render();
		RenderTexture.active = renderTexture;
		texture2D2.ReadPixels(_readRect, 0, 0);
		texture2D2.Apply();
		array = texture2D2.GetPixels();
		for (int i = 0; i < pixels.Length; i++)
		{
			pixels[i].r = Mathf.Lerp(pixels[i].r, array[i].r, array[i].a);
			pixels[i].g = Mathf.Lerp(pixels[i].g, array[i].g, array[i].a);
			pixels[i].b = Mathf.Lerp(pixels[i].b, array[i].b, array[i].a);
		}
		texture2D.SetPixels(pixels);
		texture2D.Apply();
		return texture2D;
	}

	public void LoadPosterData(PosterObject poster)
	{
		for (int i = 0; i < textureTMPPre.Length; i++)
		{
			textureTMPPre[i].gameObject.SetActive(value: false);
		}
		for (int j = 0; j < poster.textData.Length; j++)
		{
			_textMesh = textureTMPPre[j];
			_data = poster.textData[j];
			_pos.x = _data.position.x;
			_pos.y = _data.position.z;
			_size.x = _data.size.x;
			_size.y = _data.size.z;
			_textMesh.gameObject.SetActive(value: true);
			_textMesh.rectTransform.sizeDelta = _size;
			_textMesh.rectTransform.anchoredPosition = _pos;
			_textMesh.text = Singleton<LocalizationManager>.Instance.GetLocalizedText(_data.textKey);
			_textMesh.font = _data.font;
			_textMesh.fontSize = _data.fontSize;
			_textMesh.color = _data.color;
			_textMesh.fontStyle = _data.style;
			_textMesh.alignment = _data.alignment;
		}
	}
}
