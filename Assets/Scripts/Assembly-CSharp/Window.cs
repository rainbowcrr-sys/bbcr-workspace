using System;
using UnityEngine;

public class Window : Door
{
	public AudioManager audMan;

	public MeshRenderer[] windows;

	public MeshCollider[] colliders;

	private WindowObject windowObject;

	public SoundObject audWindowOpen;

	public SoundObject audWindowBreak;

	[Range(0f, 127f)]
	public int breakNoiseValue;

	private int startingLayer;

	public bool openOnStart;

	private bool broken;

	private void Start()
	{
		startingLayer = windows[0].gameObject.layer;
		EnvironmentController environmentController = ec;
		environmentController.tempOpenWindows = (EnvironmentController.TempObstacleManagement)Delegate.Combine(environmentController.tempOpenWindows, new EnvironmentController.TempObstacleManagement(TempOpen));
		EnvironmentController environmentController2 = ec;
		environmentController2.tempCloseWindows = (EnvironmentController.TempObstacleManagement)Delegate.Combine(environmentController2.tempCloseWindows, new EnvironmentController.TempObstacleManagement(TempClose));
	}

	public void Initialize(EnvironmentController ec, IntVector2 pos, Direction dir, WindowObject wObject)
	{
		base.ec = ec;
		position = pos;
		base.transform.position = base.aTile.transform.position;
		direction = dir;
		bOffset = dir.ToIntVector2();
		base.transform.rotation = dir.ToRotation();
		windowObject = wObject;
		UpdateTextures();
		if (openOnStart)
		{
			Open(cancelTimer: true, makeNoise: false);
		}
		else
		{
			Shut();
		}
	}

	public void UpdateTextures()
	{
		for (int i = 0; i < windows.Length; i++)
		{
			MaterialModifier.ChangeHole(windows[i], windowObject.mask, windowObject.overlay[i]);
			if (i == 0)
			{
				MaterialModifier.SetBase(windows[i], base.aTile.room.wallTex);
			}
			else
			{
				MaterialModifier.SetBase(windows[i], base.bTile.room.wallTex);
			}
		}
	}

	public override void Shut()
	{
		base.Shut();
		for (int i = 0; i < windows.Length; i++)
		{
			MaterialModifier.ChangeOverlay(windows[i], windowObject.overlay[i]);
		}
		MeshCollider[] array = colliders;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].enabled = true;
		}
	}

	public override void Open(bool cancelTimer, bool makeNoise)
	{
		base.Open(cancelTimer, makeNoise);
		for (int i = 0; i < windows.Length; i++)
		{
			MaterialModifier.ChangeOverlay(windows[i], windowObject.open[i]);
		}
		MeshCollider[] array = colliders;
		for (int j = 0; j < array.Length; j++)
		{
			array[j].enabled = false;
		}
	}

	public void Break(bool makeNoise)
	{
		if (!broken)
		{
			Open(cancelTimer: true, makeNoise: false);
			audMan.PlaySingle(audWindowBreak);
			if (makeNoise)
			{
				ec.MakeNoise(base.transform.position + base.transform.forward * positionOffset, noiseValue);
			}
			broken = true;
		}
	}

	private void TempOpen()
	{
		ec.FreezeNavigationUpdates(freeze: true);
		Block(block: false);
		ec.FreezeNavigationUpdates(freeze: false);
	}

	private void TempClose()
	{
		ec.FreezeNavigationUpdates(freeze: true);
		Block(!open);
		ec.FreezeNavigationUpdates(freeze: false);
	}

	private void OnDestroy()
	{
		EnvironmentController environmentController = ec;
		environmentController.tempOpenWindows = (EnvironmentController.TempObstacleManagement)Delegate.Remove(environmentController.tempOpenWindows, new EnvironmentController.TempObstacleManagement(TempOpen));
		EnvironmentController environmentController2 = ec;
		environmentController2.tempCloseWindows = (EnvironmentController.TempObstacleManagement)Delegate.Remove(environmentController2.tempCloseWindows, new EnvironmentController.TempObstacleManagement(TempClose));
	}
}
