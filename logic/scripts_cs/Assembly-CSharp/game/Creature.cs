using System;
using System.Collections.Generic;
using data;
using kairo.unity.ui;

namespace game;

public class Creature : BaseGame
{
	[NonSerialized]
	public Map map_;

	public int id_;

	public bool view_;

	public bool delete_;

	public int crntX_;

	public int crntY_;

	public int aftrX_;

	public int aftrY_;

	public int dir_;

	public int depth_;

	public int frame_;

	public int wait_;

	public bool walking_;

	public List<int[]> move_;

	public POS crntPos_;

	public int vx_;

	public int vy_;

	public const int WALK_SPEED = 60;

	public const int DIR_FRONT_RIGHT = 0;

	public const int DIR_FRONT_LEFT = 1;

	public const int DIR_BACK_RIGHT = 2;

	public const int DIR_BACK_LEFT = 3;

	public const int DIR_MAX = 4;

	public string fuki_;

	public int fukiFrame_;

	public int fukiColor_;

	public int width_;

	public int height_;

	public int render_;

	public int RENDER_SPEED;

	public virtual void Update()
	{
	}

	public virtual void Draw(Graphics g, float x, float y)
	{
	}

	public void Draw(Graphics g, float x, float y, int sebId, int imgId)
	{
	}

	public bool CheckLot(int x, int y, int distance)
	{
		return false;
	}

	public void Wait(int wait)
	{
	}

	public POS GetCrntPos()
	{
		return null;
	}

	public bool Move(float x, float y, float rapid)
	{
		return false;
	}

	public void Fly(VehicleData vehicleData, float speed = 2.24f)
	{
	}

	public void Walk(float speed = 2.24f)
	{
	}

	public void SetDir(int[] pos)
	{
	}

	public void SetDir(int x, int y)
	{
	}

	public void SetPos(POS pos)
	{
	}

	public void SetCrntPos(POS pos)
	{
	}

	public void SetDepth(MapChipBase chip, int add = 0)
	{
	}

	public bool isCrntOn(int xi, int yi)
	{
		return false;
	}

	public void Hide(bool reset)
	{
	}

	public void View(bool reset)
	{
	}

	public bool isView()
	{
		return false;
	}

	public bool SetGoal(int goalPosX, int goalPosY, bool checkWalkable)
	{
		return false;
	}

	public static MapBase.ROUTE GetMapRoute(MapBase.ROUTE_TYPE routeType, Map map, int startXi, int startYi, int goalXi, int goalYi, bool checkWalkable)
	{
		return default;
	}

	public bool isSpeaking()
	{
		return false;
	}

	public void SetFukidashi(string fuki, int fukiColor = -15972869)
	{
	}

	public void SetFukidashi(FukidashiData.ID fukidashiId, int rate = 100, int frame = 20, int fukiColor = -15972869)
	{
	}

	public void ResetFukidashi()
	{
	}

	public static void DrawFukidashi(Graphics g, string text, float x, float y, int frame, int color)
	{
	}

	public bool isFront()
	{
		return false;
	}

	public bool isBack()
	{
		return false;
	}

	public bool isLeft()
	{
		return false;
	}

	public bool isRight()
	{
		return false;
	}
}
