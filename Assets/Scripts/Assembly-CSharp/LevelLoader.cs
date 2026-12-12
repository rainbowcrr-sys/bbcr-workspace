using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelLoader : LevelBuilder
{
	private LevelData levelData;

	private string dataName = "Unassigned";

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
				dataName = levelAsset.name;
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
				dataName = levelContainer.name;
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
		Debug.Log("Level loader loading " + dataName + ".");
		yield return null;
		Debug.Log("Level loader initializing level.");
		ec.spawnPoint = data.spawnPoint;
		ec.spawnRotation = data.spawnDirection.ToRotation();
		ec.levelSize = data.levelSize;
		ec.tiles = new TileController[ec.levelSize.x, ec.levelSize.z];
		levelSize = ec.levelSize;
		CreateMap();
		if (!editorMode)
		{
			Debug.Log("Level loader initializing heap.");
			ec.InitializeHeap();
			Debug.Log("Heap initialized.");
		}
		yield return null;
		Debug.Log("Level loader setting up rooms.");
		foreach (RoomData room in data.rooms)
		{
			ec.rooms.Add(null);
			CreateArea(ec.rooms, room.type, room.category, ec.rooms.Count - 1, new IntVector2(0, 0), new IntVector2(0, 0), createTile: false);
			RoomController roomController = ec.rooms[ec.rooms.Count - 1];
			roomController.transform.name = "Room" + (ec.rooms.Count - 1) + "_" + room.name;
			roomController.floorTex = room.florTex;
			roomController.wallTex = room.wallTex;
			roomController.ceilingTex = room.ceilTex;
			roomController.GenerateTextureAtlas();
			roomController.doorMats = room.doorMats;
			roomController.offLimits = room.offLimits;
			if (roomController.category == RoomCategory.Office)
			{
				ec.offices.Add(roomController);
			}
			if (roomController.type == RoomType.Hall)
			{
				ec.mainHall = roomController;
			}
			yield return null;
		}
		yield return null;
		Debug.Log("Level loader loading tile data.");
		yield return null;
		TileData[] tile = data.tile;
		foreach (TileData tileData in tile)
		{
			int num = 64;
			if (tileData.type != 16)
			{
				ec.CreateTile(tileData.type, ec.rooms[tileData.roomId].transform, tileData.pos, ec.rooms[tileData.roomId]);
				AddMapTile(tileData.pos);
			}
			if (0 + 1 >= num)
			{
				yield return null;
			}
		}
		Debug.Log("Tile data loaded.");
		yield return null;
		Debug.Log("Level loader setting room size and position data.");
		for (int i = 0; i < ec.rooms.Count; i++)
		{
			IntVector2 position = new IntVector2(levelSize.x, levelSize.z);
			IntVector2 intVector = default;
			for (int j = 0; j < ec.levelSize.x; j++)
			{
				for (int k = 0; k < ec.levelSize.z; k++)
				{
					if (ec.tiles[j, k] != null && ec.tiles[j, k].room == ec.rooms[i])
					{
						if (j < position.x)
						{
							position.x = j;
						}
						if (j > intVector.x)
						{
							intVector.x = j;
						}
						if (k < position.z)
						{
							position.z = k;
						}
						if (k > intVector.z)
						{
							intVector.z = k;
						}
					}
				}
			}
			ec.rooms[i].position = position;
			ec.rooms[i].size.x = intVector.x - position.x + 1;
			ec.rooms[i].size.z = intVector.z - position.z + 1;
			yield return null;
		}
		Debug.Log("Level loader creating exits.");
		if (!editorMode)
		{
			foreach (ExitData exit in data.exits)
			{
				CreateElevator(exit.position, exit.direction, exit.prefab, exit.spawn);
				TileController[] tile2 = ec.elevators[ec.elevators.Count - 1].TileGroup.tile;
				foreach (TileController tileController in tile2)
				{
					ec.UpdateTile(tileController.position);
					AddMapTile(tileController.position);
				}
				if (exit.spawn)
				{
					ec.spawnPoint = ec.elevators[ec.elevators.Count - 1].transform.position + Vector3.up * 5f + ec.elevators[ec.elevators.Count - 1].SpawnOffset();
					ec.spawnRotation = ec.elevators[ec.elevators.Count - 1].dir.ToRotation();
				}
				yield return null;
			}
		}
		Debug.Log("Level loader building doors.");
		foreach (DoorData door in data.doors)
		{
			DoorPlacement placement = new DoorPlacement(ec.rooms[door.roomId], door.doorPre, door.position, door.dir);
			BuildDoorPlacement(placement);
		}
		yield return null;
		Debug.Log("Level loader building windows.");
		foreach (WindowData window in data.windows)
		{
			if (ec.TileFromPos(window.position) != null)
			{
				ec.BuildWindow(ec.TileFromPos(window.position), window.direction, window.window, keepContents: true, editorMode);
			}
		}
		ec.AddWindowsToMap();
		yield return null;
		Debug.Log("Level loader setting up room functions.");
		if (!editorMode)
		{
			for (int m = 0; m < ec.rooms.Count; m++)
			{
				if (data.rooms[m].roomFunction != null)
				{
					if (ec.rooms[m].functionObject != null)
					{
						UnityEngine.Object.Destroy(ec.rooms[m].functionObject);
					}
					RoomFunction roomFunction = UnityEngine.Object.Instantiate(data.rooms[m].roomFunction, ec.rooms[m].transform);
					roomFunction.Initialize(ec.rooms[m]);
					ec.rooms[m].functionObject = roomFunction.gameObject;
				}
			}
		}
		yield return null;
		Debug.Log("Level loader calculating open areas.");
		if (!editorMode)
		{
			TileController[] array = new TileController[4];
			List<Direction>[] array2 = new List<Direction>[4]
			{
				new List<Direction>(),
				new List<Direction>(),
				new List<Direction>(),
				new List<Direction>()
			};
			array2[0].Add(Direction.North);
			array2[0].Add(Direction.East);
			array2[1].Add(Direction.North);
			array2[1].Add(Direction.West);
			array2[2].Add(Direction.South);
			array2[2].Add(Direction.East);
			array2[3].Add(Direction.South);
			array2[3].Add(Direction.West);
			List<Direction> list = new List<Direction>();
			for (int n = 0; n < levelSize.x - 1; n++)
			{
				for (int num2 = 0; num2 < levelSize.z - 1; num2++)
				{
					bool flag = true;
					array[0] = ec.tiles[n, num2];
					array[1] = ec.tiles[n + 1, num2];
					array[2] = ec.tiles[n, num2 + 1];
					array[3] = ec.tiles[n + 1, num2 + 1];
					for (int num3 = 0; num3 < 4; num3++)
					{
						if (array[num3] == null || array[num3].excludeFromOpen)
						{
							flag = false;
							break;
						}
						Directions.FillOpenDirectionsFromBin(list, array[num3].NavBin);
						if (!list.Contains(array2[num3][0]) || !list.Contains(array2[num3][1]))
						{
							flag = false;
							break;
						}
					}
					if (!flag)
					{
						continue;
					}
					TileController[] tile2 = array;
					foreach (TileController tileController2 in tile2)
					{
						tileController2.open = true;
						for (int num4 = 0; num4 < array.Length; num4++)
						{
							if (!tileController2.openTiles.Contains(array[num4]) && tileController2 != array[num4])
							{
								tileController2.openTiles.Add(array[num4]);
							}
						}
					}
					UnityEngine.Object.Instantiate(navQuadPre, ec.navMeshTransform).transform.localPosition = new Vector3((float)n * 10f + 10f, 0f, (float)num2 * 10f + 10f);
				}
			}
			List<OpenTileGroup> openTileGroups = new List<OpenTileGroup>();
			Queue<TileController> openTilesToCheck = new Queue<TileController>();
			for (int i = 0; i < levelSize.x; i++)
			{
				for (int z = 0; z < levelSize.z; z++)
				{
					TileController tileController3 = ec.tiles[i, z];
					if (!(tileController3 != null) || !tileController3.open)
					{
						continue;
					}
					bool flag2 = false;
					foreach (OpenTileGroup item in openTileGroups)
					{
						if (tileController3.openTileGroup == item)
						{
							flag2 = true;
						}
					}
					if (flag2)
					{
						continue;
					}
					OpenTileGroup currentGroup = new OpenTileGroup();
					openTileGroups.Add(currentGroup);
					openTilesToCheck.Clear();
					openTilesToCheck.Enqueue(tileController3);
					while (openTilesToCheck.Count > 0)
					{
						tileController3 = openTilesToCheck.Dequeue();
						tileController3.openTileGroup = currentGroup;
						currentGroup.tiles.Add(tileController3);
						foreach (TileController openTile in tileController3.openTiles)
						{
							if (openTile.openTileGroup != currentGroup && !openTilesToCheck.Contains(openTile))
							{
								openTilesToCheck.Enqueue(openTile);
							}
						}
					}
					yield return null;
					foreach (TileController tile3 in currentGroup.tiles)
					{
						foreach (Direction item2 in Directions.OpenDirectionsFromBin(tile3.ConstBin))
						{
							if (!currentGroup.tiles.Contains(ec.TileFromPos(tile3.position + item2.ToIntVector2())))
							{
								currentGroup.exitTiles.Add(tile3);
							}
						}
					}
					yield return null;
				}
				yield return null;
			}
			ec.BuildNavMesh();
		}
		yield return null;
		Debug.Log("Level loader blocking tiles marked to be blocked.");
		BlockTilesToBlock();
		Debug.Log("Level loader building buttons.");
		List<GameButtonBase> buttons = new List<GameButtonBase>();
		foreach (ButtonData button in data.buttons)
		{
			GameButtonBase gameButtonBase = UnityEngine.Object.Instantiate(button.prefab);
			if (ec.TileFromPos(button.position) != null)
			{
				gameButtonBase.transform.parent = ec.TileFromPos(button.position).transform;
				gameButtonBase.transform.localPosition = Vector3.zero;
			}
			else
			{
				gameButtonBase.transform.parent = ec.transform;
				gameButtonBase.transform.position = new Vector3((float)button.position.x * 10f + 5f, 0f, (float)button.position.z * 10f + 5f);
			}
			gameButtonBase.transform.rotation = button.direction.ToRotation();
			buttons.Add(gameButtonBase);
		}
		yield return null;
		Debug.Log("Level loader loading room objects.");
		for (int num5 = 0; num5 < data.rooms.Count; num5++)
		{
			for (int num6 = 0; num6 < data.rooms[num5].basicObjects.Count; num6++)
			{
				BasicObjectData basicObjectData = data.rooms[num5].basicObjects[num6];
				if (!(basicObjectData.prefab != null))
				{
					continue;
				}
				Transform transform = UnityEngine.Object.Instantiate(basicObjectData.prefab, ec.rooms[num5].objectObject.transform);
				transform.position = basicObjectData.position;
				transform.rotation = basicObjectData.rotation;
				EnvironmentObject component = transform.GetComponent<EnvironmentObject>();
				if (component != null)
				{
					component.Ec = ec;
				}
				for (int num7 = 0; num7 < data.buttons.Count; num7++)
				{
					foreach (ButtonReceiverData receiver in data.buttons[num7].receivers)
					{
						if (receiver.type == ButtonReceiverType.Basic && receiver.receiverRoom == num5 && receiver.receiverIndex == num6)
						{
							buttons[num7].SetUp(transform.GetComponent<IButtonReceiver>());
							break;
						}
					}
				}
			}
		}
		yield return null;
		Debug.Log("Level loader placing items.");
		for (int num8 = 0; num8 < data.rooms.Count; num8++)
		{
			List<Transform> list2 = new List<Transform>();
			for (int num9 = 0; num9 < ec.rooms[num8].objectObject.transform.childCount; num9++)
			{
				list2.Add(ec.rooms[num8].objectObject.transform.GetChild(num9));
			}
			ec.rooms[num8].AddItemSpawns(list2);
			if (data.extraData.potentialItems.Length != 0 && data.rooms[num8].itemValue > 0)
			{
				AddItemsToRoom(ec.rooms[num8], data.extraData.potentialItems, data.rooms[num8].itemValue);
			}
			foreach (ItemData item3 in data.rooms[num8].items)
			{
				Pickup pickup = UnityEngine.Object.Instantiate(pickupPre, ec.rooms[num8].transform);
				pickup.transform.position = new Vector3(item3.position.x, 5f, item3.position.y);
				pickup.item = item3.item;
				ec.items.Add(pickup);
			}
		}
		yield return null;
		Debug.Log("Level loader loading tile based objects.");
		for (int num10 = 0; num10 < data.tbos.Count; num10++)
		{
			TileBasedObjectData tileBasedObjectData = data.tbos[num10];
			if (!(ec.TileFromPos(tileBasedObjectData.position) != null))
			{
				continue;
			}
			TileBasedObject tileBasedObject = UnityEngine.Object.Instantiate(tileBasedObjectData.prefab, ec.TileFromPos(tileBasedObjectData.position).transform);
			tileBasedObject.transform.rotation = tileBasedObjectData.direction.ToRotation();
			tileBasedObject.direction = tileBasedObjectData.direction;
			tileBasedObject.position = tileBasedObjectData.position;
			tileBasedObject.bOffset = tileBasedObjectData.direction.ToIntVector2();
			tileBasedObject.ec = ec;
			for (int num11 = 0; num11 < data.buttons.Count; num11++)
			{
				foreach (ButtonReceiverData receiver2 in data.buttons[num11].receivers)
				{
					if (receiver2.type == ButtonReceiverType.TileBased && receiver2.receiverIndex == num10)
					{
						buttons[num11].SetUp(tileBasedObject.GetComponent<IButtonReceiver>());
						break;
					}
				}
			}
		}
		yield return null;
		Debug.Log("Level loader instantiating object builders.");
		foreach (ObjectBuilderData builder in data.builders)
		{
			UnityEngine.Object.Instantiate(builder.builder, ec.transform).Load(ec, builder.pos, builder.dir);
		}
		yield return null;
		Debug.Log("Level loader loading and generating posters.");
		foreach (PosterData poster in data.posters)
		{
			if (ec.TileFromPos(poster.position) != null && ec.BuildPoster(poster.poster, ec.TileFromPos(poster.position), poster.direction))
			{
				yield return null;
			}
		}
		yield return null;
		Debug.Log("Level loader loading and generating light sources.");
		if (!editorMode && updateLighting)
		{
			ec.standardDarkLevel = data.extraData.minLightColor;
			ec.lightMode = data.extraData.lightMode;
			ec.InitializeLighting();
			foreach (LightSourceData light in data.lights)
			{
				ec.GenerateLight(ec.TileFromPos(light.position), light.color, light.strength);
				if (light.prefab != null)
				{
					UnityEngine.Object.Instantiate(light.prefab, ec.TileFromPos(light.position).transform);
				}
				yield return null;
			}
		}
		yield return null;
		Debug.Log("Level loader loading activities.");
		if (!editorMode)
		{
			for (int num12 = 0; num12 < data.rooms.Count; num12++)
			{
				if (data.rooms[num12].hasActivity)
				{
					Notebook notebook = UnityEngine.Object.Instantiate(notebookPre, ec.rooms[num12].transform);
					Activity activity = UnityEngine.Object.Instantiate(data.rooms[num12].activity.prefab, ec.rooms[num12].transform);
					activity.transform.position = data.rooms[num12].activity.position;
					activity.transform.rotation = data.rooms[num12].activity.direction.ToRotation();
					activity.room = ec.rooms[num12];
					activity.SetNotebook(notebook);
					notebook.transform.position = new Vector3(activity.transform.position.x, 5f, activity.transform.position.z);
					ec.AddNotebook(notebook);
					Singleton<BaseGameManager>.Instance.AddNotebookTotal(1);
				}
			}
		}
		yield return null;
		Debug.Log("Level loader setting up events.");
		if (!editorMode)
		{
			float num13 = data.extraData.initialEventGap;
			List<RandomEvent> list3 = new List<RandomEvent>(data.events);
			List<RandomEvent> list4 = new List<RandomEvent>();
			while (list3.Count > 0)
			{
				int index = UnityEngine.Random.Range(0, list3.Count);
				list4.Add(list3[index]);
				list3.RemoveAt(index);
			}
			foreach (RandomEvent item4 in list4)
			{
				num13 += UnityEngine.Random.Range(data.extraData.minEventGap, data.extraData.maxEventGap);
				RandomEvent randomEvent = UnityEngine.Object.Instantiate(item4, ec.transform);
				randomEvent.Initialize(ec, controlledRNG);
				randomEvent.PremadeSetup();
				randomEvent.SetEventTime(controlledRNG);
				ec.AddEvent(randomEvent, num13);
				num13 += randomEvent.EventTime;
			}
		}
		yield return null;
		Debug.Log("Level loader setting up NPCs to spawn.");
		if (!editorMode)
		{
			ec.npcSpawnTile = new TileController[data.extraData.npcSpawnPoints.Count + data.extraData.totalPotentialNpcsToSpawn];
			for (int num14 = 0; num14 < data.extraData.npcsToSpawn.Count; num14++)
			{
				ec.npcsToSpawn.Add(data.extraData.npcsToSpawn[num14]);
				ec.npcSpawnTile[num14] = ec.TileFromPos(data.extraData.npcSpawnPoints[num14]);
			}
			List<WeightedNPC> list5 = new List<WeightedNPC>(data.extraData.potentialNpcs);
			foreach (NPC item5 in ec.npcsToSpawn)
			{
				for (int num15 = 0; num15 < list5.Count; num15++)
				{
					if (list5[num15].selection == item5)
					{
						list5.RemoveAt(num15);
						num15--;
					}
				}
			}
			for (int num16 = 0; num16 < data.extraData.totalPotentialNpcsToSpawn; num16++)
			{
				if (list5.Count <= 0)
				{
					break;
				}
				NPC nPC = WeightedSelection<NPC>.ControlledRandomSelectionList(WeightedNPC.Convert(list5), controlledRNG);
				ec.npcsToSpawn.Add(nPC);
				for (int num17 = 0; num17 < list5.Count; num17++)
				{
					if (list5[num17].selection == nPC)
					{
						list5.RemoveAt(num17);
						num17--;
					}
				}
			}
		}
		yield return null;
		Debug.Log("Level loader setting NPC spawn points.");
		for (int i = 0; i < ec.npcsToSpawn.Count; i++)
		{
			if (!(ec.npcSpawnTile[i] == null))
			{
				continue;
			}
			List<TileController> list6 = new List<TileController>();
			foreach (RoomController room2 in ec.rooms)
			{
				if (ec.npcsToSpawn[i].spawnableRooms.Contains(room2.category))
				{
					list6.AddRange(room2.AllTilesNoGarbage(includeOffLimits: false, includeWithObjects: true));
				}
			}
			foreach (RoomController hall in halls)
			{
				if (ec.npcsToSpawn[i].spawnableRooms.Contains(hall.category))
				{
					list6.AddRange(hall.AllTilesNoGarbage(includeOffLimits: false, includeWithObjects: true));
				}
			}
			if (list6.Count > 0)
			{
				TileController tileController4 = list6[controlledRNG.Next(0, list6.Count)];
				ec.npcSpawnTile[i] = tileController4;
			}
			yield return null;
		}
		yield return null;
		if (!editorMode && Singleton<CoreGameManager>.Instance.GetCamera(0) != null)
		{
			Singleton<CoreGameManager>.Instance.GetCamera(0).StopRendering(val: false);
		}
		levelInProgress = false;
		levelCreated = true;
		Debug.Log("Level loader finished loading!");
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
