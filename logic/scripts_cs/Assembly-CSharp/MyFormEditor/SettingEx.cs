namespace MyFormEditor;

public class SettingEx : SettingBase
{
	public enum ITEM_ID
	{
		BGM = 0,
		SE = 1,
		ROTATION = 2,
		PRIORITY = 3,
		SPEED = 4,
		AUTOSAVE = 5,
		MAX = 6
	}

	public override bool Init()
	{
		return false;
	}

	protected override void PlaySe(Key.ID keyId)
	{
	}
}
