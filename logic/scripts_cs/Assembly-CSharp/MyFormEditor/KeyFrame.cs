using System.Collections.Generic;
using UnityEngine;

namespace MyFormEditor;

public class KeyFrame
{
	private int startFrameId_;

	private int frameNum_;

	private bool isVisible_;

	private int x_;

	private int y_;

	private int width_;

	private int height_;

	private int alpha_;

	private bool isTween_;

	private bool isConstSpeed_;

	private int rotateRate_;

	private bool isRotReverse_;

	private bool isAutoAnimation_;

	private int sebFrame_;

	private int scale_;

	private string text_;

	private List<Vector2> listPosPlusByLayers_;

	private SoftLabel.SOFT[] softLabel_;

	private int flipMode_;

	private int imageId_;

	private int sebId_;

	private bool isTouchEnable_;

	private bool isEnableVariable_;

	private int imageU_;

	private int imageV_;

	private bool isEnableAmplitude_;

	private bool isCloseFormOnInput_;

	public bool IsTouchEnable => false;

	public bool IsEnableVariable => false;

	public int ImageU => 0;

	public int ImageV => 0;

	public bool IsEnableAmplitude => false;

	public bool IsCloseFormOnInput => false;

	public int startFrameId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool isVisible => false;

	public int x
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int y
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int width
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int height
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public bool isTween => false;

	public int alpha => 0;

	public int frameNum => 0;

	public bool isConstSpeed => false;

	public int rotateRate => 0;

	public bool isRotReverse => false;

	public bool isAutoAnimation => false;

	public int sebFrame => 0;

	public string Text => null;

	public int ImageId => 0;

	public List<Vector2> ListPosPlusByLayers => null;

	public int FlipMode => 0;

	public int SebId
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int Scale => 0;

	public SoftLabel.SOFT[] SoftLabel
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public int Red { get; private set; }

	public int Green { get; private set; }

	public int Blue { get; private set; }

	public KeyFrame(int frameId, int frameNum, bool isTween, int x, int y, int width, int height, bool isVisible, int alpha, bool isConstSpeed = false, int rotateRate = -1, bool isRotReverse = false, bool isAutoAnimation = false, int sebFrame = 0, int scale = 100, string text = "", List<Vector2> listPosPlusByLayers = null, SoftLabel.SOFT[] softLabel = null, int imageId = -1, int flipMode = 0, int sebId = -1, bool isTouchEnable = false, int red = 0, int green = 0, int blue = 0, bool isEnableVariable = true, int imageU = -1, int imageV = -1, bool isEnableAmplitude = true, bool isCloseFormOnInput = false)
	{
	}
}
