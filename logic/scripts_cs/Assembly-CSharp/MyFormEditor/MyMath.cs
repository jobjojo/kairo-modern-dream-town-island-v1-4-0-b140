using kairo.unity.m3d4.util3d;
using kairo.unity.ui;

namespace MyFormEditor;

public class MyMath
{
	private static int[] ancPos_;

	public static int ANCHOR_WIDTH_CENTER;

	public static int ANCHOR_HEIGHT_CENTER;

	public static bool IsHit(int x1, int y1, int width1, int height1, int x2, int y2, int width2, int height2)
	{
		return false;
	}

	public static bool IsHit(float x1, float y1, float width1, float height1, float x2, float y2, float width2, float height2)
	{
		return false;
	}

	public static bool IsHit(Rect rect1, int x2, int y2, int width2, int height2)
	{
		return false;
	}

	public static bool IsHit(Rect rect1, Rect rect2)
	{
		return false;
	}

	public static bool IsHit(int value1, int size1, int value2, int size2)
	{
		return false;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h)
	{
		return null;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h, int offSet_y)
	{
		return null;
	}

	public static int[] SetOffsetPosCenter(Graphics g, int object_w, int object_h, int offSet_y, int drawArea_h)
	{
		return null;
	}

	public static int[] GetAnchorPos(int object_w, int object_h)
	{
		return null;
	}

	public static int[] GetAnchorPos(int object_w, int object_h, int offSet_x, int offSet_y, int drawArea_w, int drawArea_h, int anchor)
	{
		return null;
	}

	public static float GetPosByCosMaxToMinSpeed(int maxFrame, int counter, float startPos, float endPos)
	{
		return 0f;
	}

	public static Vector3D GetPosByCos(int maxFrame, int counter, Vector3D startPos, Vector3D endPos)
	{
		return null;
	}

	public static Pos GetPosByCos(int maxFrame, int counter, Pos startPos, Pos endPos)
	{
		return default;
	}

	public static long GetPosByCos(int maxFrame, int counter, long startPos, long endPos)
	{
		return 0L;
	}

	public static int GetPosByCos(int maxFrame, int counter, int startPos, int endPos)
	{
		return 0;
	}

	public static float GetPosByCos(int maxFrame, int counter, float startPos, float endPos)
	{
		return 0f;
	}

	public static int GetPosByCos(int maxFrame, float counter, int startPos, int endPos)
	{
		return 0;
	}

	public static int GetPosConstant(int maxFrame, int counter, int startPos, int endPos)
	{
		return 0;
	}

	public static int GetPosConstant(int maxFrame, float counter, int startPos, int endPos)
	{
		return 0;
	}

	public static float GetPosConstant(int maxFrame, int counter, float startPos, float endPos)
	{
		return 0f;
	}

	public static int GetPosConstSpeed(int maxFrame, int counter, int startPos, int endPos)
	{
		return 0;
	}

	public static float GetPosConstSpeed(int maxFrame, int counter, float startPos, float endPos)
	{
		return 0f;
	}

	public static void DrawCircle(Graphics g, float centerX, float centerY, int redius, int vertexNum, float rot = 0f)
	{
	}

	public static void DrawCircle(Graphics g, float centerX, float centerY, int vertexNum, int redius, float startRot, float allRadian, int fillColor, int lineColor)
	{
	}

	public static float ClampMin(float source, float min)
	{
		return 0f;
	}

	public static int ClampMin(int source, int min)
	{
		return 0;
	}

	public static int GetParameter(int firstValue, int maxValue, int level, int maxLevel, bool isLimitMax = true)
	{
		return 0;
	}

	public static int GetAutoAlpha(int currentFrame, int moveFrame, int waitFrame, int alphaMin, int alphaMax)
	{
		return 0;
	}
}
