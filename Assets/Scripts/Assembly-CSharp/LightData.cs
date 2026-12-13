using System;

[Serializable]
public class LightData
{
	public TileController source;

	public int distance;

	public LightData(TileController source, int distance)
	{
		this.source = source;
		this.distance = distance;
	}
}
