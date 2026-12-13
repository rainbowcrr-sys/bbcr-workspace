using System.Collections.Generic;
using UnityEngine;

public class LightController
{
	private Color color = Color.white;

	private List<LightData> lightSources = new List<LightData>();

	private EnvironmentController ec;

	public Color Color => color;

	public void Initialize(EnvironmentController ec)
	{
		this.ec = ec;
		color = ec.standardDarkLevel;
	}

	public void AddSource(TileController source, int distance)
	{
		for (int i = 0; i < lightSources.Count; i++)
		{
			if (lightSources[i].source == source)
			{
				return;
			}
		}
		lightSources.Add(new LightData(source, distance));
		UpdateLighting();
	}

	public void RemoveSource(TileController source)
	{
		for (int i = 0; i < lightSources.Count; i++)
		{
			if (lightSources[i].source == source)
			{
				lightSources.RemoveAt(i);
				i--;
			}
		}
	}

	public void UpdateLighting()
	{
		color = Color.black;
		foreach (LightData lightSource in lightSources)
		{
			if (ec.lightMode == LightMode.Greatest)
			{
				color.r = Mathf.Max(color.r, lightSource.source.CurrentColor.r * (1f - Mathf.Clamp((float)lightSource.distance / (float)lightSource.source.lightStrength, 0f, 1f)));
				color.g = Mathf.Max(color.g, lightSource.source.CurrentColor.g * (1f - Mathf.Clamp((float)lightSource.distance / (float)lightSource.source.lightStrength, 0f, 1f)));
				color.b = Mathf.Max(color.b, lightSource.source.CurrentColor.b * (1f - Mathf.Clamp((float)lightSource.distance / (float)lightSource.source.lightStrength, 0f, 1f)));
			}
			else if (ec.lightMode == LightMode.Additive)
			{
				color += lightSource.source.CurrentColor * (1f - Mathf.Clamp((float)lightSource.distance / (float)lightSource.source.lightStrength, 0f, 1f));
			}
			else if (ec.lightMode == LightMode.Cumulative)
			{
				color += lightSource.source.CurrentColor * (1f - Mathf.Clamp((float)lightSource.distance / (float)lightSource.source.lightStrength, 0f, 1f)) * (Color.white - color);
			}
		}
		color.r = Mathf.Lerp(ec.standardDarkLevel.r, 1f, color.r);
		color.g = Mathf.Lerp(ec.standardDarkLevel.g, 1f, color.g);
		color.b = Mathf.Lerp(ec.standardDarkLevel.b, 1f, color.b);
	}
}
