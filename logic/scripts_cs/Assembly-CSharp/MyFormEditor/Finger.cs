using kairo.unity.ui;

namespace MyFormEditor;

public class Finger
{
	public enum FINGER_POS
	{
		AUTO = 0,
		LEFT = 1,
		RIGHT = 2
	}

	private const int FRAME_NUM = 16;

	private int animCounter_;

	public FINGER_POS FingerPos { get; set; }

	public int X { get; set; }

	public int Y { get; set; }

	public bool IsVisible { get; set; }

	public void Update()
	{
	}

	public void Draw(Graphics g)
	{
	}
}
