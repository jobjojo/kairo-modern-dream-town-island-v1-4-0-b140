using UnityEngine;
using form;
using kairo.unity.graphics;
using kairo.unity.surface;
using kairo.unity.ui;

namespace MyFormEditor;

public class OffscreenUtil
{
	public enum OriginX
	{
		Left = 0,
		Center = 1,
		Right = 2
	}

	public enum OriginY
	{
		Top = 0,
		Middle = 1,
		Bottom = 2
	}

	public delegate bool DelegateDynamicRender(OffscreenArg arg);

	public delegate bool DelegateStaticRender(OffscreenArg arg);

	public delegate bool DelegateOnTouch(OnTouchOffscreenArg arg);

	private Offscreen offscreen_;

	private bool isUpdateStaticRender_;

	private MyFormBase formBase_;

	private string ofscreenMainName_;

	private Rect rect_;

	private bool isThumbnail_;

	private FormEditorCamera camera_;

	private OriginX offsetOriginX_;

	private OriginY offsetOriginY_;

	private OriginX offsetOriginXFullScreen_;

	private OriginY offsetOriginYFullScreen_;

	private DelegateDynamicRender dynamicRender_;

	private DelegateStaticRender staticRender_;

	private DelegateOnTouch onTouch_;

	private bool isBlur_;

	private int refId_;

	public bool IsThumbnail
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public bool IsFullScreen { get; private set; }

	public OffscreenUtil(MyFormBase formBase)
	{
	}

	public OffscreenUtil(MyFormBase formBase, bool isUseBlur, OriginX offsetOriginX = OriginX.Right, OriginY offsetOriginY = OriginY.Top, DelegateDynamicRender dynamicRender = null, DelegateStaticRender staticRender = null, int refId = -1, OriginX offsetOriginXFullScreen = OriginX.Right, OriginY offsetOriginYFullScreen = OriginY.Top, DelegateOnTouch onTouch = null, Offscreen destOffscreen = null, FormEditorCamera camera = null)
	{
	}

	private void Init(MyFormBase formBase, bool isUseBlur = true, OriginX offsetOriginX = OriginX.Right, OriginY offsetOriginY = OriginY.Top, int refId = -1, OriginX offsetOriginXFullScreen = OriginX.Right, OriginY offsetOriginYFullScreen = OriginY.Top, Offscreen destOffscreen = null)
	{
	}

	public Offscreen GetOffscreen()
	{
		return null;
	}

	public FormEditorCamera GetCamera()
	{
		return null;
	}

	public int GetX()
	{
		return 0;
	}

	public int GetY()
	{
		return 0;
	}

	public void OnTouchEvent(TouchEvent e)
	{
	}

	public void SetEnableControl(bool isEnable)
	{
	}

	public bool IsEnableControl()
	{
		return false;
	}

	public void SetScale(int scale)
	{
	}

	public int GetScale()
	{
		return 0;
	}

	public void SetOffscreenName(string name)
	{
	}

	public int GetOffscreenX()
	{
		return 0;
	}

	public int GetOffscreenY()
	{
		return 0;
	}

	public void SetOffscreenX(int x)
	{
	}

	public void SetOffscreenY(int x)
	{
	}

	public void Update()
	{
	}

	public void Draw(kairo.unity.ui.Graphics g, float x, float y, int width, int height, float scale = 1f, int sx = 0, int sy = 0, int swidth = -1, int sheight = -1, bool isFullScreen = false)
	{
	}

	public bool OnTouchOffscreen(Vector2 touchPos)
	{
		return false;
	}

	public void UpdateStaticsOffscreenPos()
	{
	}

	private bool StaticRender(kairo.unity.ui.Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool DynamicRender(kairo.unity.ui.Graphics g, Offscreen offscreen)
	{
		return false;
	}

	private bool Active()
	{
		return false;
	}

	public bool CheckMainBlurDraw()
	{
		return false;
	}

	private void _DynamicRender(kairo.unity.ui.Graphics g, Offscreen offscreen = null)
	{
	}

	private void GetLayoutMethod(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	private int GetScaleMin()
	{
		return 0;
	}
}
