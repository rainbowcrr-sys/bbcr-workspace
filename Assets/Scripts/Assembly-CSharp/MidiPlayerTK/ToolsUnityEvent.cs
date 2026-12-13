using UnityEngine.Events;

namespace MidiPlayerTK
{
	public static class ToolsUnityEvent
	{
		public static bool HasEvent(this EventMidiClass evt)
		{
			if (evt != null && evt.GetPersistentEventCount() > 0 && !string.IsNullOrEmpty(evt.GetPersistentMethodName(0)))
			{
				return true;
			}
			return false;
		}

		public static bool HasEvent(this UnityEvent evt)
		{
			if (evt != null && evt.GetPersistentEventCount() > 0 && !string.IsNullOrEmpty(evt.GetPersistentMethodName(0)))
			{
				return true;
			}
			return false;
		}

		public static bool HasEvent(this EventNotesMidiClass evt)
		{
			if (evt != null && evt.GetPersistentEventCount() > 0 && !string.IsNullOrEmpty(evt.GetPersistentMethodName(0)))
			{
				return true;
			}
			return false;
		}

		public static bool HasEvent(this EventStartMidiClass evt)
		{
			if (evt != null && evt.GetPersistentEventCount() > 0 && !string.IsNullOrEmpty(evt.GetPersistentMethodName(0)))
			{
				return true;
			}
			return false;
		}

		public static bool HasEvent(this EventEndMidiClass evt)
		{
			if (evt != null && evt.GetPersistentEventCount() > 0 && !string.IsNullOrEmpty(evt.GetPersistentMethodName(0)))
			{
				return true;
			}
			return false;
		}

		public static bool HasEvent(this EventSynthClass evt)
		{
			if (evt != null && evt.GetPersistentEventCount() > 0 && !string.IsNullOrEmpty(evt.GetPersistentMethodName(0)))
			{
				return true;
			}
			return false;
		}
	}
}
