using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class UIButtonsManager : MonoBehaviour
{
	[SerializeField]
	private Button[] _additional;

	[SerializeField]
	private Button _pose;

	[Inject]
	private SexAnimationVisualizer _visualizer;

	[Inject]
	private ClothesButtons _clothesButtons;

	public SexAnimationVisualizer Visualizer => _visualizer;

	public ClothesButtons ClothesButtons => _clothesButtons;

	public void EnablePose()
	{
		_pose.interactable = true;
	}

	public void DisableAll()
	{
		Visualizer.DisableAll();
		ClothesButtons.DisableAll();
		Button[] additional = _additional;
		for (int i = 0; i < additional.Length; i++)
		{
			additional[i].interactable = false;
		}
	}

	public void AllToPrevious()
	{
		Visualizer.AllToPrevious();
		ClothesButtons.AllToPrevious();
		Button[] additional = _additional;
		for (int i = 0; i < additional.Length; i++)
		{
			additional[i].interactable = true;
		}
	}
}
