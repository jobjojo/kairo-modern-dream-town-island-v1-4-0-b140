using data;
using java.io;
using kairo.unity.ui;
using kairo.unity.util;

namespace game;

public class Tutorial : BaseGame, ISerializable
{
	public TutorialData data_;

	public bool comp_;

	public bool running_;

	public void Init(TutorialData data)
	{
	}

	private void _update()
	{
	}

	public void _draw(Graphics g, float x, float y, int anchor)
	{
	}

	public bool isStartTutorial()
	{
		return false;
	}

	public void Serialize(OutputStream os)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}

	public static void Update()
	{
	}

	public static bool Draw(Graphics g, int x, int y, int anchor = 64)
	{
		return false;
	}

	public static int GetHeight()
	{
		return 0;
	}

	public static int GetWidth()
	{
		return 0;
	}

	public static Tutorial GetRunningTutorial()
	{
		return null;
	}
}
