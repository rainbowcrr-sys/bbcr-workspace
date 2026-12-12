using System.IO;
using System.Text;
using MPTK.NAudio.Utils;

namespace MPTK.NAudio.Midi
{
	public class TextEvent : MetaEvent
	{
		private string text;

		public string Text
		{
			get
			{
				return text;
			}
			set
			{
				text = value;
				metaDataLength = text.Length;
			}
		}

		public TextEvent(BinaryReader br, int length)
		{
			Encoding instance = ByteEncoding.Instance;
			text = instance.GetString(br.ReadBytes(length));
		}

		public TextEvent(string text, MetaEventType metaEventType, long absoluteTime)
			: base(metaEventType, text.Length, absoluteTime)
		{
			this.text = text;
		}

		public override MidiEvent Clone()
		{
			return (TextEvent)MemberwiseClone();
		}

		public override string ToString()
		{
			return $"{base.ToString()} {text}";
		}

		public override void Export(ref long absoluteTime, BinaryWriter writer)
		{
			base.Export(ref absoluteTime, writer);
			byte[] bytes = ByteEncoding.Instance.GetBytes(text);
			writer.Write(bytes);
		}
	}
}
