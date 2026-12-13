using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotoHall : EnvironmentObject, IButtonReceiver
{
	[SerializeField]
	private MeshRenderer cylinder;

	[SerializeField]
	private TileController tile;

	private Vector3 _rotation;

	[SerializeField]
	private CylinderShape cylinderShape;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audStart;

	[SerializeField]
	private SoundObject audLoop;

	[SerializeField]
	private SoundObject audEnd;

	[SerializeField]
	private Direction currentDir;

	private List<Direction> _dirsToUnblock = new List<Direction>();

	[SerializeField]
	private float speed = 18f;

	[SerializeField]
	private bool clockwise = true;

	private bool moving;

	public void ButtonPressed(bool val)
	{
		Rotate();
	}

	private void Rotate()
	{
		if (!moving)
		{
			if (clockwise)
			{
				Direction nextDirection = GetNextDirection(1);
				Debug.Log("Target dir = " + nextDirection);
				StartCoroutine(Rotator(1, nextDirection));
			}
			else
			{
				Direction nextDirection2 = GetNextDirection(-1);
				StartCoroutine(Rotator(-1, nextDirection2));
			}
		}
	}

	private Direction GetNextDirection(int val)
	{
		int num = (int)currentDir;
		for (int i = 0; num == (int)currentDir || (!CheckDirections((Direction)num) && i < 4); i++)
		{
			num += val;
			if (num > 3)
			{
				num = 0;
			}
			else if (num < 0)
			{
				num = 3;
			}
		}
		return (Direction)num;
	}

	private void Block()
	{
		foreach (Direction item in Directions.All())
		{
			tile.Block(item, block: true);
			TileController tileController = ec.TileFromPos(tile.position + item.ToIntVector2());
			if (tileController != null && tileController.ConstNavigable(item.GetOpposite()))
			{
				tileController.Block(item.GetOpposite(), block: true);
			}
		}
	}

	private void UnblockAll()
	{
		foreach (Direction item in Directions.All())
		{
			tile.Block(item, block: false);
			TileController tileController = ec.TileFromPos(tile.position + item.ToIntVector2());
			if (tileController != null && tileController.ConstNavigable(item.GetOpposite()))
			{
				tileController.Block(item.GetOpposite(), block: false);
			}
		}
	}

	private void Unblock()
	{
		_dirsToUnblock.Clear();
		if (cylinderShape == CylinderShape.Straight)
		{
			_dirsToUnblock.Add(currentDir);
			_dirsToUnblock.Add(currentDir.GetOpposite());
		}
		else
		{
			_dirsToUnblock.Add(currentDir);
			int num = (int)(currentDir + 1);
			if (num > 3)
			{
				num = 0;
			}
			_dirsToUnblock.Add((Direction)num);
		}
		foreach (Direction item in _dirsToUnblock)
		{
			TileController tileController = ec.TileFromPos(tile.position + item.ToIntVector2());
			if (tileController != null && tileController.ConstNavigable(item.GetOpposite()))
			{
				tile.Block(item, block: false);
				tileController.Block(item.GetOpposite(), block: false);
			}
		}
	}

	private bool CheckDirections(Direction dir)
	{
		_dirsToUnblock.Clear();
		if (cylinderShape == CylinderShape.Straight)
		{
			_dirsToUnblock.Add(dir);
			_dirsToUnblock.Add(dir.GetOpposite());
		}
		else
		{
			_dirsToUnblock.Add(dir);
			int num = (int)(dir + 1);
			if (num > 3)
			{
				num = 0;
			}
			_dirsToUnblock.Add((Direction)num);
		}
		foreach (Direction item in _dirsToUnblock)
		{
			TileController tileController = ec.TileFromPos(tile.position + item.ToIntVector2());
			if (!(tileController != null) || !tileController.ConstNavigable(item.GetOpposite()))
			{
				return false;
			}
		}
		return true;
	}

	private IEnumerator Rotator(int spinVal, Direction targetDir)
	{
		moving = true;
		UnblockAll();
		Block();
		audMan.QueueAudio(audStart);
		audMan.QueueAudio(audLoop);
		audMan.SetLoop(val: true);
		bool keepMoving = true;
		float previousAngle = cylinder.transform.eulerAngles.y;
		while (keepMoving)
		{
			_rotation = cylinder.transform.eulerAngles;
			_rotation.y += speed * (float)spinVal * ec.EnvironmentTimeScale * Time.deltaTime;
			switch (targetDir)
			{
			case Direction.North:
				if ((spinVal == 1 && _rotation.y >= 360f) || (spinVal == -1 && _rotation.y <= 0f))
				{
					_rotation.y = 0f;
					keepMoving = false;
				}
				break;
			case Direction.East:
				if ((spinVal == 1 && _rotation.y >= 90f && (_rotation.y <= previousAngle || previousAngle < 90f)) || (spinVal == -1 && _rotation.y <= 90f && (_rotation.y >= previousAngle || previousAngle > 90f)))
				{
					_rotation.y = 90f;
					keepMoving = false;
				}
				break;
			case Direction.South:
				if ((spinVal == 1 && _rotation.y >= 180f && (_rotation.y <= previousAngle || previousAngle < 180f)) || (spinVal == -1 && _rotation.y <= 180f && (_rotation.y >= previousAngle || previousAngle > 180f)))
				{
					_rotation.y = 180f;
					keepMoving = false;
				}
				break;
			case Direction.West:
				if ((spinVal == 1 && _rotation.y >= 270f && (_rotation.y <= previousAngle || previousAngle < 270f)) || (spinVal == -1 && _rotation.y <= 270f && (_rotation.y >= previousAngle || previousAngle > 270f)))
				{
					_rotation.y = 270f;
					keepMoving = false;
				}
				break;
			}
			if (_rotation.y >= 360f)
			{
				_rotation.y -= 360f;
			}
			else if (_rotation.y < 0f)
			{
				_rotation.y += 360f;
			}
			cylinder.transform.eulerAngles = _rotation;
			yield return null;
		}
		currentDir = targetDir;
		Unblock();
		moving = false;
		audMan.FlushQueue(endCurrent: true);
		audMan.PlaySingle(audEnd);
	}

	public void Setup(Direction dir, MeshRenderer newCylinder, CylinderShape shape, TileController newTile, bool spinClockwise)
	{
		currentDir = dir;
		if (cylinder != null)
		{
			Object.Destroy(cylinder);
		}
		cylinder = Object.Instantiate(newCylinder, base.transform);
		cylinderShape = shape;
		tile = newTile;
		clockwise = spinClockwise;
		currentDir = GetNextDirection(1);
		cylinder.transform.rotation = currentDir.ToRotation();
		Block();
		Unblock();
	}
}
