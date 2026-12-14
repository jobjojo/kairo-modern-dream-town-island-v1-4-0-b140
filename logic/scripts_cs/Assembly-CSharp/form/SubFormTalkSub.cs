using MyFormEditor;
using data;
using game;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormTalkSub : SubFormTalk
{
	public delegate void callback();

	private callback callback_;

	private string[] talkTextList_;

	private int talkTextId_;

	private string[] args_;

	private int jingleId_;

	private Citizen citizen_;

	private TownRevitalization townRevitalization_;

	public SubFormTalkSub(CitizenData citizenData, CitizenData.AGE age, string name, string text, bool isNotFound)
	{
	}

	public SubFormTalkSub(Citizen citizen, string text, bool isNotFound)
	{
	}

	public SubFormTalkSub(string text)
	{
	}

	public SubFormTalkSub(string[] texts)
	{
	}

	public SubFormTalkSub(int talkDataId, string arg = "", callback callback = null, Citizen citizen = null)
	{
	}

	private void InitTalkCitizen(CitizenData citizenData, CitizenData.AGE age, string name, bool isNotFound)
	{
	}

	private void InitTalkCharacter(CharacterData.ID characterId, bool viewIntro = false, int charaSebId = -1)
	{
	}

	private string[] GetTalkTextList(string[] textList)
	{
		return null;
	}

	private void InitTalkText()
	{
	}

	public override bool Init()
	{
		return false;
	}

	public override bool Update()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	protected override void OnDrawHuman(OnDrawData arg)
	{
	}

	protected override bool OnSelectedScrollList(int id)
	{
		return false;
	}

	protected override void OnChangeSelectScrollList(int id)
	{
	}

	protected override void OnChangedPage(int page)
	{
	}

	protected override bool OnClick(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	protected override bool OnClick(Key.ID keyId)
	{
		return false;
	}

	private void ClickEvent()
	{
	}

	public override bool OnTouch(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	public override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	protected override void OnFinish()
	{
	}

	protected override void OnTimeLineEvent(TimeLineEventId eventId)
	{
	}

	protected override void OnCreateScrollList(ScrollList scrollList, int scrollListId)
	{
	}

	public override void OnChangedKeyFocus(KeyFocusRect keyFocusRect)
	{
	}
}
