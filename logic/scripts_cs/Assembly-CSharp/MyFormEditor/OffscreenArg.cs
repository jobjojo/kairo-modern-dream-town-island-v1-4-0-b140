using kairo.unity.graphics;
using kairo.unity.ui;

namespace MyFormEditor;

public class OffscreenArg
{
	public Graphics G { get; private set; }

	public int RefId { get; private set; }

	public Offscreen Offscreen { get; private set; }

	public float OffsetX { get; private set; }

	public float OffsetY { get; private set; }

	public float Scale { get; private set; }

	public OffscreenArg(Graphics g, Offscreen offscreen, int refId, FormEditorCamera camera)
	{
	}
}
