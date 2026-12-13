using System;

namespace MEC
{
	public struct CoroutineHandle : IEquatable<CoroutineHandle>
	{
		private const byte ReservedSpace = 15;

		private static readonly int[] NextIndex = new int[16]
		{
			16, 0, 0, 0, 0, 0, 0, 0, 0, 0,
			0, 0, 0, 0, 0, 0
		};

		private readonly int _id;

		public byte Key => (byte)(_id & 0xF);

		public string Tag
		{
			get
			{
				return Routine.GetTag(this);
			}
			set
			{
				Routine.SetTag(this, value);
			}
		}

		public int? Layer
		{
			get
			{
				return Routine.GetLayer(this);
			}
			set
			{
				if (!value.HasValue)
				{
					Routine.RemoveLayer(this);
				}
				else
				{
					Routine.SetLayer(this, value.Value);
				}
			}
		}

		public Segment Segment
		{
			get
			{
				return Routine.GetSegment(this);
			}
			set
			{
				Routine.SetSegment(this, value);
			}
		}

		public bool IsRunning
		{
			get
			{
				return Routine.IsRunning(this);
			}
			set
			{
				if (!value)
				{
					Routine.KillCoroutines(this);
				}
			}
		}

		public bool IsAliveAndPaused
		{
			get
			{
				return Routine.IsAliveAndPaused(this);
			}
			set
			{
				if (value)
				{
					Routine.PauseCoroutines(this);
				}
				else
				{
					Routine.ResumeCoroutines(this);
				}
			}
		}

		public bool IsValid => Key != 0;

		public CoroutineHandle(byte ind)
		{
			if (ind > 15)
			{
				ind -= 15;
			}
			_id = NextIndex[ind] + ind;
			NextIndex[ind] += 16;
		}

		public CoroutineHandle(CoroutineHandle other)
		{
			_id = other._id;
		}

		public bool Equals(CoroutineHandle other)
		{
			return _id == other._id;
		}

		public override bool Equals(object other)
		{
			if (other is CoroutineHandle)
			{
				return Equals((CoroutineHandle)other);
			}
			return false;
		}

		public static bool operator ==(CoroutineHandle a, CoroutineHandle b)
		{
			return a._id == b._id;
		}

		public static bool operator !=(CoroutineHandle a, CoroutineHandle b)
		{
			return a._id != b._id;
		}

		public override int GetHashCode()
		{
			return _id;
		}

		public override string ToString()
		{
			if (Routine.GetTag(this) == null)
			{
				if (!Routine.GetLayer(this).HasValue)
				{
					return Routine.GetDebugName(this);
				}
				return Routine.GetDebugName(this) + " Layer: " + Routine.GetLayer(this);
			}
			if (!Routine.GetLayer(this).HasValue)
			{
				return Routine.GetDebugName(this) + " Tag: " + Routine.GetTag(this);
			}
			return Routine.GetDebugName(this) + " Tag: " + Routine.GetTag(this) + " Layer: " + Routine.GetLayer(this);
		}
	}
}
