using System;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

namespace MidiPlayerTK
{
	public class MidiKeyboard
	{
		public enum PluginError
		{
			OK = 0,
			UNSPECIFIED = 1,
			BADDEVICEID = 2,
			DRIVERNOTENABLED = 3,
			DEVICEALLOCATED = 4,
			INVALHANDLE = 5,
			NODRIVER = 6,
			NOMEM = 7,
			NOTSUPPORTED = 8,
			BADERRNUM = 9,
			INVALFLAG = 10,
			INVALPARAM = 11,
			HANDLEBUSY = 12,
			INVALIDALIAS = 13,
			BADDB = 14,
			KEYNOTFOUND = 15,
			READERROR = 16,
			WRITEERROR = 17,
			DELETEERROR = 18,
			VALNOTFOUND = 19,
			NODRIVERCB = 20,
			MOREDATA = 21,
			LASTERROR = MOREDATA
		}

		public delegate void MidiMsgDelegate(ulong data);

		public delegate void DebugDelegate(IntPtr p1, int p2);

		private static string msgPluginsNotFound = "MidiKeyboard Plugin not found, please see here to setup https://paxstellar.fr/class-midikeyboard/";

		public static PluginError MPTK_LastStatus
		{
			get
			{
				try
				{
					return (PluginError)mptkLastStatus();
				}
				catch
				{
					return PluginError.UNSPECIFIED;
				}
			}
		}

		[HideInInspector]
		public static event Action<MPTKEvent> OnActionInputMidi;

		[DllImport("MidiKeyboard", EntryPoint = "MPTKClearReadQueue")]
		public static extern int MPTK_ClearReadQueue();

		public static MPTKEvent MPTK_Read()
		{
			ulong num = 0uL;
			try
			{
				num = _mptkRead();
			}
			catch (Exception)
			{
				Debug.LogWarning(msgPluginsNotFound);
				return null;
			}
			if (num == 0L)
			{
				return null;
			}
			return new MPTKEvent(num);
		}

		[DllImport("MidiKeyboard", EntryPoint = "MPTKRead")]
		private static extern ulong _mptkRead();

		[DllImport("MidiKeyboard", EntryPoint = "MPTKSizeReadQueue")]
		public static extern int MPTK_SizeReadQueue();

		[DllImport("MidiKeyboard", EntryPoint = "MPTKCountInp")]
		public static extern int MPTK_CountInp();

		[DllImport("MidiKeyboard", EntryPoint = "MPTKCountOut")]
		public static extern int MPTK_CountOut();

		public static string MPTK_GetInpName(int index)
		{
			return Marshal.PtrToStringAnsi(_mptkGetInpName(index));
		}

		[DllImport("MidiKeyboard", EntryPoint = "MPTKGetInpName")]
		private static extern IntPtr _mptkGetInpName(int index);

		public static string MPTK_GetOutName(int index)
		{
			return Marshal.PtrToStringAnsi(_mptkGetOutName(index));
		}

		[DllImport("MidiKeyboard", EntryPoint = "MPTKGetOutName")]
		private static extern IntPtr _mptkGetOutName(int index);

		[DllImport("MidiKeyboard", EntryPoint = "MPTKOpenOut")]
		public static extern void MPTK_OpenOut(int index);

		[DllImport("MidiKeyboard", EntryPoint = "MPTKCloseOut")]
		public static extern void MPTK_CloseOut(int index);

		public static void MPTK_PlayEvent(MPTKEvent evnt, int device)
		{
			ulong data = evnt.ToData();
			if (evnt.Delay <= 0)
			{
				_mptkWrite(device, data);
				return;
			}
			new Thread(() =>
			{
				delayedPlayThread(device, data, evnt.Delay);
			}).Start();
		}

		private static void delayedPlayThread(int device, ulong data, float delayMS)
		{
			Thread.Sleep(TimeSpan.FromMilliseconds(delayMS));
			_mptkWrite(device, data);
		}

		[DllImport("MidiKeyboard", EntryPoint = "MPTKWrite")]
		private static extern void _mptkWrite(int index, ulong data);

		[DllImport("MidiKeyboard", EntryPoint = "MPTKOpenAllInp")]
		public static extern void MPTK_OpenAllInp();

		[DllImport("MidiKeyboard", EntryPoint = "MPTKCloseAllInp")]
		public static extern void MPTK_CloseAllInp();

		public static void MPTK_ExcludeSystemMessage(bool exclude)
		{
			mptkExcludeSystemMessage(exclude);
		}

		[DllImport("MidiKeyboard", EntryPoint = "MPTKExcludeSystemMessage")]
		private static extern void mptkExcludeSystemMessage(bool exclude);

		public static string MPTK_Version()
		{
			string text = msgPluginsNotFound;
			try
			{
				return Marshal.PtrToStringAnsi(_mptkVersion());
			}
			catch (Exception)
			{
				return msgPluginsNotFound;
			}
		}

		[DllImport("MidiKeyboard", EntryPoint = "MPTKVersion")]
		private static extern IntPtr _mptkVersion();

		[DllImport("MidiKeyboard", EntryPoint = "MPTKIVersion")]
		private static extern int MPTK_iVersion();

		public static void MPTK_SetRealTimeRead()
		{
			MPTKSetMidiMsgCB(MidiMsgCB);
		}

		[DllImport("MidiKeyboard")]
		private static extern void MPTKSetMidiMsgCB(MidiMsgDelegate fp);

		private static void MidiMsgCB(ulong data)
		{
			MPTKEvent mPTKEvent = null;
			try
			{
				mPTKEvent = new MPTKEvent(data);
			}
			catch (Exception)
			{
				Debug.LogWarning(msgPluginsNotFound);
			}
			if (mPTKEvent == null)
			{
				return;
			}
			try
			{
				if (OnActionInputMidi != null)
				{
					OnActionInputMidi(mPTKEvent);
				}
			}
			catch (Exception exception)
			{
				Debug.LogError("OnActionInputMidi: exception detected. Check the callback code");
				Debug.LogException(exception);
			}
		}

		public static void MPTK_UnsetRealTimeRead()
		{
			try
			{
				MPTKUnsetMidiMsgCB();
			}
			catch (Exception)
			{
			}
		}

		[DllImport("MidiKeyboard")]
		private static extern void MPTKUnsetMidiMsgCB();

		private static void DebugCallBack(IntPtr n, int m)
		{
			Debug.Log($"DebugCallBack {Marshal.PtrToStringAnsi(n)} {m}");
		}

		[DllImport("MidiKeyboard")]
		private static extern void SetDebugCB(DebugDelegate fp);

		[DllImport("MidiKeyboard")]
		private static extern void UnsetDebugCB();

		public static bool MPTK_Init()
		{
			try
			{
				if (MPTK_iVersion() >= 12)
				{
					_mptkInit(159789);
					return true;
				}
			}
			catch (Exception)
			{
			}
			Debug.LogWarning("MPTK MidiKeyboard PlugIns version is not correct");
			Debug.LogWarning("Look here to get the last version https://paxstellar.fr/class-midikeyboard");
			return false;
		}

		[DllImport("MidiKeyboard", EntryPoint = "MPTKInit")]
		private static extern void _mptkInit(int sig);

		[DllImport("MidiKeyboard", EntryPoint = "MPTKLastStatus")]
		private static extern int mptkLastStatus();
	}
}
