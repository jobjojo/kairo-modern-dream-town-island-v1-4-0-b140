using System;
using System.Collections.Generic;
using kairo.unity.ui;

namespace MyFormEditor;

public class MenuButton
{
	public enum OPTION_ID
	{
		NORMAL = 0,
		SITE = 1
	}

	private MenuBase menuBase_;

	private Image imgIcon_;

	private Image imgIconSelect_;

	private MyTextLayout text_;

	public string DispText { get; set; }

	public List<MenuButton> ListChildren { get; set; }

	public MenuEx.BUTTON_ID ButtonId { get; private set; }

	public bool IsVisible { get; set; }

	public bool IsShowNew { get; set; }

	public bool IsEnable { get; set; }

	public int Num { get; set; }

	public int PlusX { get; set; }

	public OPTION_ID OptionId { get; set; }

	public MenuButton(MenuBase menuBase, MenuEx.BUTTON_ID buttonId, string dispText, Image imgIcon, Image imgIconSelect = null, OPTION_ID optionId = OPTION_ID.NORMAL, int lineSpce = 0)
	{
	}

	public void Init(MenuBase menuBase, MenuEx.BUTTON_ID buttonId, string dispText, Image imgIcon, Image imgIconSelect = null, OPTION_ID optionId = OPTION_ID.NORMAL, int lineSpace = 0)
	{
	}

	public void SetFontColor(int color)
	{
	}

	public List<MenuButton> Draw(Graphics g, MenuBase menuBase, int x, int y, int id, int[] selectingMenuButtonId, Image img, float mouseX, float mouseY, ref MenuEx.BUTTON_ID buttonId, bool isMostTop, bool isMostBottom, int level)
	{
		return null;
	}

	public void SaveOrLoad(IDisposable stream)
	{
	}
}
