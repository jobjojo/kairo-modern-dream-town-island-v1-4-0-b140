namespace MyFormEditor;

public class Particle
{
	private int passageFrame_;

	private int startX_;

	private int startY_;

	private int startPlusX_;

	private int startPlusY_;

	private int endX_;

	private int endY_;

	private float radian_;

	private int maxFrame_;

	private int maxScale_;

	private float maxAlpha_;

	private int childId_;

	private int maxRotate_;

	private int randomForImageId_;

	public int PassageFrame => 0;

	public int StartX => 0;

	public int StartY => 0;

	public int StartPlusX => 0;

	public int StartPlusY => 0;

	public int EndX => 0;

	public int EndY => 0;

	public float Radian => 0f;

	public int Scale => 0;

	public float Alpha => 0f;

	public int ChildId => 0;

	public int Rotate => 0;

	public int RandomForImageId => 0;

	public int Id { get; private set; }

	public bool IsMoveReverse { get; private set; }

	public float GetAlpha(float startAlpha)
	{
		return 0f;
	}

	public Particle(int startX, int startY, float radian, int maxFrame, int maxRotate, int maxScale, int maxAlpha, int childId, int endX = 0, int endY = 0, int id = -1, bool isRandomReverse = false)
	{
	}

	public void SetStartPos(int startX, int startY)
	{
	}

	public void SetStartPos(int startX, int startY, int plusX, int plusY)
	{
	}

	public void Update()
	{
	}
}
