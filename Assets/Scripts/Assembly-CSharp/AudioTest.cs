using UnityEngine;

public class AudioTest : MonoBehaviour
{
	public AudioManager audMan;

	public SoundObject test1;

	public SoundObject test_0;

	public SoundObject test_1;

	public SoundObject test_2;

	public SoundObject test_3;

	public SoundObject test_4;

	public SoundObject test_5;

	public SoundObject test_6;

	public SoundObject test_7;

	public SoundObject test_8;

	public SoundObject test_9;

	public void TestSingle()
	{
		audMan.PlaySingle(test1);
	}

	public void TestQueue()
	{
		audMan.QueueAudio(test_0);
		audMan.QueueAudio(test_1);
		audMan.QueueAudio(test_2);
		audMan.QueueAudio(test_3);
		audMan.QueueAudio(test_4);
		audMan.QueueAudio(test_5);
		audMan.QueueAudio(test_6);
		audMan.QueueAudio(test_7);
		audMan.QueueAudio(test_8);
		audMan.QueueAudio(test_9);
	}
}
