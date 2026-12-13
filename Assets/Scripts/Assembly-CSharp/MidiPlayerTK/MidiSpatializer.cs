using UnityEngine;

namespace MidiPlayerTK
{
	public class MidiSpatializer : MidiFilePlayer
	{
		protected new void Awake()
		{
			base.MPTK_Spatialize = true;
			if (!MPTK_CorePlayer)
			{
				Debug.LogWarning("MidiSpatializer works only in Core player mode. Change properties in inspector");
				return;
			}
			if (base.MPTK_MaxDistance <= 0f)
			{
				Debug.LogWarning("Max Distance is set to 0, any sound will be played.");
			}
			AwakeMidiFilePlayer();
		}

		public new void Start()
		{
			if (!MPTK_CorePlayer)
			{
				return;
			}
			StartMidiFilePlayer();
			OnEventStartPlayMidi.AddListener((string midiName) =>
			{
				instrumentPlayed = "";
				trackName = "";
				if (base.MPTK_SpatialSynthIndex < 0)
				{
					MPTK_RefreshedUsedSynth();
				}
			});
		}

		public void MPTK_RefreshedUsedSynth()
		{
			foreach (MidiFilePlayer spatialSynth in MidiSynth.SpatialSynths)
			{
				if (MPTK_ModeSpatializer == ModeSpatializer.Channel)
				{
					if (spatialSynth.MPTK_SpatialSynthIndex >= 16)
					{
						spatialSynth.MPTK_SpatialSynthEnabled = false;
					}
					else
					{
						spatialSynth.MPTK_SpatialSynthEnabled = true;
					}
				}
				else if (spatialSynth.MPTK_SpatialSynthIndex >= base.MPTK_TrackCount)
				{
					spatialSynth.MPTK_SpatialSynthEnabled = false;
				}
				else
				{
					spatialSynth.MPTK_SpatialSynthEnabled = true;
				}
			}
		}

		public void MPTK_DisableUnsedSynth(int countOfUsefulSynth)
		{
		}
	}
}
