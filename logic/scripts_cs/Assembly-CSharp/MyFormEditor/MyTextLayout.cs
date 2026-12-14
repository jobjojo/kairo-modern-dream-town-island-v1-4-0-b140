using kairo.unity.ui;

namespace MyFormEditor;

public class MyTextLayout : TextLayout
{
	private bool isOneCharacterAtATime_;

	private bool isShadow_;

	public bool isOneCharacterAtATime
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool isShadow
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public MyTextLayout()
	{
	}

	public MyTextLayout(bool autoScale, bool localizeFontEnable = true)
	{
	}

	public int GetMaxPage()
	{
		return 0;
	}

	public void Draw(Graphics g, float dx, float dy, int boldColor = -1, int scrollV = -1)
	{
	}
}
