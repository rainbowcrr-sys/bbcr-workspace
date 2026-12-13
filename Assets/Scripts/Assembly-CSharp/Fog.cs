using System;
using UnityEngine;

[Serializable]
public class Fog
{
	public Color color = Color.black;

	public float startDist;

	public float maxDist;

	public float strength;

	public int priority;
}
