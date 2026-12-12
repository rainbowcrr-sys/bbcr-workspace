using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Navigator : MonoBehaviour
{
	public EnvironmentController ec;

	public NPC npc;

	[SerializeField]
	protected CharacterController cc;

	[SerializeField]
	protected Collider collider;

	[SerializeField]
	protected ActivityModifier am;

	public TileController _startTile;

	public TileController _targetTile;

	protected NavMeshPath _navMeshPath;

	protected NavMeshHit _startHit;

	protected NavMeshHit _targetHit;

	[SerializeField]
	protected float radius = 2f;

	public float maxSpeed = 15f;

	public float accel = 15f;

	public float speed;

	public float _distanceToTravel;

	protected int[,] heatMap;

	protected IntVector2 heatMapSize;

	protected TileController currentTargetTile;

	protected TileController currentStartTile;

	protected TileController currentTile;

	protected bool beenMoved;

	[SerializeField]
	protected bool avoidRooms;

	[SerializeField]
	protected bool useHeatMap;

	[SerializeField]
	protected bool preciseTarget = true;

	[SerializeField]
	protected bool autoRotate = true;

	[SerializeField]
	protected bool decelerate;

	protected bool exitingOpen;

	protected bool recalculatePath;

	protected bool wandering;

	protected Vector3 destination;

	protected Vector3 velocity;

	protected Vector3 realVelocity;

	protected List<Vector3> destinationPoints = new List<Vector3>();

	public List<PassableObstacle> passableObstacles = new List<PassableObstacle>();

	protected IntVector2 _gridPosition;

	protected IntVector2 previousPosition;

	protected IntVector2 _avoidPosition;

	protected Vector3 expectedPosition;

	protected IntVector2 _travelVector;

	public List<Direction> currentDirs = new List<Direction>();

	protected List<Direction> _potentialDirs = new List<Direction>();

	protected List<Direction> _potentialDirsCheck = new List<Direction>();

	protected List<Direction> _exitCheckDirs = new List<Direction>();

	protected List<TileController> _path = new List<TileController>();

	protected List<TileController> _potentialExits = new List<TileController>();

	public bool HasDestination => destinationPoints.Count > 0;

	public bool HasTarget => currentTargetTile != null;

	public Vector3 NextPoint
	{
		get
		{
			if (destinationPoints.Count > 0)
			{
				return destinationPoints[0];
			}
			return base.transform.position;
		}
	}

	public Vector3 CurrentDestination
	{
		get
		{
			if (destinationPoints.Count > 0)
			{
				return destinationPoints[destinationPoints.Count - 1];
			}
			return Vector3.zero;
		}
	}

	public Vector3 Velocity => realVelocity;

	public float Acceleration
	{
		get
		{
			if (!decelerate)
			{
				return accel * Time.deltaTime * ec.NpcTimeScale;
			}
			return accel * Time.deltaTime * ec.NpcTimeScale * Mathf.Sign(maxSpeed - speed);
		}
	}

	public CharacterController Cc => cc;

	public float Radius => radius;

	public ActivityModifier Am => am;

	public float Speed => speed;

	public bool Wandering => wandering;

	private void Awake()
	{
		_navMeshPath = new NavMeshPath();
	}

	private void Start()
	{
		for (int i = 0; i < Singleton<CoreGameManager>.Instance.setPlayers; i++)
		{
			Physics.IgnoreCollision(cc, Singleton<CoreGameManager>.Instance.GetPlayer(i).GetComponent<Collider>(), ignore: true);
		}
		if (collider != null)
		{
			Physics.IgnoreCollision(cc, collider, ignore: true);
		}
		foreach (NPC npc in ec.Npcs)
		{
			Physics.IgnoreCollision(cc, npc.Navigator.Cc, ignore: true);
			Physics.IgnoreCollision(cc, npc.Navigator.collider, ignore: true);
			Physics.IgnoreCollision(collider, npc.Navigator.cc, ignore: true);
		}
		if (useHeatMap)
		{
			heatMapSize.x = ec.levelSize.x;
			heatMapSize.z = ec.levelSize.z;
			heatMap = new int[heatMapSize.x, heatMapSize.z];
		}
		expectedPosition = base.transform.position;
	}

	private void Update()
	{
		Vector3 position = base.transform.position;
		if (expectedPosition != base.transform.position)
		{
			beenMoved = true;
		}
		else
		{
			beenMoved = false;
		}
		if (previousPosition.x != GetGridPosition(base.transform.localPosition).x || previousPosition.z != GetGridPosition(base.transform.localPosition).z)
		{
			if (realVelocity.magnitude > 0f)
			{
				Directions.DirsFromVector3(realVelocity, currentDirs);
			}
			if (currentTile != currentStartTile && beenMoved)
			{
				if (currentTargetTile != null)
				{
					FindPath(base.transform.position, currentTargetTile.transform.position);
				}
				else
				{
					ClearDestination();
					npc.DestinationEmpty();
				}
			}
			if (useHeatMap)
			{
				heatMap[_gridPosition.x, _gridPosition.z] = 0;
				UpdateHeatMap();
			}
			previousPosition = _gridPosition;
		}
		if (!decelerate)
		{
			speed = Mathf.Min(speed + accel * Time.deltaTime * ec.NpcTimeScale, maxSpeed);
		}
		else
		{
			speed += Mathf.Clamp(accel * Time.deltaTime * ec.NpcTimeScale * Mathf.Sign(maxSpeed - speed), Mathf.Abs(maxSpeed - speed) * -1f, Mathf.Abs(maxSpeed - speed));
		}
		if (destinationPoints.Count > 0)
		{
			destination = destinationPoints[0];
			_distanceToTravel = npc.DistanceCheck(speed * am.Multiplier * Time.deltaTime * ec.NpcTimeScale);
			while ((destination - base.transform.position).magnitude <= _distanceToTravel && destinationPoints.Count > 0 && speed > 0f)
			{
				_distanceToTravel -= (destination - base.transform.position).magnitude;
				base.transform.position = destination;
				destinationPoints.RemoveAt(0);
				if (destinationPoints.Count > 0)
				{
					destination = destinationPoints[0];
					continue;
				}
				currentTargetTile = null;
				npc.DestinationEmpty();
				bool flag = false;
				foreach (Vector3 destinationPoint in destinationPoints)
				{
					if (destinationPoint != base.transform.position)
					{
						flag = true;
					}
				}
				if (!flag)
				{
					destinationPoints.Clear();
				}
				else
				{
					destination = destinationPoints[0];
				}
			}
			velocity = (destination - base.transform.position).normalized * _distanceToTravel;
			base.transform.position += velocity;
			expectedPosition = base.transform.position;
		}
		else
		{
			expectedPosition = base.transform.position;
		}
		if (am.Addend.magnitude > 0f)
		{
			cc.Move(am.Addend);
		}
		realVelocity = base.transform.position - position;
		if (autoRotate && realVelocity.magnitude != 0f)
		{
			base.transform.rotation = Quaternion.LookRotation(realVelocity.z * Vector3.forward + realVelocity.x * Vector3.right, Vector3.up);
		}
	}

	protected IntVector2 GetGridPosition(Vector3 position)
	{
		_gridPosition.x = Mathf.FloorToInt(position.x / 10f);
		_gridPosition.z = Mathf.FloorToInt(position.z / 10f);
		currentTile = ec.TileFromPos(_gridPosition);
		return _gridPosition;
	}

	public void FindPath(Vector3 startPos, Vector3 targetPos)
	{
		targetPos.y = 5f + ec.Height;
		_startTile = ec.TileFromPos(GetGridPosition(startPos));
		_targetTile = ec.TileFromPos(GetGridPosition(targetPos));
		if (_targetTile == currentTargetTile && (_startTile == currentStartTile || !beenMoved) && !recalculatePath)
		{
			if (preciseTarget)
			{
				if (destinationPoints.Count > 0)
				{
					destinationPoints[destinationPoints.Count - 1] = targetPos;
				}
				else
				{
					destinationPoints.Add(targetPos);
				}
			}
			return;
		}
		TempOpenObstacles();
		ec.FindPath(_startTile, _targetTile, PathType.Nav, out _path, out var success);
		TempCloseObstacles();
		if (success)
		{
			currentTargetTile = _targetTile;
			currentStartTile = _startTile;
			ConvertPath(_path, targetPos);
			wandering = false;
		}
		else
		{
			ClearDestination();
		}
	}

	public void CheckPath()
	{
		if (destinationPoints.Count > 0)
		{
			recalculatePath = true;
			FindPath(base.transform.position, destinationPoints[destinationPoints.Count - 1]);
			recalculatePath = false;
		}
	}

	public void ConvertPath(List<TileController> path, Vector3 targetPos)
	{
		targetPos.y = 5f + ec.Height;
		TileController firstOpenTile = null;
		TileController tileController = null;
		bool flag = false;
		destinationPoints.Clear();
		while (path.Count > 0)
		{
			if (path[0].open)
			{
				if (flag)
				{
					if (path[0].openTiles.Contains(tileController))
					{
						tileController = path[0];
					}
					else
					{
						BuildNavPath(firstOpenTile, tileController);
						firstOpenTile = path[0];
						tileController = path[0];
					}
				}
				else
				{
					flag = true;
					firstOpenTile = path[0];
					tileController = path[0];
				}
				if (path.Count == 1)
				{
					BuildNavPath(firstOpenTile, tileController);
				}
			}
			else
			{
				if (flag)
				{
					flag = false;
					BuildNavPath(firstOpenTile, tileController);
				}
				destinationPoints.Add(path[0].transform.position + Vector3.up * (5f + ec.Height));
				Debug.DrawRay(path[0].transform.position, Vector3.up * 10f, Color.red, 5f);
			}
			path.RemoveAt(0);
		}
		if (destinationPoints.Count > 1 && (destinationPoints[1] - base.transform.position).magnitude < (destinationPoints[1] - destinationPoints[0]).magnitude)
		{
			destinationPoints.RemoveAt(0);
		}
		if (preciseTarget)
		{
			destinationPoints.Add(Vector3.right * targetPos.x + Vector3.up * (5f + ec.Height) + Vector3.forward * targetPos.z);
		}
		if (destinationPoints.Count > 2 && (destinationPoints[destinationPoints.Count - 3] - destinationPoints[destinationPoints.Count - 1]).magnitude < (destinationPoints[destinationPoints.Count - 3] - destinationPoints[destinationPoints.Count - 2]).magnitude)
		{
			destinationPoints.RemoveAt(destinationPoints.Count - 2);
		}
	}

	protected void BuildNavPath(TileController firstOpenTile, TileController lastOpenTile)
	{
		NavMesh.SamplePosition(firstOpenTile.transform.position, out _startHit, 5f, -1);
		NavMesh.SamplePosition(lastOpenTile.transform.position, out _targetHit, 5f, -1);
		NavMesh.CalculatePath(_startHit.position, _targetHit.position, -1, _navMeshPath);
		Vector3[] corners = _navMeshPath.corners;
		for (int i = 0; i < corners.Length; i++)
		{
			Vector3 start = corners[i];
			destinationPoints.Add(Vector3.zero + Vector3.right * start.x + Vector3.forward * start.z + Vector3.up * (5f + ec.Height));
			Debug.DrawRay(start, Vector3.up * 10f, Color.green, 5f);
		}
	}

	public void ClearDestination()
	{
		destinationPoints.Clear();
		currentTargetTile = null;
		currentStartTile = null;
		exitingOpen = false;
	}

	public void SkipCurrentDestinationPoint()
	{
		if (destinationPoints.Count > 1)
		{
			destinationPoints.RemoveAt(0);
		}
	}

	public void FindPathAvoid(Vector3 target, Vector3 avoidee)
	{
		_avoidPosition = IntVector2.GetGridPosition(avoidee);
		if (!(ec.TileFromPos(_avoidPosition) != null))
		{
			return;
		}
		int navBin = ec.TileFromPos(_avoidPosition).NavBin;
		for (int i = 0; i < 4; i++)
		{
			if ((navBin & (1 << i)) == 0)
			{
				ec.TileFromPos(_avoidPosition).SilentBlock((Direction)i, block: true);
			}
		}
		FindPath(base.transform.position, target);
		for (int j = 0; j < 4; j++)
		{
			if ((navBin & (1 << j)) == 0)
			{
				ec.TileFromPos(_avoidPosition).SilentBlock((Direction)j, block: false);
			}
		}
	}

	public void RunFrom(Vector3 avoidee)
	{
		GetGridPosition(base.transform.position);
		_avoidPosition = IntVector2.GetGridPosition(avoidee);
		if ((float)_avoidPosition.x <= (float)ec.levelSize.x / 2f && (float)_avoidPosition.z <= (float)ec.levelSize.z / 2f)
		{
			FindPathAvoid(ec.ClosestTileFromPos(new IntVector2(ec.levelSize.x - 1, ec.levelSize.z - 1)).transform.position, avoidee);
		}
		else if ((float)_avoidPosition.x > (float)ec.levelSize.x / 2f && (float)_avoidPosition.z <= (float)ec.levelSize.z / 2f)
		{
			FindPathAvoid(ec.ClosestTileFromPos(new IntVector2(0, ec.levelSize.z - 1)).transform.position, avoidee);
		}
		else if ((float)_avoidPosition.x <= (float)ec.levelSize.x / 2f && (float)_avoidPosition.z > (float)ec.levelSize.z / 2f)
		{
			FindPathAvoid(ec.ClosestTileFromPos(new IntVector2(ec.levelSize.x - 1, 0)).transform.position, avoidee);
		}
		else
		{
			FindPathAvoid(ec.ClosestTileFromPos(new IntVector2(0, 0)).transform.position, avoidee);
		}
	}

	public void WanderRandom()
	{
		destinationPoints.Clear();
		currentStartTile = ec.TileFromPos(GetGridPosition(base.transform.position));
		Directions.FillOpenDirectionsFromBin(_potentialDirs, ec.TileFromPos(GetGridPosition(base.transform.position)).NavBin);
		if (currentStartTile.open && !exitingOpen)
		{
			WanderOpenGroup(currentStartTile);
		}
		else
		{
			if (exitingOpen)
			{
				for (int i = 0; i < _potentialDirs.Count; i++)
				{
					if (currentStartTile.openTileGroup.tiles.Contains(ec.TileFromPos(currentStartTile.position + _potentialDirs[i].ToIntVector2())))
					{
						_potentialDirs.RemoveAt(i);
						i--;
					}
				}
				if (_potentialDirs.Count < 1)
				{
					Directions.FillOpenDirectionsFromBin(_potentialDirs, ec.TileFromPos(GetGridPosition(base.transform.position)).NavBin);
				}
			}
			exitingOpen = false;
			if (avoidRooms && currentStartTile.room.type != RoomType.Room)
			{
				for (int j = 0; j < _potentialDirs.Count; j++)
				{
					if (ec.TileFromPos(_gridPosition + _potentialDirs[j].ToIntVector2()).room.type != RoomType.Hall)
					{
						_potentialDirs.RemoveAt(j);
						j--;
					}
				}
			}
			_potentialDirsCheck.Clear();
			_potentialDirsCheck.AddRange(_potentialDirs);
			foreach (Direction currentDir in currentDirs)
			{
				_potentialDirsCheck.Remove(currentDir.GetOpposite());
			}
			if (_potentialDirsCheck.Count > 0)
			{
				_potentialDirs.Clear();
				_potentialDirs.AddRange(_potentialDirsCheck);
			}
			if (_potentialDirs.Count > 0)
			{
				Direction direction = _potentialDirs[Random.Range(0, _potentialDirs.Count)];
				_travelVector = direction.ToIntVector2();
				destinationPoints.Add(ec.tiles[_gridPosition.x + _travelVector.x, _gridPosition.z + _travelVector.z].transform.position.x * Vector3.right + ec.tiles[_gridPosition.x + _travelVector.x, _gridPosition.z + _travelVector.z].transform.position.z * Vector3.forward + Vector3.up * (5f + ec.Height));
			}
		}
		wandering = true;
	}

	public void WanderRounds()
	{
		int num = 0;
		IntVector2 gridPosition = GetGridPosition(base.transform.localPosition);
		currentStartTile = ec.TileFromPos(GetGridPosition(base.transform.position));
		destinationPoints.Clear();
		if (currentStartTile.open && !exitingOpen)
		{
			WanderOpenGroup(currentStartTile);
		}
		else
		{
			Directions.FillOpenDirectionsFromBin(_potentialDirs, ec.TileFromPos(gridPosition).NavBin);
			if (exitingOpen)
			{
				for (int i = 0; i < _potentialDirs.Count; i++)
				{
					if (currentStartTile.openTileGroup.tiles.Contains(ec.TileFromPos(currentStartTile.position + _potentialDirs[i].ToIntVector2())))
					{
						_potentialDirs.RemoveAt(i);
						i--;
					}
				}
				if (_potentialDirs.Count < 1)
				{
					Directions.FillOpenDirectionsFromBin(_potentialDirs, ec.TileFromPos(GetGridPosition(base.transform.position)).NavBin);
				}
			}
			exitingOpen = false;
			foreach (Direction potentialDir in _potentialDirs)
			{
				if (gridPosition.x >= 0 && gridPosition.x < ec.levelSize.x && gridPosition.z >= 0 && gridPosition.z < ec.levelSize.z && heatMap[gridPosition.x + potentialDir.ToIntVector2().x, gridPosition.z + potentialDir.ToIntVector2().z] > num)
				{
					num = heatMap[gridPosition.x + potentialDir.ToIntVector2().x, gridPosition.z + potentialDir.ToIntVector2().z];
				}
			}
			for (int j = 0; j < _potentialDirs.Count; j++)
			{
				if (heatMap[gridPosition.x + _potentialDirs[j].ToIntVector2().x, gridPosition.z + _potentialDirs[j].ToIntVector2().z] < num || (avoidRooms && ec.TileFromPos(gridPosition + _potentialDirs[j].ToIntVector2()).room.type == RoomType.Room && currentStartTile.room.type != RoomType.Room))
				{
					_potentialDirs.RemoveAt(j);
					j--;
				}
			}
			if (_potentialDirs.Count > 0)
			{
				Direction direction = _potentialDirs[Random.Range(0, _potentialDirs.Count)];
				_travelVector = direction.ToIntVector2();
				destinationPoints.Add(ec.tiles[_gridPosition.x + _travelVector.x, _gridPosition.z + _travelVector.z].transform.position.x * Vector3.right + ec.tiles[_gridPosition.x + _travelVector.x, _gridPosition.z + _travelVector.z].transform.position.z * Vector3.forward + Vector3.up * (5f + ec.Height));
			}
		}
		wandering = true;
	}

	public void WanderStraight()
	{
		IntVector2 gridPosition = GetGridPosition(base.transform.localPosition);
		currentStartTile = ec.TileFromPos(GetGridPosition(base.transform.position));
		destinationPoints.Clear();
		Directions.FillOpenDirectionsFromBin(_potentialDirs, ec.TileFromPos(gridPosition).NavBin);
		wandering = true;
	}

	protected void WanderOpenGroup(TileController startTile)
	{
		_potentialExits.Clear();
		_potentialExits.AddRange(startTile.openTileGroup.exitTiles);
		for (int i = 0; i < _potentialExits.Count; i++)
		{
			Directions.FillOpenDirectionsFromBin(_exitCheckDirs, _potentialExits[i].NavBin);
			for (int j = 0; j < _exitCheckDirs.Count; j++)
			{
				if (_potentialExits[i].openTileGroup.tiles.Contains(ec.TileFromPos(_potentialExits[i].position + _exitCheckDirs[j].ToIntVector2())))
				{
					_exitCheckDirs.RemoveAt(j);
					j--;
				}
			}
			if (_exitCheckDirs.Count < 1)
			{
				_potentialExits.RemoveAt(i);
				i--;
			}
		}
		if (_potentialExits.Count > 1)
		{
			_potentialExits.Remove(startTile);
			BuildNavPath(startTile, _potentialExits[Random.Range(0, _potentialExits.Count)]);
			exitingOpen = true;
		}
		else if (_potentialExits.Count == 1 && _potentialExits[0] != startTile)
		{
			BuildNavPath(startTile, _potentialExits[0]);
			exitingOpen = true;
		}
		else if (startTile.openTileGroup.tiles.Count > 0)
		{
			BuildNavPath(startTile, startTile.openTileGroup.randomOpenTile(startTile));
			exitingOpen = false;
		}
	}

	private void TempOpenObstacles()
	{
		foreach (PassableObstacle passableObstacle in passableObstacles)
		{
			if (passableObstacle == PassableObstacle.Window)
			{
				ec.TempOpenWindows();
			}
		}
	}

	private void TempCloseObstacles()
	{
		foreach (PassableObstacle passableObstacle in passableObstacles)
		{
			if (passableObstacle == PassableObstacle.Window)
			{
				ec.TempCloseWindows();
			}
		}
	}

	public void SetSpeed(float val)
	{
		speed = val;
		if (maxSpeed < val)
		{
			maxSpeed = val;
		}
	}

	public void DebugPath()
	{
		FindPath(base.transform.position, Singleton<CoreGameManager>.Instance.GetPlayer(0).transform.position);
	}

	public List<Vector3> NewListOfDestinationPoints()
	{
		return new List<Vector3>(destinationPoints);
	}

	protected void UpdateHeatMap()
	{
		for (int i = 0; i < heatMapSize.x; i++)
		{
			for (int j = 0; j < heatMapSize.z; j++)
			{
				heatMap[i, j]++;
			}
		}
	}
}
