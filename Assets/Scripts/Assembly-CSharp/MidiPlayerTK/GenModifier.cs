using System.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	public class GenModifier
	{
		public static List<MPTKListItem> RealTimeGenerator;

		public MPTKModeGeneratorChange Mode;

		public float NormalizedVal;

		public float SoundFontVal;

		public static float DefaultNormalizedVal(fluid_gen_type genType)
		{
			if (genType >= fluid_gen_type.GEN_STARTADDROFS)
			{
				return Mathf.InverseLerp(fluid_gen_info.FluidGenInfo[(int)genType].min, fluid_gen_info.FluidGenInfo[(int)genType].max, fluid_gen_info.FluidGenInfo[(int)genType].def);
			}
			return 0f;
		}

		public static void InitListGenerator()
		{
			if (RealTimeGenerator != null)
			{
				return;
			}
			RealTimeGenerator = new List<MPTKListItem>();
			RealTimeGenerator.Add(new MPTKListItem
			{
				Index = -1,
				Label = "None"
			});
			fluid_gen_info[] fluidGenInfo = fluid_gen_info.FluidGenInfo;
			foreach (fluid_gen_info fluid_gen_info2 in fluidGenInfo)
			{
				if (fluid_gen_info2.RealTimeChange)
				{
					RealTimeGenerator.Add(new MPTKListItem
					{
						Index = fluid_gen_info2.num,
						Label = fluid_gen_info2.Description
					});
				}
			}
		}
	}
}
