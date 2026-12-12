using UnityEngine;

namespace MidiPlayerTK
{
	public class CustomStyle
	{
		public GUIStyle BackgPopupList;

		public GUIStyle BacgDemos;

		public GUIStyle BacgDemos1;

		public GUIStyle BackgMidiList;

		public GUIStyle TextFieldMultiLine;

		public GUIStyle TextFieldMultiCourier;

		public GUIStyle VScroll;

		public GUIStyle HScroll;

		public GUIStyle TitleLabel1;

		public GUIStyle TitleLabel2;

		public GUIStyle TitleLabel2Centered;

		public GUIStyle TitleLabel3;

		public GUIStyle LabelRight;

		public GUIStyle LabelCentered;

		public GUIStyle LabelAlert;

		public GUIStyle LabelGreen;

		public GUIStyle LabelLeft;

		public GUIStyle KeyWhite;

		public GUIStyle KeyBlack;

		public GUIStyle BtStandard;

		public GUIStyle BtSelected;

		public GUIStyle ItemSelected;

		public GUIStyle ItemNotSelected;

		public GUIStyle ItemNotSelectedCentered;

		public GUIStyle BlueText;

		public GUIStyle LabelZone;

		public GUIStyle LabelList;

		public GUIStyle LabelZoneCentered;

		public GUIStyle LabelTitle;

		public GUIStyle LabelTitle16;

		public GUIStyle SliderBar;

		public GUIStyle SliderThumb;

		public GUIStyle BtTransparent;

		public GUIStyle BtListNormal;

		public Color ButtonColor = new Color(0.7f, 0.9f, 0.7f, 1f);

