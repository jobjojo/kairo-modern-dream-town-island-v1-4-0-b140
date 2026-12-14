using kairo.unity.form;

namespace form;

public class FormManager : FormManagerBase
{
	private static FormManager instance_;

	private int lastTopFormId_;

	private int lastTopFormType_;

	public int loopCounter_;

	private int selectKeyWait_;

	public new static FormManager GetInstance()
	{
		return null;
	}

	internal FormManager()
	{
	}

	public override void Resume()
	{
	}

	protected override void PreUpdate()
	{
	}

	protected override void Updated()
	{
	}

	protected override void PreDraw()
	{
	}

	protected override void Drawn()
	{
	}

	protected override bool DoTerminationDialog()
	{
		return false;
	}
}
