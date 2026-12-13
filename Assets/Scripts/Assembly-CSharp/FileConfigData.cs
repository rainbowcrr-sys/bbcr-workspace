using System;
using System.Collections.Generic;

[Serializable]
public class FileConfigData
{
	public float saveVersion;

	public Language language;

	public float mouseCameraSensitivity = 2f;

	public float mouseCursorSensitivity = 1f;

	public float controllerCameraSensitivity = 400f;

	public float controllerCursorSensitivity = 400f;

	public float[] volume = new float[3];

	public int resolutionX;

	public int resolutionY;

	public bool rumble;

	public bool analogMovement;

	public bool antiAnnoyance;

	public bool skipLauncher;

	public bool subtitles;

	public bool crtFilter;

	public bool fullscreen = true;

	public bool vsync = true;

	public bool pixelFilter = true;

	public List<ControllerData> controllers;
}
