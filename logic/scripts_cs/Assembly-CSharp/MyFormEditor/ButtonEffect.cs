using kairo.unity.surface;
using kairo.unity.ui;

namespace MyFormEditor;

public class ButtonEffect
{
	public enum EFFECT_VECTOR
	{
		LEFT_OR_UP = 0,
		RIGHT_OR_DOWN = 1,
		BOTH = 2,
		NONE = 3
	}

	public SurfaceBase surface_;

	public float x_;

	public float y_;

	public float vx_;

	public float vy_;

	public float ax_;

	public float ay_;

	public long time_;

	public long key_;

	public int id_;

	public MyEffectArg arg_;

	internal long lastFrameTime_;

	private EFFECT_VECTOR effectVectorX_;

	private EFFECT_VECTOR effectVectorY_;

	public static int ID_BUTTON;

	public static int ID_BUILDTAB;

	public static int ID_HUMAN;

	public static int ID_MAPCHIP;

	public static int ID_RES_SCALE;

	public static int ID_TAB;

	public static int ID_GRADATION_BOX;

	public void Init(SurfaceBase surface, int id, float x, float y, TouchComponent component, EFFECT_VECTOR effectVectorX = EFFECT_VECTOR.BOTH, EFFECT_VECTOR effectVectorY = EFFECT_VECTOR.BOTH)
	{
	}

	public void Init(SurfaceBase surface, int id, float x, float y, TouchComponent component, MyEffectArg arg, EFFECT_VECTOR effectVectorX, EFFECT_VECTOR effectVectorY)
	{
	}

	public bool Frame()
	{
		return false;
	}

	public void Draw(Graphics g)
	{
	}

	public void DrawSebScale(Graphics g, int x, int y, Seb seb, int frame, int width, int height)
	{
	}

	public static void FillRect3(Graphics g, float x, float y, float width, float height, int color1, int color2, int color3)
	{
	}
}
