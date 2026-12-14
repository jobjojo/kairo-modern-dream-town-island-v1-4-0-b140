using kairo.unity.ui;

namespace MyFormEditor;

internal static class SebImage
{
	public static void Draw(ResourceManager source, Graphics g, float baseX, float baseY, int sebId, int frame, int imgId, int layer = -1, int scale = 100, int anchor = 17, int flipMode = 0, float scaleW = 1f, float scaleH = 1f)
	{
	}

	public static void Draw(ResourceManager source, Graphics g, float baseX, float baseY, int sebId, int frame, int imgId, int layer, float scale, int anchor = 17, int flipMode = 0, ResourceManagerExtension.SEB_ORIGIN_KIND sebOriginKind = ResourceManagerExtension.SEB_ORIGIN_KIND.CENTER, float scaleW = 1f, float scaleH = 1f)
	{
	}

	public static void Draw(ResourceManager source, Graphics g, float baseX, float baseY, int sebId, int frame, int[] imgId, float scale, int anchor, int flipMode, ResourceManagerExtension.SEB_ORIGIN_KIND originKind, float scaleW, float scaleH)
	{
	}

	public static void Draw(ResourceManager source, Graphics g, float baseX, float baseY, int sebId, int frame, int[] imgId, float scale, int anchor, int flipMode, ResourceManagerExtension.SEB_ORIGIN_KIND originKind, bool[] isVisibleLayers = null, float scaleW = 1f, float scaleH = 1f)
	{
	}

	public static void Draw(ResourceManager source, Graphics g, float baseX, float baseY, int sebId, int frame, int[] imgId = null, int scale = 100, int anchor = 17, int flipMode = 0, bool[] isVisibleLayers = null, float scaleW = 1f, float scaleH = 1f)
	{
	}

	public static void Draw(ResourceManager source, Graphics g, float baseX, float baseY, int sebId, int frame, int[] imgId = null, float scale = 1f, int anchor = 17, int flipMode = 0, bool[] isVisibleLayers = null, ResourceManagerExtension.SEB_ORIGIN_KIND originKind = ResourceManagerExtension.SEB_ORIGIN_KIND.CENTER, float scaleW = 1f, float scaleH = 1f)
	{
	}
}
