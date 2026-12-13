using UnityEngine;

public class ElevatorDoor : Door
{
	[SerializeField]
	private Animator animator;

	[SerializeField]
	private MeshCollider[] colliders;

	[SerializeField]
	private AudioManager audMan;

	[SerializeField]
	private SoundObject audDoorOpen;

	[SerializeField]
	private SoundObject audDoorShut;

	public override void Open(bool cancelTimer, bool makeNoise)
	{
		base.Open(cancelTimer, makeNoise);
		MeshCollider[] array = colliders;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = false;
		}
	}

	public override void Shut()
	{
		base.Shut();
		MeshCollider[] array = colliders;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = true;
		}
	}
}
