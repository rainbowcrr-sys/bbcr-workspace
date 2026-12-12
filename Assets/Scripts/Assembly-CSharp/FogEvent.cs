using System.Collections;
using UnityEngine;

public class FogEvent : RandomEvent
{
	private const float fogDensity = 0.05f;

	private const float fogSpeed = 0.25f;

	[SerializeField]
	private Color fogColor = Color.gray;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject music;

	public Fog fog;

	[SerializeField]
	private float maxRaycast = 25f;

	public override void Begin()
	{
		base.Begin();
		StartCoroutine(FadeOnFog());
		audMan.QueueAudio(music);
		audMan.loop = true;
		ec.MaxRaycast = maxRaycast;
	}

	public override void End()
	{
		base.End();
		StartCoroutine(FadeOffFog());
		audMan.FadeOut(1f);
		ec.MaxRaycast = float.PositiveInfinity;
	}

	public override void Pause()
	{
		base.Pause();
		audMan.Pause(pause: true);
	}

	public override void Unpause()
	{
		base.Unpause();
		audMan.Pause(pause: false);
	}

	private IEnumerator FadeOnFog()
	{
		ec.AddFog(fog);
		fog.color = fogColor;
		fog.startDist = 5f;
		fog.maxDist = 100f;
		fog.strength = 0f;
		float fogStrength = 0f;
		while (fogStrength < 1f)
		{
			fogStrength += 0.25f * Time.deltaTime;
			fog.strength = fogStrength;
			ec.UpdateFog();
			yield return null;
		}
		fogStrength = 1f;
		fog.strength = fogStrength;
		ec.UpdateFog();
	}

	private IEnumerator FadeOffFog()
	{
		float fogStrength = 1f;
		fog.strength = fogStrength;
		ec.UpdateFog();
		while (fogStrength > 0f)
		{
			fogStrength -= 0.25f * Time.deltaTime;
			fog.strength = fogStrength;
			ec.UpdateFog();
			yield return null;
		}
		fogStrength = 0f;
		fog.strength = fogStrength;
		ec.UpdateFog();
	}
}
