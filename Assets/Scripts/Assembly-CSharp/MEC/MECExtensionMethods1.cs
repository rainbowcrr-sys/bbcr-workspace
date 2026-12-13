using System.Collections.Generic;
using UnityEngine;

namespace MEC
{
	public static class MECExtensionMethods1
	{
		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine)
		{
			return Routine.RunCoroutine(coroutine);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, GameObject gameObj)
		{
			return Routine.RunCoroutine(coroutine, gameObj);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, int layer)
		{
			return Routine.RunCoroutine(coroutine, layer);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, string tag)
		{
			return Routine.RunCoroutine(coroutine, tag);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, GameObject gameObj, string tag)
		{
			return Routine.RunCoroutine(coroutine, gameObj, tag);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, int layer, string tag)
		{
			return Routine.RunCoroutine(coroutine, layer, tag);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment)
		{
			return Routine.RunCoroutine(coroutine, segment);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment, GameObject gameObj)
		{
			return Routine.RunCoroutine(coroutine, segment, gameObj);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment, int layer)
		{
			return Routine.RunCoroutine(coroutine, segment, layer);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment, string tag)
		{
			return Routine.RunCoroutine(coroutine, segment, tag);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment, GameObject gameObj, string tag)
		{
			return Routine.RunCoroutine(coroutine, segment, gameObj, tag);
		}

		public static CoroutineHandle RunCoroutine(this IEnumerator<float> coroutine, Segment segment, int layer, string tag)
		{
			return Routine.RunCoroutine(coroutine, segment, layer, tag);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, CoroutineHandle handle, SingletonBehavior behaviorOnCollision)
		{
			return Routine.RunCoroutineSingleton(coroutine, handle, behaviorOnCollision);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, GameObject gameObj, SingletonBehavior behaviorOnCollision)
		{
			if (!(gameObj == null))
			{
				return Routine.RunCoroutineSingleton(coroutine, gameObj.GetInstanceID(), behaviorOnCollision);
			}
			return Routine.RunCoroutine(coroutine);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, int layer, SingletonBehavior behaviorOnCollision)
		{
			return Routine.RunCoroutineSingleton(coroutine, layer, behaviorOnCollision);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, string tag, SingletonBehavior behaviorOnCollision)
		{
			return Routine.RunCoroutineSingleton(coroutine, tag, behaviorOnCollision);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, GameObject gameObj, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (!(gameObj == null))
			{
				return Routine.RunCoroutineSingleton(coroutine, gameObj.GetInstanceID(), tag, behaviorOnCollision);
			}
			return Routine.RunCoroutineSingleton(coroutine, tag, behaviorOnCollision);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, int layer, string tag, SingletonBehavior behaviorOnCollision)
		{
			return Routine.RunCoroutineSingleton(coroutine, layer, tag, behaviorOnCollision);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, CoroutineHandle handle, Segment segment, SingletonBehavior behaviorOnCollision)
		{
			return Routine.RunCoroutineSingleton(coroutine, handle, segment, behaviorOnCollision);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, Segment segment, GameObject gameObj, SingletonBehavior behaviorOnCollision)
		{
			if (!(gameObj == null))
			{
				return Routine.RunCoroutineSingleton(coroutine, segment, gameObj.GetInstanceID(), behaviorOnCollision);
			}
			return Routine.RunCoroutine(coroutine, segment);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, Segment segment, int layer, SingletonBehavior behaviorOnCollision)
		{
			return Routine.RunCoroutineSingleton(coroutine, segment, layer, behaviorOnCollision);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, Segment segment, string tag, SingletonBehavior behaviorOnCollision)
		{
			return Routine.RunCoroutineSingleton(coroutine, segment, tag, behaviorOnCollision);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, Segment segment, GameObject gameObj, string tag, SingletonBehavior behaviorOnCollision)
		{
			if (!(gameObj == null))
			{
				return Routine.RunCoroutineSingleton(coroutine, segment, gameObj.GetInstanceID(), tag, behaviorOnCollision);
			}
			return Routine.RunCoroutineSingleton(coroutine, segment, tag, behaviorOnCollision);
		}

		public static CoroutineHandle RunCoroutineSingleton(this IEnumerator<float> coroutine, Segment segment, int layer, string tag, SingletonBehavior behaviorOnCollision)
		{
			return Routine.RunCoroutineSingleton(coroutine, segment, layer, tag, behaviorOnCollision);
		}

		public static float WaitUntilDone(this IEnumerator<float> newCoroutine)
		{
			return Routine.WaitUntilDone(newCoroutine);
		}

		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, string tag)
		{
			return Routine.WaitUntilDone(newCoroutine, tag);
		}

		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, int layer)
		{
			return Routine.WaitUntilDone(newCoroutine, layer);
		}

		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, int layer, string tag)
		{
			return Routine.WaitUntilDone(newCoroutine, layer, tag);
		}

		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, Segment segment)
		{
			return Routine.WaitUntilDone(newCoroutine, segment);
		}

		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, Segment segment, string tag)
		{
			return Routine.WaitUntilDone(newCoroutine, segment, tag);
		}

		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, Segment segment, int layer)
		{
			return Routine.WaitUntilDone(newCoroutine, segment, layer);
		}

		public static float WaitUntilDone(this IEnumerator<float> newCoroutine, Segment segment, int layer, string tag)
		{
			return Routine.WaitUntilDone(newCoroutine, segment, layer, tag);
		}
	}
}
