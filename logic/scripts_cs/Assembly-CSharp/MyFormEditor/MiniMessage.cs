using form;
using kairo.unity.ui;

namespace MyFormEditor;

public class MiniMessage : SubFormEx
{
	private new enum STATE
	{
		FADE_IN = 0,
		STAY = 1,
		FADE_OUT = 2
	}

	private string message_;

	private State<STATE> myState_;

	private int y_;

	private int alpha_;

	private int fps_;

	public MiniMessage(string message, int fps)
	{
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}
}
