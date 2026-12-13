using System;
using TMPro;
using UnityEngine;

[Serializable]
public class PosterTextData
{
	public string textKey;

	public IntVector2 position;

	public IntVector2 size;

	public TMP_FontAsset font;

	public int fontSize;

	public Color color;

	public FontStyles style;

	public TextAlignmentOptions alignment;

	public PosterTextData()
	{
		textKey = "pst_key";
		position = new IntVector2(32, 32);
		size = new IntVector2(192, 192);
		fontSize = 0;
		color = Color.white;
		style = FontStyles.Normal;
		alignment = TextAlignmentOptions.Center;
	}
}
