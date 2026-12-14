using MyFormEditor;
using game;
using kairo.unity.ui;

namespace form;

public class MenuSub : MenuEx
{
	private Menu.TYPE GetMenuType(BUTTON_ID buttonId)
	{
		return Menu.TYPE.SAVE;
	}

	private BUTTON_ID GetButtonId(Menu.TYPE menuType)
	{
		return BUTTON_ID.NONE;
	}

	protected override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	protected override bool OnSelected(BUTTON_ID buttonId)
	{
		return false;
	}

	public override void OnDrawButton(Graphics g, BUTTON_ID buttonId, int x, int y)
	{
	}

	public override void Draw(Graphics g)
	{
	}
}
