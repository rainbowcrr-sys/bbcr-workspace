using System.Collections.Generic;

namespace MidiPlayerTK
{
	public class MovingAverage
	{
		private Queue<int> samples;

		private int windowSize = 50;

		private int sampleAccumulator;

		public int Count => samples.Count;

		public int Average
		{
			get
			{
				if (samples.Count > 0)
				{
					return sampleAccumulator / samples.Count;
				}
				return 0;
			}
		}

		public MovingAverage()
		{
			samples = new Queue<int>();
		}

		public MovingAverage(int size)
		{
			samples = new Queue<int>();
			windowSize = size;
		}

		public void Add(int newSample)
		{
			sampleAccumulator += newSample;
			samples.Enqueue(newSample);
			if (samples.Count > windowSize)
			{
				sampleAccumulator -= samples.Dequeue();
			}
		}
	}
}
