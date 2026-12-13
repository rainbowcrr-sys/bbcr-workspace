using UnityEngine;

public class LooseNavigator : Navigator
{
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
		if (destinationPoints.Count > 0)
		{
			if (!decelerate)
			{
				speed = Mathf.Min(speed + accel * Time.deltaTime * ec.NpcTimeScale, maxSpeed);
			}
			else
			{
				speed += accel * Time.deltaTime * ec.NpcTimeScale * Mathf.Sign(maxSpeed - speed);
			}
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
		if (autoRotate)
		{
			_ = realVelocity.magnitude;
			_ = 0f;
		}
	}
}
