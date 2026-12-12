using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using MEC;
using UnityEngine;
using UnityEngine.Networking;

namespace MidiPlayerTK
{
	[HelpURL("https://paxstellar.fr/midi-external-player-v2/")]
	public class MidiExternalPlayer : MidiFilePlayer
	{
		[SerializeField]
		[HideInInspector]
		private string pathmidiNameToPlay;

		public new string MPTK_MidiName
		{
			get
			{
				return pathmidiNameToPlay;
			}
			set
			{
				pathmidiNameToPlay = value.Trim();
				base.MPTK_MidiName = pathmidiNameToPlay;
			}
		}

		public new int MPTK_MidiIndex
		{
			get
			{
				Debug.LogWarning("MPTK_MidiIndex not available for MidiExternalPlayer");
				return -1;
			}
			set
			{
				Debug.LogWarning("MPTK_MidiIndex not available for MidiExternalPlayer");
			}
		}

		protected new void Awake()
		{
			AwakeMidiFilePlayer();
		}

		protected new void Start()
		{
			StartMidiFilePlayer();
			OnEventStartPlayMidi.AddListener((string midiname) =>
			{
				MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.Success;
			});
			OnEventEndPlayMidi.AddListener((string midiname, EventEndMidiEnum reason) =>
			{
			});
		}

		public override void MPTK_Play()
		{
			try
			{
				MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.NotYetDefined;
				if (MidiPlayerGlobal.MPTK_SoundFontLoaded)
				{
					playPause = false;
					if (!base.MPTK_IsPlaying)
					{
						if (string.IsNullOrEmpty(pathmidiNameToPlay))
						{
							MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.MidiNameNotDefined;
						}
						else if (!pathmidiNameToPlay.ToLower().StartsWith("file://") && !pathmidiNameToPlay.ToLower().StartsWith("http://") && !pathmidiNameToPlay.ToLower().StartsWith("https://"))
						{
							MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.MidiNameInvalid;
						}
						else if (pathmidiNameToPlay.ToLower().StartsWith("file://") && !File.Exists(pathmidiNameToPlay.Remove(0, 7)))
						{
							MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.NotFound;
						}
					}
					else
					{
						MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.AlreadyPlaying;
					}
				}
				else
				{
					MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.SoundFontNotLoaded;
				}
				if (MPTK_StatusLastMidiLoaded == LoadingStatusMidiEnum.NotYetDefined)
				{
					MPTK_InitSynth();
					MPTK_StartSequencerMidi();
					Routine.RunCoroutine(TheadLoadDataAndPlay(), Segment.RealtimeUpdate);
					return;
				}
				try
				{
					OnEventEndPlayMidi.Invoke(pathmidiNameToPlay, EventEndMidiEnum.MidiErr);
				}
				catch (Exception exception)
				{
					Debug.LogError("OnEventEndPlayMidi: exception detected. Check the callback code");
					Debug.LogException(exception);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public void MPTK_Play(byte[] data)
		{
			try
			{
				MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.NotYetDefined;
				if (MidiPlayerGlobal.MPTK_SoundFontLoaded)
				{
					playPause = false;
					if (!base.MPTK_IsPlaying)
					{
						if (data == null)
						{
							MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.MidiNameNotDefined;
						}
						else if (data.Length < 4)
						{
							MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.TooShortSize;
						}
						else if (Encoding.Default.GetString(data, 0, 4) != "MThd")
						{
							MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.NoMThdSignature;
						}
					}
					else
					{
						MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.AlreadyPlaying;
					}
				}
				else
				{
					MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.SoundFontNotLoaded;
				}
				if (MPTK_StatusLastMidiLoaded == LoadingStatusMidiEnum.NotYetDefined)
				{
					MPTK_InitSynth();
					MPTK_StartSequencerMidi();
					if (MPTK_CorePlayer)
					{
						Routine.RunCoroutine(ThreadCorePlay(data).CancelWith(base.gameObject), Segment.RealtimeUpdate);
					}
					else
					{
						Routine.RunCoroutine(ThreadLegacyPlay(data).CancelWith(base.gameObject), Segment.RealtimeUpdate);
					}
					return;
				}
				try
				{
					OnEventEndPlayMidi.Invoke(pathmidiNameToPlay, EventEndMidiEnum.MidiErr);
				}
				catch (Exception exception)
				{
					Debug.LogError("OnEventEndPlayMidi: exception detected. Check the callback code");
					Debug.LogException(exception);
				}
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		private IEnumerator<float> TheadLoadDataAndPlay()
		{
			base.MPTK_MidiName = pathmidiNameToPlay;
			using UnityWebRequest req = UnityWebRequest.Get(pathmidiNameToPlay);
			yield return Routine.WaitUntilDone(req.SendWebRequest());
			byte[] array = null;
			if (req.result != UnityWebRequest.Result.ConnectionError)
			{
				array = req.downloadHandler.data;
				if (array == null || req.result == UnityWebRequest.Result.ConnectionError || req.result == UnityWebRequest.Result.DataProcessingError || req.result == UnityWebRequest.Result.ProtocolError)
				{
					MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.NotFound;
				}
				else if (array.Length < 4)
				{
					MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.TooShortSize;
				}
				else if (Encoding.Default.GetString(array, 0, 4) != "MThd")
				{
					MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.NoMThdSignature;
				}
			}
			else
			{
				MPTK_StatusLastMidiLoaded = LoadingStatusMidiEnum.NetworkError;
			}
			if (MPTK_StatusLastMidiLoaded == LoadingStatusMidiEnum.NotYetDefined)
			{
				if (MPTK_CorePlayer)
				{
					Routine.RunCoroutine(ThreadCorePlay(array).CancelWith(base.gameObject), Segment.RealtimeUpdate);
				}
				else
				{
					Routine.RunCoroutine(ThreadLegacyPlay(array).CancelWith(base.gameObject), Segment.RealtimeUpdate);
				}
				yield break;
			}
			try
			{
				OnEventEndPlayMidi.Invoke(pathmidiNameToPlay, EventEndMidiEnum.MidiErr);
			}
			catch (Exception exception)
			{
				Debug.LogError("OnEventEndPlayMidi: exception detected. Check the callback code");
				Debug.LogException(exception);
			}
		}

		public new MidiLoad MPTK_Load()
		{
			return null;
		}

		public new void MPTK_Next()
		{
			try
			{
				Debug.LogWarning("MPTK_Next not available for MidiExternalPlayer");
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}

		public new void MPTK_Previous()
		{
			try
			{
				Debug.LogWarning("MPTK_Next not available for MidiExternalPlayer");
			}
			catch (Exception ex)
			{
				MidiPlayerGlobal.ErrorDetail(ex);
			}
		}
	}
}