		public CustomStyle()
		{
			Texture2D background = Resources.Load<Texture2D>("Textures/gray");
			Texture2D background2 = Resources.Load<Texture2D>("Textures/white");
			Texture2D background3 = Resources.Load<Texture2D>("Textures/black");
			Texture2D background4 = Resources.Load<Texture2D>("Textures/green");
			Texture2D background5 = Resources.Load<Texture2D>("Textures/greendark");
			Texture2D background6 = Resources.Load<Texture2D>("Textures/greenback");
			Texture2D background7 = Resources.Load<Texture2D>("Textures/greenlight");
			BtStandard = new GUIStyle("Button");
			BtSelected = new GUIStyle("Button");
			BtSelected.fontStyle = FontStyle.Bold;
			BtSelected.normal.textColor = new Color(0.5f, 0.9f, 0.5f);
			BtSelected.hover.textColor = BtSelected.normal.textColor;
			BtSelected.active.textColor = BtSelected.normal.textColor;
			BtTransparent = new GUIStyle("Button");
			BtTransparent.normal.background = null;
			BtTransparent.active.background = null;
			BtTransparent.alignment = TextAnchor.UpperLeft;
			BtTransparent.border = new RectOffset(0, 0, 0, 0);
			BtTransparent.padding = new RectOffset(0, 0, 0, 0);
			BtListNormal = new GUIStyle("Button");
			BtListNormal.normal.background = null;
			BtListNormal.active.background = null;
			BtListNormal.alignment = TextAnchor.UpperLeft;
			BtListNormal.border = new RectOffset(1, 1, 1, 1);
			BtListNormal.padding = new RectOffset(0, 0, 0, 0);
			ItemSelected = new GUIStyle("label");
			ItemSelected.normal.background = background7;
			ItemSelected.alignment = TextAnchor.UpperLeft;
			ItemNotSelected = new GUIStyle("label");
			ItemNotSelected.alignment = TextAnchor.UpperLeft;
			ItemNotSelectedCentered = new GUIStyle("label");
			ItemNotSelectedCentered.alignment = TextAnchor.UpperCenter;
			BackgPopupList = new GUIStyle("box");
			BackgPopupList.normal.background = Resources.Load<Texture2D>("Textures/window");
			BackgMidiList = new GUIStyle("textField");
			BacgDemos = new GUIStyle("box");
			BacgDemos.normal.background = background;
			BacgDemos.normal.textColor = Color.black;
			BacgDemos1 = new GUIStyle("box");
			BacgDemos1.normal.background = background6;
			BacgDemos1.normal.textColor = Color.black;
			VScroll = new GUIStyle("verticalScrollbar");
			HScroll = new GUIStyle("horizontalScrollbar");
			TitleLabel1 = new GUIStyle("label");
			TitleLabel1.fontSize = 20;
			TitleLabel1.alignment = TextAnchor.MiddleLeft;
			TitleLabel2 = new GUIStyle("label");
			TitleLabel2.fontSize = 16;
			TitleLabel2.alignment = TextAnchor.MiddleLeft;
			TitleLabel2Centered = new GUIStyle("label");
			TitleLabel2Centered.fontSize = 16;
			TitleLabel2Centered.alignment = TextAnchor.MiddleCenter;
			TitleLabel3 = new GUIStyle("label");
			TitleLabel3.alignment = TextAnchor.UpperLeft;
			TitleLabel3.fontSize = 14;
			LabelRight = new GUIStyle("label");
			LabelRight.alignment = TextAnchor.UpperRight;
			LabelRight.fontSize = 14;
			LabelLeft = new GUIStyle("label");
			LabelLeft.alignment = TextAnchor.UpperLeft;
			LabelLeft.fontSize = 14;
			LabelCentered = new GUIStyle("Label");
			LabelCentered.alignment = TextAnchor.MiddleCenter;
			LabelAlert = new GUIStyle("Label");
			LabelAlert.alignment = TextAnchor.MiddleLeft;
			LabelAlert.wordWrap = true;
			LabelAlert.normal.textColor = new Color(0.6f, 0.1f, 0.1f);
			LabelAlert.fontSize = 12;
			LabelGreen = new GUIStyle("Label");
			LabelGreen.alignment = TextAnchor.MiddleLeft;
			LabelGreen.wordWrap = true;
			LabelGreen.normal.textColor = new Color(0f, 0.5f, 0f);
			LabelGreen.fontSize = 12;
			SliderBar = new GUIStyle("horizontalslider");
			SliderBar.alignment = TextAnchor.LowerLeft;
			SliderBar.margin = new RectOffset(4, 4, 10, 4);
			SliderThumb = new GUIStyle("horizontalsliderthumb");
			SliderThumb.alignment = TextAnchor.LowerLeft;
			KeyWhite = new GUIStyle("Button");
			KeyWhite.normal.background = background2;
			KeyWhite.normal.textColor = new Color(0.1f, 0.1f, 0.1f);
			KeyWhite.alignment = TextAnchor.UpperCenter;
			KeyWhite.fontSize = 14;
			KeyBlack = new GUIStyle("Button");
			KeyBlack.normal.background = background3;
			KeyBlack.normal.textColor = new Color(0.9f, 0.9f, 0.9f);
			KeyBlack.alignment = TextAnchor.UpperCenter;
			KeyBlack.fontSize = 14;
			TextFieldMultiLine = new GUIStyle("textField");
			TextFieldMultiLine.alignment = TextAnchor.UpperLeft;
			TextFieldMultiLine.wordWrap = true;
			TextFieldMultiCourier = new GUIStyle("textField");
			TextFieldMultiCourier.alignment = TextAnchor.UpperLeft;
			TextFieldMultiCourier.wordWrap = true;
			TextFieldMultiCourier.richText = true;
			TextFieldMultiCourier.font = Resources.Load<Font>("Courier");
			LabelList = new GUIStyle("label");
			LabelList.alignment = TextAnchor.MiddleLeft;
			LabelList.normal.textColor = Color.black;
			LabelList.wordWrap = false;
			LabelList.fontSize = 12;
			LabelList.border = new RectOffset(0, 0, 0, 0);
			LabelList.padding = new RectOffset(0, 0, 0, 0);
			LabelZone = new GUIStyle("textField");
			LabelZone.alignment = TextAnchor.MiddleLeft;
			LabelZone.normal.background = background4;
			LabelZone.normal.textColor = Color.black;
			LabelZone.wordWrap = true;
			LabelZone.fontSize = 14;
			LabelZoneCentered = new GUIStyle("textField");
			LabelZoneCentered.alignment = TextAnchor.MiddleCenter;
			LabelZoneCentered.normal.background = background4;
			LabelZoneCentered.normal.textColor = Color.black;
			LabelZoneCentered.wordWrap = true;
			LabelZoneCentered.fontSize = 14;
			LabelTitle = new GUIStyle("textField");
			LabelTitle.alignment = TextAnchor.MiddleCenter;
			LabelTitle.normal.background = background5;
			LabelTitle.normal.textColor = Color.black;
			LabelTitle.wordWrap = true;
			LabelTitle.fontSize = 14;
			LabelTitle16 = new GUIStyle("textField");
			LabelTitle16.alignment = TextAnchor.MiddleCenter;
			LabelTitle.normal.background = background5;
			LabelTitle16.normal.textColor = Color.black;
			LabelTitle16.wordWrap = true;
			LabelTitle16.fontSize = 16;
			BlueText = new GUIStyle("textArea");
			BlueText.normal.textColor = new Color(0f, 0f, 0.99f);
			BlueText.alignment = TextAnchor.UpperLeft;
		}

		public Texture2D SetColor(Texture2D tex2, Color32 color)
		{
			Color32[] pixels = tex2.GetPixels32();
			for (int i = 0; i < pixels.Length; i++)
			{
				pixels[i] = color;
			}
			tex2.SetPixels32(pixels);
			tex2.Apply();
			return tex2;
		}
	}
}
