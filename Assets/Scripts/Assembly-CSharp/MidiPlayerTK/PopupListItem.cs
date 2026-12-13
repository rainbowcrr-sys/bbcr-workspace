using System;
using System.Collections.Generic;
using UnityEngine;

namespace MidiPlayerTK
{
	public class PopupListItem
	{
		public bool Show;

		public string Title;

		public int ColCount;

		public int ColWidth = 200;

		public int ColHeight = 30;

		public bool KeepOpen;

		public object Tag;

		public int EspaceX = 5;

		public int EspaceY = 5;

		public int TitleHeight = 30;

		public int itemHeight = 25;

		private int selectedItem;

		private CustomStyle myStyle;

		private Vector2 positionbt;

		private List<MPTKListItem> list;

		private Vector2 scrollPosSoundFont;

		private int resizedWidth;

		private int resizedHeight;

		private int calculatedColCount;

		private int realItemCount;

		private int countRow;

		private string filterItem = "";

		public Action<object, int, int> OnSelect;

		private Rect windowRect = new Rect(0f, 0f, 100f, 100f);

		public int CountRow => countRow;

		public void Draw(List<MPTKListItem> plist, int pselected, CustomStyle style)
		{
			list = plist;
			selectedItem = pselected;
			myStyle = style;
			if (!Show)
			{
				return;
			}
			realItemCount = 0;
			foreach (MPTKListItem item in list)
			{
				if (item != null && (string.IsNullOrWhiteSpace(filterItem) || item.Label.ToLower().Contains(filterItem.ToLower())))
				{
					realItemCount++;
				}
			}
			if (realItemCount < 3)
			{
				realItemCount = 3;
			}
			if (ColCount < 1)
			{
				ColCount = 1;
			}
			if (ColWidth < 20)
			{
				ColWidth = 20;
			}
			if (ColHeight < 10)
			{
				ColHeight = 10;
			}
			calculatedColCount = ((realItemCount < ColCount) ? realItemCount : ColCount);
			countRow = ((calculatedColCount > 1) ? ((int)((float)realItemCount / (float)calculatedColCount + 1f)) : realItemCount);
			resizedWidth = calculatedColCount * (ColWidth + EspaceX) + EspaceX;
			if (resizedWidth < 100)
			{
				resizedWidth = 100;
			}
			if (resizedHeight < 35)
			{
				resizedHeight = 35;
			}
			resizedHeight = countRow * ColHeight + EspaceY;
			resizedHeight += TitleHeight + 2 * EspaceY;
			if (resizedHeight > Screen.height)
			{
				resizedHeight = Screen.height;
			}
			windowRect.width = resizedWidth;
			windowRect.height = resizedHeight;
			windowRect = GUI.Window(10, windowRect, DrawWindow, "", myStyle.BackgPopupList);
		}

		private void DrawWindow(int windowID)
		{
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			GUI.Box(new Rect(num, num2, resizedWidth, resizedHeight + EspaceY), "");
			GUI.Box(new Rect(num, num2, resizedWidth, TitleHeight), "", new GUIStyle("box"));
			num += EspaceX;
			if (resizedWidth > 250)
			{
				GUI.Label(new Rect(num, num2, 200f, TitleHeight), new GUIContent(Title), myStyle.TitleLabel2);
			}
			int num5 = 30;
			num3 = resizedWidth - num5;
			if (GUI.Button(new Rect(num3, num2, num5, TitleHeight), "X", myStyle.BtStandard))
			{
				Show = false;
			}
			num5 = 100;
			num3 = num3 - EspaceX - num5;
			KeepOpen = GUI.Toggle(new Rect(num3, num2 + 4, num5, TitleHeight), KeepOpen, new GUIContent("Keep Open"));
			num5 = 150;
			num3 = num3 - 3 * EspaceX - num5;
			filterItem = GUI.TextField(new Rect(num3, num2 + 4, num5, 20f), filterItem, 10);
			GUI.Label(new Rect(num3 - 33, num2 + 4, 30f, 20f), "filter:");
			num2 += TitleHeight + EspaceY;
			scrollPosSoundFont = GUI.BeginScrollView(new Rect(num, num2, resizedWidth - num, resizedHeight - 2 * EspaceY - TitleHeight), viewRect: new Rect(0f, 0f, calculatedColCount * (ColWidth + EspaceX), countRow * ColHeight + EspaceY), scrollPosition: scrollPosSoundFont);
			num3 = 0;
			num4 = 0;
			int num6 = -1;
			int num7 = -1;
			foreach (MPTKListItem item in list)
			{
				num6++;
				if (item == null || item == null || (!string.IsNullOrWhiteSpace(filterItem) && !item.Label.ToLower().Contains(filterItem.ToLower())))
				{
					continue;
				}
				GUIStyle style = myStyle.BtStandard;
				if (item.Index == selectedItem)
				{
					style = myStyle.BtSelected;
				}
				if (GUI.Button(new Rect(num3, num4, ColWidth, ColHeight), item.Label, style))
				{
					if (OnSelect != null)
					{
						OnSelect(Tag, item.Index, num6);
					}
					if (!KeepOpen)
					{
						Show = false;
					}
				}
				num7++;
				if (calculatedColCount <= 1 || num7 % calculatedColCount == calculatedColCount - 1)
				{
					num4 += ColHeight;
					num3 = 0;
				}
				else
				{
					num3 += ColWidth + EspaceX;
				}
			}
			GUI.EndScrollView();
			GUI.DragWindow(new Rect(0f, 0f, 10000f, 20f));
		}

		public void Position(ref Vector2 scrollerWindow)
		{
			_ = Event.current.type;
			_ = 7;
		}
	}
}
