using System;
using java.lang;
using kairo.unity.ui;

namespace form;

public class BootForm : MyFormBase, JRunnable
{
	private const int WAIT = 4;

	private int frame_;

	private int bowWait_;

	private int loadMax_;

	private int loadCnt_;

	private byte[] regist_;

	private string error_;

	private JThread th_;

	private Exception e_;

	private long oldUpdateTime_;

	private SubFormBootSub bootSub_;

	private const int STATE_BOOT = 0;

	private const int STATE_LOAD = 1;

	private const int STATE_REGIST = 2;

	private const int STATE_ERROR = 3;

	private const int STATE_FINISH = 4;

	private int state_;

	private static readonly int[][] softLabels_;

	public override string ToString()
	{
		return null;
	}

	public BootForm()
		: base(0)
	{
	}

	public override bool Init()
	{
		return false;
	}

	private void Init2()
	{
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	public override bool Resume()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	private void ChangeState(int state)
	{
	}

	private void InitApp()
	{
	}

	private void UpdateRecordStore()
	{
	}

	public void Run()
	{
	}

	public void Load()
	{
	}

	public override int GetHashCode()
	{
		return 0;
	}
}
