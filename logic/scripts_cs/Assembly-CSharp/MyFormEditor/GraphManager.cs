using System.Collections.Generic;
using kairo.unity.ui;

namespace MyFormEditor;

public class GraphManager
{
	private List<MyGraphData> listGraphData_;

	private KeyFocus keyFocus_;

	public List<MyGraphData> ListGraphData => null;

	public int Width { get; set; }

	public int Height { get; set; }

	public int ColorScaleLine { get; set; }

	public int ColorScaleText { get; set; }

	public int ColorBg { get; set; }

	public int ColorSelect { get; set; }

	public int GraphHorizontalNum { get; set; }

	public bool IsEnableSelect { get; set; }

	public int SelectingId { get; set; }

	public int Uid { get; set; }

	public bool IsKeyFocus { get; set; }

	public bool IsVisibleSplitLine { get; set; }

	public int SplitLineNum { get; set; }

	public int SplitLineNumYoko { get; set; }

	public int ColorSplitLine { get; set; }

	public bool IsVisibleFrameLine { get; set; }

	public int ColorFrameLine { get; set; }

	public int FontSizeScale { get; private set; }

	public int FirstSelectId { get; private set; }

	public GraphManager(int uid, int width, int height, int colorScaleLine, int colorScaleText, int colorBg, int colorSelect, int graphHorizontalNum, bool isEnableSelect, bool isVisibleSplitLine = false, int splitNum = 1, int colorSplitLine = 0, bool isVisibleFrameLine = false, int colorFrameLine = 0, int splitLineNumYoko = 0, int fontSizeScale = 10, int firstSelectId = 0)
	{
	}

	public void Clear()
	{
	}

	public void AddData(MyGraphData graphData)
	{
	}

	public bool Update()
	{
		return false;
	}

	public void SetKeyFocus(KeyFocus keyFocus)
	{
	}

	public int OnClick(Key.ID keyId)
	{
		return 0;
	}

	public int Draw(Graphics g, float x, float y, int frameCounter, float mouseX, float mouseY, KeyFocus keyFocus)
	{
		return 0;
	}

	private void DrawGraphComponentScale(Graphics g, MyGraphData data, int value, float leftX, float lineY)
	{
	}
}
