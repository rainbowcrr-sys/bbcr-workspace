using System;
using UnityEngine;

namespace MidiPlayerTK
{
	[HelpURL("https://paxstellar.fr/prefab-midiinreader/")]
	[RequireComponent(typeof(AudioSource))]
	public class MidiInReader : MidiSynth
	{
		public bool MPTK_ReadMidiInput;

		[SerializeField]
		private bool realTimeRead;

		public bool MPTK_LogEvents;

		public float MPTK_DelayToRefreshDeviceMilliSeconds = 500f;

		private float timeTorefresh;

		[HideInInspector]
		public EventMidiClass OnEventInputMidi;

		public bool MPTK_RealTimeRead
		{
			get
			{
				return realTimeRead;
			}
			set
			{
				realTimeRead = value;
				if (realTimeRead)
				{
					MidiKeyboard.OnActionInputMidi += ProcessEvent;
					MidiKeyboard.MPTK_SetRealTimeRead();
				}
				else
				{
					MidiKeyboard.OnActionInputMidi -= ProcessEvent;
					MidiKeyboard.MPTK_UnsetRealTimeRead();
				}
			}
		}

		public int MPTK_CountEndpoints => MidiKeyboard.MPTK_CountInp();

		public string MPTK_GetEndpointDescription(int index)
		{
			return $"id:{index} name:{MidiKeyboard.MPTK_GetInpName(index)}";
		}

		private new void Awake()
		{
			base.Awake();
		}

		private new void Start()
		{
			try
			{
				if (OnEventInputMidi == null)
				{
					OnEventInputMidi = new EventMidiClass();
				}
				MidiKeyboard.MPTK_Init();
				MidiInReader[] array = UnityEngine.Object.FindObjectsOfType<MidiInReader>();
				if (array.Length > 1)
				{
					Debug.LogWarning("No more than one MidiInReader must be present in your hierarchy, we found " + array.Length + " MidiInReader.");
				}
				MPTK_InitSynth();
				base.Start();
				MPTK_EnablePresetDrum = true;
				ThreadDestroyAllVoice();
				timeTorefresh = 0f;
				if (MPTK_RealTimeRead)
				{
					MidiKeyboard.MPTK_SetRealTimeRead();
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void OnApplicationQuit()
		{
			MidiKeyboard.MPTK_UnsetRealTimeRead();
		}

		public static void ErrorMidiPlugin()
		{
			Debug.LogWarning("MidiPlugin not found, please see here a setup description https://paxstellar.fr/prefab-midiinreader");
		}

		private void Update()
		{
			int num = 0;
			try
			{
				if (Time.fixedUnscaledTime > timeTorefresh)
				{
					timeTorefresh = Time.fixedUnscaledTime + MPTK_DelayToRefreshDeviceMilliSeconds / 1000f;
					MidiKeyboard.MPTK_OpenAllInp();
					MidiKeyboard.PluginError mPTK_LastStatus = MidiKeyboard.MPTK_LastStatus;
					if (mPTK_LastStatus != MidiKeyboard.PluginError.OK)
					{
						Debug.LogWarning($"Midi Keyboard error, status: {mPTK_LastStatus}");
					}
				}
				if (MPTK_RealTimeRead)
				{
					return;
				}
				while (MPTK_ReadMidiInput && num < 100)
				{
					num++;
					MPTKEvent mPTKEvent = MidiKeyboard.MPTK_Read();
					if (mPTKEvent != null)
					{
						ProcessEvent(mPTKEvent);
						continue;
					}
					break;
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		private void ProcessEvent(MPTKEvent midievent)
		{
			try
			{
				if (OnEventInputMidi != null)
				{
					OnEventInputMidi.Invoke(midievent);
				}
			}
			catch (Exception exception)
			{
				Debug.LogError("OnEventInputMidi: exception detected. Check the callback code");
				Debug.LogException(exception);
			}
			if (MPTK_DirectSendToPlayer)
			{
				MPTK_PlayDirectEvent(midievent);
			}
			if (MPTK_LogEvents)
			{
				Debug.Log(midievent.ToString());
			}
		}
	}
}
