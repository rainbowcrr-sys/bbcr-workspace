using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ExtraLevelData
{
	public List<NPC> npcsToSpawn = new List<NPC>();

	public List<IntVector2> npcSpawnPoints = new List<IntVector2>();

	public List<WeightedNPC> potentialNpcs = new List<WeightedNPC>();

	public WeightedItemObject[] potentialItems = new WeightedItemObject[0];

	public int totalPotentialNpcsToSpawn = 1;

	public Color minLightColor = Color.black;

	public LightMode lightMode = LightMode.Cumulative;

	public float initialEventGap = 30f;

	public float minEventGap = 45f;

	public float maxEventGap = 180f;

	public static ExtraLevelData ConvertFromAsset(ExtraLevelDataAsset asset)
	{
		ExtraLevelData extraLevelData = new ExtraLevelData();
		extraLevelData.npcsToSpawn = new List<NPC>(asset.npcsToSpawn);
		extraLevelData.potentialNpcs = new List<WeightedNPC>(asset.potentialNpcs);
		extraLevelData.potentialItems = new WeightedItemObject[asset.potentialItems.Length];
		for (int i = 0; i < extraLevelData.potentialItems.Length; i++)
		{
			extraLevelData.potentialItems[i] = asset.potentialItems[i];
		}
		extraLevelData.totalPotentialNpcsToSpawn = asset.totalPotentialNpcsToSpawn;
		extraLevelData.npcSpawnPoints = new List<IntVector2>(asset.npcSpawnPoints);
		extraLevelData.minLightColor = asset.minLightColor;
		extraLevelData.lightMode = asset.lightMode;
		extraLevelData.initialEventGap = asset.initialEventGap;
		extraLevelData.minEventGap = asset.minEventGap;
		extraLevelData.maxEventGap = asset.maxEventGap;
		return extraLevelData;
	}
}
