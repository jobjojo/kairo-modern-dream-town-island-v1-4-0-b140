using System.Collections.Generic;
using MyFormEditor;
using data;
using game;
using kairo.unity.graphics;
using kairo.unity.ui;
using surface;

namespace form;

public class SubFormMarathonExecutedSub : SubFormMarathonExecuted
{
	private enum SCENE
	{
		NONE = -1,
		READY = 0,
		GO = 1,
		START = 2,
		FINISH = 3,
		RESULT = 4
	}

	public class Player
	{
		public enum TYPE
		{
			CITIZEN = 0,
			RIVAL = 1
		}

		public enum AURA
		{
			NONE = -1,
			KISHI_KAISEI = 0
		}

		public TYPE type_;

		public Citizen citizen_;

		public float x_;

		public float y_;

		public MotionData motionData_;

		public int frame_;

		public int dir_;

		public float speed_;

		public const int SPEED_MIN = 4;

		public float stamina_;

		public float staminaMax_;

		public bool isSweating_;

		public bool isGoal_;

		public bool isRetired_;

		public int addGoal_;

		public float progress_;

		public static int[] AURA_RATE;

		public AURA aura_;

		public List<AURA> bkAura_;

		public int auraTime_;

		public int auraAddSpeed_;

		public int rank_;

		public void Init(TYPE type, Citizen citizen, int x, int y, int stamina, float speed)
		{
		}

		public void Update()
		{
		}

		public float GetSpeed()
		{
			return 0f;
		}

		public void InitMotion(MotionData.ID motionDataId)
		{
		}

		public void ResetAura()
		{
		}

		public bool CheckAura(AURA aura)
		{
			return false;
		}

		public void InitAura(AURA aura)
		{
		}

		public bool HasAura()
		{
			return false;
		}

		public bool HasAura(AURA aura)
		{
			return false;
		}

		public void Retire()
		{
		}
	}

	private Contest contest_;

	private Citizen citizen_;

	private Offscreen offGameScreen_;

	private const int VIEW_X = 0;

	private const int VIEW_Y = 0;

	private static int VIEW_W;

	private static int VIEW_H;

	private float camX_;

	private float camY_;

	private bool isCamMove_;

	private static int[] SCENE_WAIT;

	private SCENE scene_;

	private int sceneWait_;

	private bool viewText_;

	private int textX_;

	private string text_;

	private int startX_;

	private int goalX_;

	private float deadX_;

	private int BG_W;

	private int BG_H;

	private List<Player> playerList_;

	private const int PLAYER_MAX = 3;

	private int staminaInterval_;

	private const int GAUGE_W = 180;

	private const int GAUGE_H = 4;

	private float progress_;

	private int rank_;

	public int frame_;

	public SubFormMarathonExecutedSub(Contest contest, Citizen citizen)
	{
	}

	private int GetParamMax()
	{
		return 0;
	}

	private Player CreatePlayer(Player.TYPE type, Citizen citizen, int y)
	{
		return null;
	}

	public Player GetTopPlayer()
	{
		return null;
	}

	public float GetHighSpeed()
	{
		return 0f;
	}

	public float defaultSpeed()
	{
		return 0f;
	}

	public int GetDistance()
	{
		return 0;
	}

	public void GameScreenLayout(out int width, out int height, out Image.Format format, out Image.Filter filterMode)
	{
		width = default;
		height = default;
		format = default;
		filterMode = default;
	}

	public bool StaticRender(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public bool RenderGameScreen(Graphics g, Offscreen offscreen)
	{
		return false;
	}

	public new int GetGameWidth()
	{
		return 0;
	}

	public new int GetGameHeight()
	{
		return 0;
	}

	public override bool Init()
	{
		return false;
	}

	protected override void OnStart()
	{
	}

	private void ChangeScene(SCENE scene)
	{
	}

	public override bool Update()
	{
		return false;
	}

	public override bool Finish()
	{
		return false;
	}

	public override void Draw(Graphics g)
	{
	}

	protected override void OnDrawBox(OnDrawData arg)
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

	public override bool OnTouch(CUSTOM_KEY_ID keyId)
	{
		return false;
	}

	public override bool OnTouch(Key.ID keyId)
	{
		return false;
	}

	protected override void OnPress(Key.ID keyId)
	{
	}

	protected override void OnPress(CUSTOM_KEY_ID keyId)
	{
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

	public override bool OnNextFocus(List<KeyFocusRect> listRect, KeyFocusRect currentRect, Key.ID keyId, out KeyFocusRect nextRect)
	{
		nextRect = null;
		return false;
	}
}
