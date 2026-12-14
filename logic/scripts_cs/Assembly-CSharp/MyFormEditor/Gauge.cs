using kairo.unity.ui;

namespace MyFormEditor;

public class Gauge : MySprite
{
	private float value_;

	private float defferenceValue_;

	private bool isVertical_;

	private bool isAlignLeft_;

	private bool isLoop_;

	private int kindId_;

	private int kindIdDefference_;

	public int MarginSize { get; set; }

	public int KindId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int KindIdDefference
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int KindNum { get; private set; }

	public Gauge(bool isVertical = false, int kindNum = 1, bool isLoop = false)
	{
	}

	public void SetValue(float value)
	{
	}

	public void SetDefValue(float defferenceValue)
	{
	}

	public void SetAlignLeft(bool isAlignLeft)
	{
	}

	public override void SetImage(Image image)
	{
	}

	public override void Draw(Graphics g)
	{
	}
}
