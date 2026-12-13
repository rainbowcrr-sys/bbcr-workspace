using UnityEngine;

public class AudioManagerAnimator : AudioManager
{
	[SerializeField]
	private Animator animator;

	public override void PlayQueue()
	{
		if (soundQueue[0].hasAnimation)
		{
			animator.Play(soundQueue[0].soundClip.name, -1, 0f);
		}
		base.PlayQueue();
	}

	public override void PlaySingle(SoundObject file)
	{
		base.PlaySingle(file);
		if (file.hasAnimation)
		{
			animator.Play(file.soundClip.name, -1, 0f);
		}
	}
}
