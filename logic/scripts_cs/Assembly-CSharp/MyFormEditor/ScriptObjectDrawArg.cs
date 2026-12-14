using kairo.unity.ui;

namespace MyFormEditor;

public class ScriptObjectDrawArg
{
	public Graphics G { get; private set; }

	public int CustomId { get; private set; }

	public float X { get; private set; }

	public float Y { get; private set; }

	public int SebId { get; private set; }

	public bool IsRight { get; private set; }

	public int AnimCounter { get; private set; }

	public float Scale { get; private set; }

	public ScriptObjectDrawArg(Graphics g, int id, float x, float y, int sebId, bool isRight, int animCounter, float scale = 1f)
	{
	}
}
