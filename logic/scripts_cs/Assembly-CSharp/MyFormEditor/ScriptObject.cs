using System.Collections.Generic;
using form;
using kairo.unity.ui;

namespace MyFormEditor;

public class ScriptObject
{
	public delegate void OnDrawChara(ScriptObjectDrawArg arg);

	private float posX_;

	private float posY_;

	public float FirstPosX;

	public float FirstPosY;

	public ResourceManager Res;

	public int SebId;

	public int SebIdU;

	private Script script_;

	private bool isRight_;

	private bool isFront_;

	private string fukidashiText_;

	private ScriptEx scriptEx_;

	private Image image_;

	private bool isVisible_;

	private Rect rectClipping_;

	private ScriptEx.HorizontalAlignment horizontalAlignmentClipping_;

	private ScriptEx.VerticalAlignment verticalAlignmentClipping_;

	public OnDrawChara onDrawChara_;

	public List<ScriptObject> ListChildren { get; set; }

	public float PosX
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public float PosY
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public bool IsRight
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsUseMethodOnDraw { get; set; }

	public int Uid { get; set; }

	public int CustomId { get; private set; }

	public ScriptEx.HorizontalAlignment HorizontalAlignment { get; private set; }

	public ScriptEx.VerticalAlignment VerticalAlignment { get; private set; }

	public ScriptObject(float posX, float posY, ScriptEx scriptEx)
	{
	}

	public void Init(int uid, bool isUseMethodOnDraw, Image image, int customId = 0, Rect rectClipping = null, ScriptEx.HorizontalAlignment horizontalAlignmentClipping = ScriptEx.HorizontalAlignment.LEFT, ScriptEx.VerticalAlignment verticalAlignmentClipping = ScriptEx.VerticalAlignment.TOP, OnDrawChara onDrawChara = null)
	{
	}

	public void SetScript(Script script)
	{
	}

	public bool Update(int counter, int canvasWidth, int canvasHeight)
	{
		return false;
	}

	private int GetMaxFrame(ResourceManager source, int sebId)
	{
		return 0;
	}

	public void Draw(Graphics g, int id, float canvasX, float canvasY, int counter, bool isEnableFukidashi, ResourceManagerExtension.SEB_ORIGIN_KIND sebOriginKind = ResourceManagerExtension.SEB_ORIGIN_KIND.CENTER)
	{
	}

	private ScriptObjectDrawArg Draw(Graphics g, float canvasX, float canvasY, int counter, bool isEnableFukidashi)
	{
		return null;
	}

	private void GetPosByAlingment(Image image, ref float x, ref float y)
	{
	}

	private bool UpdateFukidashi(bool isInit, int counter)
	{
		return false;
	}

	private bool UpdateMove(bool isInit, int counter, int canvasWidth, int canvasHeight)
	{
		return false;
	}

	private bool UpdateMoveフレームを指定(ScriptTypeData typeData, int counter, float endPosX, float endPosY)
	{
		return false;
	}

	private bool UpdateMoveスピードを指定(float endPosX, float endPosY, float speed)
	{
		return false;
	}

	public static void GetEndPos(Script script, int canvasWidth, int canvasHeight, ref float endPosX, ref float endPosY)
	{
	}
}
