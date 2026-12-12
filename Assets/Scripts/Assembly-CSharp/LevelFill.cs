using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelFill : LevelBuilder
{
	private LevelData levelData;

	[SerializeField]
	private bool loadOnStart;

	private bool editorMode;

	public LevelData LevelData
	{
		set
		{
			levelData = value;
		}
	}

	public bool EditorMode
	{
		get
		{
			return editorMode;
		}
		set
		{
			editorMode = value;
		}
	}

	public override void StartGenerate()
	{
		levelCreated = false;
		levelInProgress = true;
		controlledRNG = new System.Random(Singleton<CoreGameManager>.Instance.Seed());
		base.StartGenerate();
		LevelData levelData = new LevelData();
		if (this.levelData == null)
		{
			if (levelAsset != null)
			{
				levelData = LevelData.ConvertFromAsset(levelAsset);
				if (extraAsset != null)
				{
					levelData.extraData = ExtraLevelData.ConvertFromAsset(extraAsset);
				}
				else
				{
					levelData.extraData = new ExtraLevelData();
				}
			}
			else if (levelContainer != null)
			{
				levelData = LevelData.ConvertFromContainer(levelContainer);
				if (extraAsset != null)
				{
					levelData.extraData = ExtraLevelData.ConvertFromAsset(extraAsset);
				}
				else
				{
					levelData.extraData = new ExtraLevelData();
				}
			}
		}
		else
		{
			levelData = this.levelData;
		}
		StartCoroutine(Load(levelData));
	}

	private IEnumerator Load(LevelData data)
	{
		yield return null;
		ec.spawnPoint = data.spawnPoint;
		ec.spawnRotation = data.spawnDirection.ToRotation();
		ec.levelSize = new IntVector2(256, 256);
		ec.tiles = new TileController[256, 256];
		levelSize = ec.levelSize;
		CreateMap();
		if (!editorMode)
		{
			ec.InitializeHeap();
		}
		yield return null;
		using (List<RoomData>.Enumerator enumerator = data.rooms.GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				RoomData current = enumerator.Current;
				ec.rooms.Add(null);
				CreateArea(ec.rooms, current.type, current.category, ec.rooms.Count - 1, new IntVector2(0, 0), new IntVector2(0, 0), createTile: false);
				RoomController roomController = ec.rooms[ec.rooms.Count - 1];
				roomController.transform.name = "Room" + (ec.rooms.Count - 1) + "_" + current.name;
				roomController.floorMat = current.florMat;
				roomController.wallMat = current.wallMat;
				roomController.ceilingMat = current.ceilMat;
				roomController.GenerateTextureAtlas();
				roomController.doorMats = current.doorMats;
				if (roomController.category == RoomCategory.Office)
				{
					ec.offices.Add(roomController);
				}
				if (roomController.type == RoomType.Hall)
				{
					ec.mainHall = roomController;
				}
			}
		}
		yield return null;
		for (int i = 0; i < 256; i++)
		{
			for (int j = 0; j < 256; j++)
			{
				ec.CreateTile(15, ec.rooms[0].transform, new IntVector2(i, j), ec.rooms[0]);
			}
		}
		levelInProgress = false;
		levelCreated = true;
		_ = editorMode;
		if (Singleton<PlayerFileManager>.Instance.vsync)
		{
			QualitySettings.vSyncCount = 1;
		}
		else
		{
			QualitySettings.vSyncCount = 0;
		}
	}
}
