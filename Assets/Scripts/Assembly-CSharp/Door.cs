using System.Collections;
using UnityEngine;

public class Door : TileBasedObject
{
	[SerializeField]
	protected float positionOffset = 5f;

	private IEnumerator shutTimerInst;

	private IEnumerator unlockTimerInst;

	private float shutTime;

	private float unlockTime;

	[Range(0f, 127f)]
	public int noiseValue;

	public bool makesNoise = true;

	public bool closeBlocks;

	public bool lockBlocks = true;

	public bool open;

	public bool locked;

	public TileController aTile => ec.tiles[position.x, position.z];

	public TileController bTile => ec.tiles[position.x + bOffset.x, position.z + bOffset.z];

	public bool IsOpen => open;

	public virtual void Open(bool cancelTimer, bool makeNoise)
	{
		if (!locked)
		{
			if (makeNoise && !open)
			{
				ec.MakeNoise(base.transform.position + base.transform.forward * positionOffset, noiseValue);
			}
			open = true;
			if (closeBlocks)
			{
				Block(block: false);
			}
			if ((shutTimerInst != null) & cancelTimer)
			{
				StopCoroutine(shutTimerInst);
			}
		}
	}

	public virtual void OpenTimed(float time, bool makeNoise)
	{
		if (locked)
		{
			return;
		}
		Open(cancelTimer: false, makeNoise);
		if (time > shutTime)
		{
			if (shutTimerInst != null)
			{
				StopCoroutine(shutTimerInst);
			}
			shutTimerInst = ShutTimer(time);
			StartCoroutine(shutTimerInst);
		}
	}

	public virtual void Shut()
	{
		open = false;
		if (closeBlocks)
		{
			Block(block: true);
		}
		if (shutTime > 0f)
		{
			StopCoroutine(shutTimerInst);
		}
	}

	public IEnumerator ShutTimer(float time)
	{
		shutTime = time;
		while (shutTime > 0f)
		{
			shutTime -= Time.deltaTime * ec.EnvironmentTimeScale;
			yield return null;
		}
		Shut();
	}

	public virtual void Lock(bool cancelTimer)
	{
		locked = true;
		if (lockBlocks)
		{
			Block(block: true);
		}
		if ((unlockTimerInst != null) & cancelTimer)
		{
			StopCoroutine(unlockTimerInst);
		}
	}

	public virtual void LockTimed(float time)
	{
		Lock(cancelTimer: false);
		if (time > unlockTime)
		{
			if (unlockTimerInst != null)
			{
				StopCoroutine(unlockTimerInst);
			}
			unlockTimerInst = unlockTimer(time);
			StartCoroutine(unlockTimerInst);
		}
	}

	public virtual void Unlock()
	{
		locked = false;
		if (lockBlocks)
		{
			Block(block: false);
		}
	}

	public virtual void Toggle(bool cancelTimer, bool makeNoise)
	{
		if (open)
		{
			Shut();
		}
		else
		{
			Open(cancelTimer, makeNoise);
		}
	}

	public IEnumerator unlockTimer(float time)
	{
		unlockTime = time;
		while (unlockTime > 0f)
		{
			unlockTime -= Time.deltaTime * ec.EnvironmentTimeScale;
			yield return null;
		}
		Unlock();
	}

	public virtual void Block(bool block)
	{
		aTile.Block(direction, block);
		bTile.Block(direction.GetOpposite(), block);
	}
}
