using UnityEngine;

public class GameLever : GameButtonBase
{
	[SerializeField]
	private MeshRenderer meshRenderer;

	[SerializeField]
	private Material onMat;

	[SerializeField]
	private Material offMat;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audOn;

	[SerializeField]
	private SoundObject audOff;

	[SerializeField]
	private bool startOn;

	private bool on;

	private void Awake()
	{
		Set(startOn);
	}

	protected override void Pressed(int playerNumber)
	{
		base.Pressed(playerNumber);
		Set(!on);
		foreach (IButtonReceiver buttonReceiver in buttonReceivers)
		{
			buttonReceiver.ButtonPressed(on);
		}
	}

	public void Set(bool val)
	{
		on = val;
		if (on)
		{
			meshRenderer.sharedMaterial = onMat;
			audMan.PlaySingle(audOn);
		}
		else
		{
			meshRenderer.sharedMaterial = offMat;
			audMan.PlaySingle(audOff);
		}
	}
}
