using kairo.unity.ui;

namespace MyFormEditor;

public class TouchEffect
{
	private readonly int MAX_FRAME;

	private int touchX_;

	private int touchY_;

	private int frame_;

	public int TouchX => 0;

	public int TouchY => 0;

	public TouchEffect(int touchX, int touchY)
	{
	}

	public bool Update()
	{
		return false;
	}

	public void Draw(Graphics g, Image image)
	{
	}
}
