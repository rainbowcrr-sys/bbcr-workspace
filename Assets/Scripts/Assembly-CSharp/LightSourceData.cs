using System;
using UnityEngine;

[Serializable]
public class LightSourceData
{
	public Transform prefab;

	public IntVector2 position;

	public Color color;

	public int strength;
}
