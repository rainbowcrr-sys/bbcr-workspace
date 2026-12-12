using System;
using UnityEngine;

[Serializable]
public class CameraModifier
{
	public Vector3 posOffset;

	public Vector3 rotOffset;

	public CameraModifier(Vector3 posOffset, Vector3 rotOffset)
	{
		this.posOffset = posOffset;
		this.rotOffset = rotOffset;
	}
}
