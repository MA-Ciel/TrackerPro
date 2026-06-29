using UnityEngine;

namespace TrackerPro.Unity;

public interface IHierachicalAnnotation
{
	IHierachicalAnnotation root { get; }

	Transform transform { get; }

	RectTransform GetAnnotationLayer();

	Rect GetScreenRect();
}
