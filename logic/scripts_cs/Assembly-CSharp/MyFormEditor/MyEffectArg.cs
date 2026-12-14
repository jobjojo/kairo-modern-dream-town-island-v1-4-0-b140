using kairo.unity.ui;

namespace MyFormEditor;

public class MyEffectArg
{
	public Image Img { get; private set; }

	public float Width { get; private set; }

	public float Height { get; private set; }

	public float U { get; private set; }

	public float V { get; private set; }

	public float SWidth { get; private set; }

	public float SHeight { get; private set; }

	public int FlipMode { get; private set; }

	public MyEffectArg(Image img, float width, float height, float u, float v, float swidth, float sheight, int flipMode)
	{
	}
}
