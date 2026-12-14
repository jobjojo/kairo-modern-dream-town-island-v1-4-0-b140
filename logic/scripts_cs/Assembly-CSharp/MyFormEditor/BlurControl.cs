using kairo.unity.graphics;

namespace MyFormEditor;

public class BlurControl
{
	internal static BlurControl instance_;

	private int screenWidth_;

	private Blur blur_;

	private int blurFrame_;

	private bool isShowingBlur_;

	private bool isEnableBlur_;

	public bool IsStopBlurOnCounterMax;

	private static Offscreen offscreen_;

	public int BlurFrame => 0;

	public static Offscreen Offscreen
	{
		set
		{
		}
	}

	public static BlurControl GetInstance()
	{
		return null;
	}

	public static void ResetInstance()
	{
	}

	public void UpdateMainBlur()
	{
	}

	public bool IsChangedScreenSize()
	{
		return false;
	}

	public bool CheckMainBlurDraw()
	{
		return false;
	}

	public void FinishMainBlur()
	{
	}

	public void ForceBlur()
	{
	}

	public void SetEnableBlur(bool isEnable)
	{
	}
}
