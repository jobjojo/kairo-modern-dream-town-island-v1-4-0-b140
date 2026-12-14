using kairo.unity.surface;
using kairo.unity.ui;
using kairo.unity.util;

namespace MyFormEditor;

public class ButtonEffectManager
{
	internal static ButtonEffectManager instance_;

	public FastVector<ButtonEffect> effects;

	private FastVector<ButtonEffect> effectsBuffer_;

	private ButtonEffectManager()
	{
	}

	public static ButtonEffectManager GetInstance()
	{
		return null;
	}

	public void Add(ButtonEffect effect)
	{
	}

	public void Frame()
	{
	}

	public void Draw(Graphics g)
	{
	}

	public void Clear()
	{
	}

	public void RemoveEffect(ButtonEffect effect)
	{
	}

	public void RemoveEffect(int index)
	{
	}

	public void RemoveSurface(SurfaceBase surface)
	{
	}

	public void RemoveId(int id)
	{
	}

	public void RemoveComponentId(SurfaceBase surface, int componentId)
	{
	}

	public void RemoveComponentKey(SurfaceBase surface, long componentKey)
	{
	}

	public ButtonEffect AddEffect(SurfaceBase surface, int id, float x, float y, TouchComponent component)
	{
		return null;
	}

	public ButtonEffect AddEffect(SurfaceBase surface, int id, float x, float y, TouchComponent component, MyEffectArg arg, ButtonEffect.EFFECT_VECTOR effectVectorX = ButtonEffect.EFFECT_VECTOR.BOTH, ButtonEffect.EFFECT_VECTOR effectVectorY = ButtonEffect.EFFECT_VECTOR.BOTH)
	{
		return null;
	}
}
