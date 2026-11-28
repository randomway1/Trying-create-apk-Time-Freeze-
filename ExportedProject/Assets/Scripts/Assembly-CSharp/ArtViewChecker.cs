using System.Collections.Generic;
using Assets.Scripts.Utility;
using UnityEngine;
using Zenject;

public class ArtViewChecker : MonoBehaviour
{
	[SerializeField]
	private Camera _worldCamera;

	[SerializeField]
	private Raycaster _raycaster;

	[SerializeField]
	private ArtworksDB _artworksDB;

	[SerializeField]
	private GameObject _gotView;

	[SerializeField]
	private SexAnimationManager _sexAnimationManager;

	[Inject]
	private GirlProvider _girlProvider;

	[Inject]
	private FocusHandler _focusHandler;

	[Inject]
	private PlayerInfo _playerInfo;

	private Girl _current;

	public int CurrentView;

	public Sprite Sprite;

	private bool _focused;

	private Girl _currentGirl;

	private List<WorldArtView> _views => _artworksDB.Views;

	private void Start()
	{
		_raycaster.NewInteractable.AddListener(OnNewGirl);
		EventManager.AddListener<InteractedWithGirl, Girl>(OnGirlInteracted);
		EventManager.AddListener<StoppedGirlInteraction, Girl>(OnGirlInteractionEnd);
	}

	private void Update()
	{
		if (!_focused || _currentGirl == null)
		{
			return;
		}
		foreach (WorldArtView view in _views)
		{
			if (view.Focused && view.Location == _playerInfo.Location && !(_sexAnimationManager.PoseType.Name != view.Pose) && _sexAnimationManager.CurrentAnimation == view.SexAnimation && _sexAnimationManager.IsExtra == view.IsExtra && CorrectClothes(_currentGirl, view))
			{
				GotView(view);
				return;
			}
		}
		NoView();
	}

	private void OnGirlInteracted(Girl girl)
	{
		_focused = true;
		foreach (WorldArtView view in _views)
		{
			if (view.Focused && girl.GirlType == view.GirlType)
			{
				_currentGirl = girl;
				break;
			}
		}
	}

	private void OnGirlInteractionEnd(Girl girl)
	{
		_focused = false;
		_currentGirl = null;
	}

	private void OnNewGirl(Interactable arg0)
	{
		if (!(arg0 is GirlInteractable))
		{
			NoView();
			return;
		}
		Girl component = arg0.GetComponent<Girl>();
		if (component.GirlType == GirlType.None)
		{
			Debug.LogError($"Girl {component} with no type!");
		}
		if (!_focusHandler.Focused)
		{
			foreach (WorldArtView view in _views)
			{
				if (!view.Focused && view.Location == _playerInfo.Location && component.GirlType == view.GirlType && view.CoomedIn == component.GirlReactions.CoomedIn && !(view.State != component.StateMachine.CurrentState.Name) && CorrectClothes(component, view))
				{
					GotView(view);
					return;
				}
			}
		}
		NoView();
	}

	private bool CorrectClothes(Girl girl, WorldArtView view)
	{
		bool flag = true;
		ArtViewClothesState[] wearedClothes = view.WearedClothes;
		foreach (ArtViewClothesState artViewClothesState in wearedClothes)
		{
			ClothPiece[] clothPieces = girl.ClothesManager.ClothPieces;
			foreach (ClothPiece clothPiece in clothPieces)
			{
				if (clothPiece.Type == artViewClothesState.Type)
				{
					flag = false;
					if (clothPiece.Type == ClothesType.Accessory && clothPiece.AccessoryName != artViewClothesState.AccessoryName)
					{
						return false;
					}
					if (clothPiece.CurrentStage != artViewClothesState.Stage)
					{
						return false;
					}
				}
			}
			if (flag)
			{
				return false;
			}
		}
		return true;
	}

	private void NoView()
	{
		_gotView.SetActive(value: false);
		Sprite = null;
		CurrentView = -1;
	}

	private void GotView(WorldArtView view)
	{
		_gotView.SetActive(value: true);
		Sprite = view.Sprite;
		CurrentView = _artworksDB.Views.IndexOf(view);
		Debug.Log(CurrentView);
	}

	public WorldArtView GetCurrentView()
	{
		if (CurrentView == -1)
		{
			return null;
		}
		return _artworksDB.Views[CurrentView];
	}
}
