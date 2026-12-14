using java.io;
using kairo.unity.util;

namespace MyFormEditor;

public class Rect : ISerializable
{
	public int x;

	public int y;

	public int width;

	public int height;

	public int GetX()
	{
		return 0;
	}

	public int GetY()
	{
		return 0;
	}

	public int GetWidth()
	{
		return 0;
	}

	public int GetHeight()
	{
		return 0;
	}

	public Rect()
	{
	}

	public Rect(Rect rect)
	{
	}

	public Rect(int x, int y, int width, int height)
	{
	}

	public Rect(float x, float y, int width, int height)
	{
	}

	public bool IsHit(int x, int y)
	{
		return false;
	}

	public bool Contains(int x, int y)
	{
		return false;
	}

	public Rect ToUpLeftAnchor()
	{
		return null;
	}

	public Rect ToDownRightAnchor()
	{
		return null;
	}

	public void Serialize(OutputStream stream)
	{
	}

	public void Deserialize(InputStream stream)
	{
	}
}
