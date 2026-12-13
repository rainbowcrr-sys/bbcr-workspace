using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GlitchBaldiButton : MonoBehaviour
{
	private List<Material> mats = new List<Material>();

	[SerializeField]
	private Image[] image;

	private void Awake()
	{
		for (int i = 0; i < image.Length; i++)
		{
			image[i].material = new Material(image[i].material);
			mats.Add(image[i].material);
		}
	}

	public void Activate()
	{
		foreach (Material mat in mats)
		{
			mat.SetInt("_ColorGlitching", 1);
			mat.SetFloat("_ColorGlitchVal", Random.Range(0f, 4096f));
			mat.SetFloat("_ColorGlitchPercent", 0.5f);
			mat.SetInt("_ChunkGlitch", 1);
			mat.SetFloat("_ChunkGlitchThreshold", 0.4f);
			mat.SetFloat("_ChunkGlitchFullThreshold", 1f);
		}
	}

	public void Deactivate()
	{
		foreach (Material mat in mats)
		{
			mat.SetInt("_ColorGlitching", 0);
		}
	}
}
