namespace MyFormEditor;

public class MyGraphData
{
	public enum SCALE_TEXT_PLACE
	{
		なし = 0,
		左 = 1,
		右 = 2,
		MAX = 3
	}

	public enum DISP_TYPE
	{
		棒グラフ = 0,
		折れ線グラフ = 1,
		MAX = 2
	}

	public bool IsVisible { get; set; }

	public int MinValue { get; set; }

	public int MaxValue { get; set; }

	public bool IsMaxValueTopY { get; set; }

	public SCALE_TEXT_PLACE ScaleTextPlace { get; set; }

	public DISP_TYPE DispType { get; set; }

	public int ScaleValue { get; set; }

	public bool IsDispScaleLine { get; set; }

	public int ColorLine { get; set; }

	public int ColorFill { get; set; }

	private int[] Values { get; set; }

	private float[] fValues { get; set; }

	public int Width { get; private set; }

	public MyGraphData(SCALE_TEXT_PLACE scaleTextPlace, DISP_TYPE dispType, int minValue, int maxValue, bool isMaxValueTopY, int scaleValue, bool isDispScaleLine, int colorLine, int colorFill = -16744448, int width = 6)
	{
	}

	public void SetValues(int[] values)
	{
	}

	public void SetValues(float[] values)
	{
	}

	public float GetValue(int index)
	{
		return 0f;
	}
}
