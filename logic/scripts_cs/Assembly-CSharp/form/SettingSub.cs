using MyFormEditor;
using kairo.unity.ui;

namespace form;

public class SettingSub : SettingEx
{
	protected override void OnChangedValue(ITEM_ID itemId, int value)
	{
	}

	protected override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	private void SwitchSpeed(int value)
	{
	}

	private void SetBGMVolume(int value)
	{
	}

	private void SetSEVolume(int value)
	{
	}

	private void ChangeRotate(int value)
	{
	}

	private void SetAutoSave(int value)
	{
	}

	public override void Draw(Graphics g)
	{
	}
}
