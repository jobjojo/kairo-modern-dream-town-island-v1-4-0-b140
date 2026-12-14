namespace MyFormEditor;

public class FormEditorCameraStateData
{
	public FormEditorCamera.STATE StateId { get; private set; }

	public int EndX { get; private set; }

	public int EndY { get; private set; }

	public FormEditorCameraStateData(FormEditorCamera.STATE state, int endX = 0, int endY = 0)
	{
	}
}
