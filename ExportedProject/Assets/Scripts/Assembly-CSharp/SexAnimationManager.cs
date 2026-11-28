using System.Collections;
using Assets.Scripts.Utility;
using UnityEngine;
using Zenject;

public class SexAnimationManager : MonoBehaviour
{
	[SerializeField]
	private PoseType _poseType;

	[SerializeField]
	private GameObject _guy;

	[SerializeField]
	private Animator _guyAnimator;

	[Inject]
	private FocusHandler _focusHandler;

	[Inject]
	private UIButtonsManager _ui;

	private int _currentPose;

	private bool _canSelect;

	private SexAnimationVisualizer _visualizer;

	private Pose _noPose;

	private Pose _afterCum;

	private Animator _girlAnimator => _focusHandler.CurrentGirl.Animator;

	private ClothesManager _clothesManager => _focusHandler.CurrentGirl.ClothesManager;

	public PoseType PoseType => _poseType;

	public int CurrentAnimation { get; private set; }

	public bool IsExtra { get; private set; }

	private void Start()
	{
		_visualizer = GetComponent<SexAnimationVisualizer>();
		EventManager.AddListener<InteractedWithGirl, Girl>(OnInteraction);
		EventManager.AddListener<StoppedGirlInteraction, Girl>((Girl _) =>
		{
			OnInteractionStopped();
		});
		EventManager.AddListener<ClothingAdvanced, ClothesType, int>(OnClothingAdvanced);
		EventManager.AddListener<PoseChanged, PoseType>(OnPoseChanged);
		_noPose = new Pose
		{
			Name = null
		};
		_afterCum = new Pose
		{
			Name = "AfterCum"
		};
	}

	private void OnInteraction(Girl walkingGirl)
	{
		_poseType = walkingGirl.DefaultPose;
		BeginSex();
	}

	private void OnPoseChanged(PoseType poseType)
	{
		_poseType = poseType;
		_visualizer.DeleteButtons();
		BeginSex();
		SelectNoAnimation();
	}

	private void OnClothingAdvanced(ClothesType type, int stage)
	{
		ToggleAnimationsBasedOnClothing();
	}

	private void ToggleAnimationsBasedOnClothing()
	{
		for (int i = 0; i < _poseType.Poses.Length; i++)
		{
			if (EnableSexAnim(i, _poseType.Poses))
			{
				_visualizer.EnableButton(i);
			}
			else
			{
				_visualizer.DisableButton(i);
			}
		}
		if (_poseType.Extra == null)
		{
			return;
		}
		for (int j = 0; j < _poseType.Extra.Length; j++)
		{
			if (EnableSexAnim(j, _poseType.Extra))
			{
				_visualizer.EnableExtraButton(j);
			}
			else
			{
				_visualizer.DisableExtraButton(j);
			}
		}
	}

	private bool EnableSexAnim(int index, Pose[] poses)
	{
		ClothesStage[] array = poses[index].Stages;
		ClothesStage[] overrides = GetOverrides(_focusHandler.CurrentGirl, _poseType.Name, index);
		if (overrides != null)
		{
			array = overrides;
		}
		ClothesStage[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			ClothesStage clothesStage = array2[i];
			ClothPiece[] clothPieces = _clothesManager.ClothPieces;
			foreach (ClothPiece clothPiece in clothPieces)
			{
				bool flag = clothPiece.Type == ClothesType.Accessory && clothPiece.AccessoryName == clothesStage.AccessoryName;
				if (((clothPiece.Type == clothesStage.Type && clothPiece.Type != ClothesType.Accessory) | flag) && clothPiece.CurrentStage < clothesStage.Stage)
				{
					return false;
				}
			}
		}
		return true;
	}

	private ClothesStage[] GetOverrides(Girl walkingGirl, string poseTypeName, int index)
	{
		PoseType[] overrides = walkingGirl.Overrides;
		foreach (PoseType poseType in overrides)
		{
			if (poseType.Name == poseTypeName)
			{
				return poseType.Poses[index].Stages;
			}
		}
		return null;
	}

	private void OnInteractionStopped()
	{
		_visualizer.DeleteButtons();
		_guy.SetActive(value: false);
		_girlAnimator.SetLayerWeight(1, 0f);
	}

	public void BeginSex()
	{
		_visualizer.GenerateButtons(_poseType);
		AddListeners();
		ToggleAnimationsBasedOnClothing();
		_focusHandler.CurrentGirl.ClothesManager.HandleObstruction();
	}

	private void AddListeners()
	{
		for (int i = 0; i < _poseType.Poses.Length; i++)
		{
			int index = i;
			_visualizer.Buttons[i].onClick.AddListener(() =>
			{
				SelectAnimation(index);
			});
		}
		if (_visualizer.Extra == null)
		{
			return;
		}
		for (int num = 0; num < _visualizer.Extra.Length; num++)
		{
			int index2 = num;
			_visualizer.Extra[num].onClick.AddListener(() =>
			{
				SelectExtraAnimation(index2);
			});
		}
	}

