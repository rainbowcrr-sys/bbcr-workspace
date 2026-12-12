using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class RoomData
{
	public string name = "";

	public RoomCategory category;

	public RoomType type;

	public Material florMat;

	public Material wallMat;

	public Material ceilMat;

	public Texture2D florTex;

	public Texture2D wallTex;

	public Texture2D ceilTex;

	public StandardDoorMats doorMats;

	public bool hasActivity;

	public bool offLimits;

	public ActivityData activity;

	public RoomFunction roomFunction;

	public List<BasicObjectData> basicObjects = new List<BasicObjectData>();

	public List<ItemData> items = new List<ItemData>();

	public int itemValue;
}
