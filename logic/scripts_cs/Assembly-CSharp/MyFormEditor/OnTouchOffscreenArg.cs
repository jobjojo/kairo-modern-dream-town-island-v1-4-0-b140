using UnityEngine;

namespace MyFormEditor;

public class OnTouchOffscreenArg
{
	public Vector2 TouchPos { get; private set; }

	public int RefId { get; private set; }

	public OnTouchOffscreenArg(Vector2 touchPos, int refId)
	{
	}
}