	public void SelectNoAnimation()
	{
		CurrentAnimation = -1;
		_guy.SetActive(value: false);
		if (_poseType.HasInitial)
		{
			_girlAnimator.SetLayerWeight(1, 1f);
			_girlAnimator.Play(_poseType.Initial, 1);
		}
		else
		{
			_girlAnimator.SetLayerWeight(1, 0f);
			_girlAnimator.Play("Idle", 1);
		}
		for (int i = 0; i < _clothesManager.ClothPieces.Length; i++)
		{
			_ui.ClothesButtons.EnableButton(i);
		}
		EventManager.Trigger<SelectedAnimation, Pose>(_noPose);
	}

	public void SelectAnimation(int index)
	{
		CurrentAnimation = index;
		IsExtra = false;
		_ = _currentPose;
		_currentPose = index;
		ToggleClothingBasedOnAnimation(index);
		_guy.SetActive(value: true);
		_guy.transform.position = _girlAnimator.transform.position;
		_guy.transform.rotation = _girlAnimator.transform.rotation;
		_girlAnimator.SetLayerWeight(1, 1f);
		Pose firstArg = _poseType.Poses[index];
		_girlAnimator.Play(firstArg.Name, 1);
		_guyAnimator.Play(firstArg.Name, 0);
		if (firstArg.AnimType == AnimType.Coom || firstArg.AnimType == AnimType.Insert)
		{
			_ui.DisableAll();
			StartCoroutine(DelayedEnableAll());
		}
		if (firstArg.AnimType == AnimType.Coom)
		{
			_focusHandler.CurrentGirl.GirlReactions.CoomedIn = true;
		}
		if (firstArg.AnimType == AnimType.Insert)
		{
			StartCoroutine(DelayedAnimChange(_poseType.Poses[index + 1]));
		}
		EventManager.Trigger<SelectedAnimation, Pose>(firstArg);
	}

	public void SelectExtraAnimation(int index)
	{
		CurrentAnimation = index;
		IsExtra = true;
		_ = _currentPose;
		_currentPose = index;
		ToggleClothingBasedOnExtraAnimation(index);
		_guy.SetActive(value: false);
		_girlAnimator.SetLayerWeight(1, 1f);
		Pose firstArg = _poseType.Extra[index];
		_girlAnimator.Play(firstArg.Name, 1);
		if (firstArg.AnimType == AnimType.Coom || firstArg.AnimType == AnimType.Insert)
		{
			_ui.DisableAll();
			StartCoroutine(DelayedEnableAll());
		}
		if (firstArg.AnimType == AnimType.Coom)
		{
			_focusHandler.CurrentGirl.GirlReactions.CoomedIn = true;
		}
		if (firstArg.AnimType == AnimType.Insert)
		{
			StartCoroutine(DelayedAnimChange(_poseType.Extra[index + 1]));
		}
		EventManager.Trigger<SelectedAnimation, Pose>(firstArg);
	}

	private IEnumerator DelayedAnimChange(Pose to)
	{
		yield return new WaitForEndOfFrame();
		yield return new WaitForSeconds(_girlAnimator.GetCurrentAnimatorStateInfo(1).length);
		EventManager.Trigger<SelectedAnimation, Pose>(to);
		Debug.Log(to);
	}

	private IEnumerator DelayedEnableAll()
	{
		yield return new WaitForSeconds(0.2f);
		yield return new WaitForSeconds(_girlAnimator.GetCurrentAnimatorStateInfo(1).length);
		_ui.AllToPrevious();
	}

	private void ToggleClothingBasedOnAnimation(int index)
	{
		for (int i = 0; i < _clothesManager.ClothPieces.Length; i++)
		{
			ClothPiece piece = _clothesManager.ClothPieces[i];
			ClothesStage[] poseStages = _poseType.Poses[index].Stages;
			ClothesStage[] overrides = GetOverrides(_focusHandler.CurrentGirl, _poseType.Name, index);
			if (overrides != null)
			{
				poseStages = overrides;
			}
			if (EnableClothing(poseStages, piece, i))
			{
				_ui.ClothesButtons.EnableButton(i);
			}
			else
			{
				_ui.ClothesButtons.DisableButton(i);
			}
		}
	}

	private void ToggleClothingBasedOnExtraAnimation(int index)
	{
		for (int i = 0; i < _clothesManager.ClothPieces.Length; i++)
		{
			ClothPiece piece = _clothesManager.ClothPieces[i];
			ClothesStage[] stages = _poseType.Extra[index].Stages;
			if (EnableClothing(stages, piece, i))
			{
				_ui.ClothesButtons.EnableButton(i);
			}
			else
			{
				_ui.ClothesButtons.DisableButton(i);
			}
		}
	}

	private bool EnableClothing(ClothesStage[] poseStages, ClothPiece piece, int i)
	{
		for (int j = 0; j < poseStages.Length; j++)
		{
			ClothesStage clothesStage = poseStages[j];
			if (piece.Type == clothesStage.Type && piece.CurrentStage >= clothesStage.Stage)
			{
				return false;
			}
		}
		return true;
	}
}
