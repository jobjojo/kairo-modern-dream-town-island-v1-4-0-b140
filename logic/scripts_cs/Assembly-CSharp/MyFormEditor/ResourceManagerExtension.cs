using kairo.unity.ui;

namespace MyFormEditor;

public static class ResourceManagerExtension
{
	public enum FLIP_MODE
	{
		NONE = 0,
		HORIZONTAL = 1,
		VERTICAL = 2
	}

	public enum SEB_ORIGIN_KIND
	{
		NONE = -1,
		CENTER = 0,
		LEFT_OLD = 1,
		DEFAULT = 2,
		LEFT = 3
	}

	private class AnimationTransform
	{
		public int x;

		public int y;

		public int scaleX;

		public int scaleY;

		public int angle;
	}

	private static AnimationTransform animationTrans_;

	public static void DrawSebEx(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame = -1, int scale = 100, int anchor = 17, SEB_ORIGIN_KIND sebOriginKind = SEB_ORIGIN_KIND.CENTER)
	{
	}

	public static int DrawSebImg(this ResourceManager source, Graphics g, float baseX, float baseY, int sebId, int frame, int layerId, int imageId, FLIP_MODE flipMode, SEB_ORIGIN_KIND sebOriginKind = SEB_ORIGIN_KIND.CENTER)
	{
		return 0;
	}

	public static int DrawSebImg(this ResourceManager source, Graphics g, float baseX, float baseY, int sebId, int frame, int imageId, FLIP_MODE flipMode, SEB_ORIGIN_KIND sebOriginKind = SEB_ORIGIN_KIND.CENTER)
	{
		return 0;
	}

	public static int DrawSebImg(this ResourceManager source, Graphics g, float baseX, float baseY, int sebId, int frame, int imgId, int layer = -1, int scale = 100, int anchor = 17, int flipMode = 0, SEB_ORIGIN_KIND sebOriginKind = SEB_ORIGIN_KIND.CENTER)
	{
		return 0;
	}

	public static int DrawSebImg(this ResourceManager source, Graphics g, float baseX, float baseY, int sebId, int frame, int imgId, int layer = -1, float scale = 1f, int anchor = 17, int flipMode = 0, SEB_ORIGIN_KIND sebOriginKind = SEB_ORIGIN_KIND.CENTER, float scaleW = 1f, float scaleH = 1f)
	{
		return 0;
	}

	private static void DrawSebImg(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int[] imgIds, int scale = 100)
	{
	}

	private static AnimationTransform PopOut(int frame)
	{
		return null;
	}

	public static void DrawScaledSeb(this ResourceManager source, Graphics g, int x, int y, int sebId, int scale)
	{
	}

	public static void DrawScaledSeb(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int scale)
	{
	}

	public static void DrawScaledSeb(this ResourceManager source, Graphics g, int x, int y, int sebId, int frame, int layer, int scale)
	{
	}

	public static int[][] LoadImageAnimationInfos(this ResourceManager source)
	{
		return null;
	}
}
