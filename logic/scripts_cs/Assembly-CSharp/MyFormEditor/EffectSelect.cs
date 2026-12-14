using kairo.unity.ui;
using main;

namespace MyFormEditor;

public class EffectSelect : Rect
{
	public const int DEFAULT_MAX_SIZE = 6;

	protected int counter_;

	private bool isVisible_;

	private Res.RESFORMEDITOR_IMG imgId_;

	private bool isUseAnim_;

	protected int alpha_;

	protected float plusSize_;

	private int maxSize_;

	public static int MaxFrame { get; set; }

	public bool isVisible
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public EffectSelect(Res.RESFORMEDITOR_IMG imgId, bool isUseAnim, int maxSize = 6)
	{
	}

	public void Init()
	{
	}

	public virtual void Update(bool isTopForm)
	{
	}

	public void Draw(Graphics g)
	{
	}
}
