using form;
using form.Script;

namespace MyFormEditor;

public class Script
{
	public ScriptData.TYPE_ID ScriptTypeId { get; private set; }

	public float PosX { get; set; }

	public float PosY { get; set; }

	public string Text { get; private set; }

	public ScriptEx.HorizontalAlignment HorizontalAlignment { get; private set; }

	public ScriptEx.VerticalAlignment VerticalAlignment { get; private set; }

	public bool IsVisible { get; private set; }

	public bool IsFlipX { get; private set; }

	public Script(ScriptData.TYPE_ID scriptTypeId, ScriptEx.HorizontalAlignment horizontalAlignment, ScriptEx.VerticalAlignment verticalAlignment, float posX, float posY, string text, bool isVisible = true, bool isFlipX = false)
	{
	}
}
