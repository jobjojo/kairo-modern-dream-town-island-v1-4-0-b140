using kairo.unity.ui;

namespace form;

public class OnDrawData
{
	private Graphics g_;

	private float x_;

	private float y_;

	private int width_;

	private int height_;

	private int id_;

	private int refId_;

	public Graphics G => null;

	public int iX => 0;

	public float X
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int iY => 0;

	public float Y
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float Width => 0f;

	public float Height => 0f;

	public int Id => 0;

	public int RefId { get; private set; }

	public int SebId { get; private set; }

	public int FlipMode { get; private set; }

	public float Scale { get; set; }

	public OnDrawData(Graphics g, float x, float y, int width, int height, int id = -1, int sebId = -1, int refId = -1, int flipMode = 0, float scale = 1f)
	{
	}
}
