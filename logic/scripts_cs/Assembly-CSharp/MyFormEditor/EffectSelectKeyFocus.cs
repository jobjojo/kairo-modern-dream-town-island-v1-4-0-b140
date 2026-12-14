using main;

namespace MyFormEditor;

public class EffectSelectKeyFocus : EffectSelect
{
	public EffectSelectKeyFocus(Res.RESFORMEDITOR_IMG imgId, bool isUseAnim, int maxSize = 6)
		: base(Res.RESFORMEDITOR_IMG.ARW_BASE, isUseAnim: false, 0)
	{
	}

	public void SetPos(float leftX, float topY, int _width, int _height)
	{
	}

	public override void Update(bool isTopForm)
	{
	}
}
