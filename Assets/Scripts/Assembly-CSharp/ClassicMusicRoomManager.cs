using TMPro;
using UnityEngine;

public class ClassicMusicRoomManager : BaseGameManager
{
	[SerializeField]
	private LoopingSoundObject unnamedOutTest;

	[SerializeField]
	private LoopingSoundObject warningMusic;

	[SerializeField]
	private LoopingSoundObject funtime;

	[SerializeField]
	private TMP_Text titleTmp;

	[SerializeField]
	private TMP_Text composerTmp;

	private float currentSpeed = 1f;

	private int currentVal = -1;

	private int currentKey;

	public override void BeginPlay()
	{
		base.BeginPlay();
		Singleton<MusicManager>.Instance.StopMidi();
		Singleton<MusicManager>.Instance.StopFile();
	}

	public override void CallSpecialManagerFunction(int val, GameObject source)
	{
		if (val <= 11)
		{
			Singleton<MusicManager>.Instance.StopMidi();
			Singleton<MusicManager>.Instance.StopFile();
			currentSpeed = 1f;
			currentKey = 0;
			if (currentVal != val)
			{
				switch (val)
				{
				case 0:
					Singleton<MusicManager>.Instance.PlayMidi("titleFixed", loop: false);
					titleTmp.text = "That's Me!";
					composerTmp.text = "Micah McGonigal";
					break;
				case 1:
					Singleton<MusicManager>.Instance.PlayMidi("school", loop: true);
					titleTmp.text = "Baldi's Schoolhouse";
					composerTmp.text = "Micah McGonigal";
					break;
				case 2:
					Singleton<MusicManager>.Instance.PlayMidi("learnNew", loop: true);
					titleTmp.text = "Everybody's Favorite Subject";
					composerTmp.text = "Micah McGonigal";
					break;
				case 3:
					Singleton<MusicManager>.Instance.PlayMidi("Level_1_End", loop: true);
					titleTmp.text = "Schoolhouse Escape";
					composerTmp.text = "Micah McGonigal";
					break;
				case 4:
					Singleton<MusicManager>.Instance.PlayMidi("playtime", loop: true);
					titleTmp.text = "A-Tisket,\nA-Tasket";
					composerTmp.text = "";
					break;
				case 5:
					Singleton<MusicManager>.Instance.PlayMidi("partytime", loop: true);
					titleTmp.text = "Party Time";
					composerTmp.text = "Micah McGonigal";
					break;
				case 6:
					Singleton<MusicManager>.Instance.PlayMidi("DanceV0_5", loop: false);
					titleTmp.text = "Dancin' Time";
					composerTmp.text = "Micah McGonigal";
					break;
				case 7:
					Singleton<MusicManager>.Instance.QueueFile(funtime, loop: false);
					titleTmp.text = "Baldi's Funtime Song";
					composerTmp.text = "Baldi";
					break;
				case 8:
					Singleton<MusicManager>.Instance.PlayMidi("BossIntro_Unmodified", loop: true);
					Singleton<MusicManager>.Instance.QueueMidi("BossLoop_Unmodified", emptyQueue: true);
					titleTmp.text = "Schoolhouse Trouble!";
					composerTmp.text = "Anthony Hampton";
					break;
				case 9:
					Singleton<MusicManager>.Instance.PlayMidi("ClassicCredits", loop: false);
					titleTmp.text = "Thanks for Playing";
					composerTmp.text = "Micah McGonigal";
					break;
				case 10:
					Singleton<MusicManager>.Instance.QueueFile(warningMusic, loop: true);
					titleTmp.text = "BAD SUM";
					composerTmp.text = "Micah McGonigal";
					break;
				case 11:
					Singleton<MusicManager>.Instance.QueueFile(unnamedOutTest, loop: false);
					titleTmp.text = "Schoolhouse Trouble! (Demo)";
					composerTmp.text = "Anthony Hampton";
					break;
				}
				currentVal = val;
			}
			else
			{
				currentVal = -1;
			}
		}
		else
		{
			switch (val)
			{
			case 12:
				currentSpeed = Mathf.Max(currentSpeed - 0.2f, 0.2f);
				Singleton<MusicManager>.Instance.SetSpeed(currentSpeed);
				break;
			case 13:
				currentSpeed = Mathf.Min(currentSpeed + 0.2f, 10f);
				Singleton<MusicManager>.Instance.SetSpeed(currentSpeed);
				break;
			case 14:
				currentKey = Mathf.Max(currentKey - 1, -24);
				Singleton<MusicManager>.Instance.SetTranspose(currentKey);
				break;
			case 15:
				currentKey = Mathf.Min(currentKey + 1, 24);
				Singleton<MusicManager>.Instance.SetTranspose(currentKey);
				break;
			}
		}
	}
}
