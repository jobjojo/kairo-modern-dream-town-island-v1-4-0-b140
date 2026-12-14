using System.Collections.Generic;
using MyFormEditor;
using kairo.unity.ui;

namespace form;

public class ScriptEx
{
	public enum HorizontalAlignment
	{
		NONE = -1,
		LEFT = 0,
		CENTER = 1,
		RIGHT = 2
	}

	public enum VerticalAlignment
	{
		NONE = -1,
		TOP = 0,
		MIDDLE = 1,
		BOTTOM = 2
	}

	protected int frameNum_;

	protected int counter_;

	protected ScriptEvent[] scriptEvents_;

	protected Dictionary<int, MyFormEditor.Script> scripts_;

	protected Dictionary<int, ScriptObject> allScriptObjects_;

	protected List<ScriptObject> rootScriptObjects_;

	public SubFormEx subForm_;

	private bool isDrawForm_;

	protected bool isWaitForStopFormTimeLine_;

	public static ResourceManagerExtension.SEB_ORIGIN_KIND SebOriginKind { get; set; }

	protected int MaxFrameNum { get; set; }

	public int CanvasWidth { get; set; }

	public int CanvasHeight { get; set; }

	public bool IsDrawForm
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public static string LT(string text)
	{
		return null;
	}

	public void Init()
	{
	}

	public virtual void Init(int canvasWidth, int canvasHeight)
	{
	}

	public void GotoFirstFrame()
	{
	}

	public virtual bool Update()
	{
		return false;
	}

	protected virtual void InitFrame()
	{
	}

	public virtual void Draw(Graphics g, float canvasX = 0f, float canvasY = 0f, int canvasWidth = 240, int canvasHeight = 300, bool isEnableFukidashi = true)
	{
	}

	public virtual void DrawObject(ScriptObjectDrawArg arg)
	{
	}
}
