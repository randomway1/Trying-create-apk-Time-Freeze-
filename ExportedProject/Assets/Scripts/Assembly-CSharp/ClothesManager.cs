using System.Collections.Generic;
using Assets.Scripts.Utility;
using UnityEngine;

public class ClothesManager : MonoBehaviour
{
	[SerializeField]
	private ClothPiece[] _clothPieces;

	[SerializeField]
	private Obstruction[] _obstructions;

	private Animator _animator;

	private ClothesType[] _applied = new ClothesType[4];

	[SerializeField]
	private Renderer _renderer;

	private Dictionary<int, Stage> _accessoryHashes;

	private Texture2D _clear;

	public ClothPiece[] ClothPieces => _clothPieces;

	private void Start()
	{
		_animator = GetComponent<Girl>().Animator;
		_clear = new Texture2D(1, 1);
		_clear.SetPixel(0, 0, Color.clear);
		_clear.Apply();
		SetAccHashes();
		SetNoAccessories();
		ClothPiece[] clothPieces = _clothPieces;
		for (int i = 0; i < clothPieces.Length; i++)
		{
			Stage[] stages = clothPieces[i].Stages;
			foreach (Stage stage in stages)
			{
				if (stage.StageType == StageType.Texture)
				{
					ActivateStage(stage);
					break;
				}
			}
		}
	}

	private void SetNoAccessories()
	{
		foreach (var (nameID, _) in _accessoryHashes)
		{
			_renderer.material.SetTexture(nameID, _clear);
		}
	}

	private void SetAccHashes()
	{
		_accessoryHashes = new Dictionary<int, Stage>
		{
			{
				Shader.PropertyToID("_acc1"),
				null
			},
			{
				Shader.PropertyToID("_acc2"),
				null
			},
			{
				Shader.PropertyToID("_acc3"),
				null
			}
		};
	}

	public void HandleObstruction()
	{
		ClothPiece[] clothPieces = _clothPieces;
		foreach (ClothPiece clothPiece in clothPieces)
		{
			bool flag = true;
			if (clothPiece.TakenOff)
			{
				continue;
			}
			Stage stage = clothPiece.Stages[clothPiece.CurrentStage];
			Obstruction[] obstructions = _obstructions;
			foreach (Obstruction obstruction in obstructions)
			{
				bool flag2 = clothPiece.Type == obstruction.Obstructed;
				if (clothPiece.Type == ClothesType.Accessory)
				{
					flag2 = flag2 && clothPiece == FindAccessory(obstruction.ObstructedAccessoryName);
				}
				if (!flag2)
				{
					continue;
				}
				ClothPiece clothPiece2 = ((obstruction.Obstructing == ClothesType.Accessory) ? FindAccessory(obstruction.ObstructingAccessoryName) : FindByType(obstruction.Obstructing));
				if (clothPiece.CurrentStage == obstruction.ObstructedStage && clothPiece2.CurrentStage == obstruction.ObstructingStage)
				{
					stage.Collider.enabled = false;
					if (stage.GO != null)
					{
						stage.GO.SetActive(value: false);
					}
					flag = false;
				}
			}
			if (!clothPiece.TakenOff & flag)
			{
				stage.Collider.enabled = true;
				if (stage.GO != null)
				{
					stage.GO.SetActive(value: true);
				}
			}
		}
	}

	public void TakeOffFromButton(ClothPiece clothPiece)
	{
		TakeOff(clothPiece);
	}

	private void TakeOff(ClothPiece clothPiece)
	{
		clothPiece.TakenOff = true;
		Stage[] stages = clothPiece.Stages;
		foreach (Stage stage in stages)
		{
			DeactivateStage(stage);
		}
		clothPiece.CurrentStage = 999;
		HandleObstruction();
		EventManager.Trigger<ClothingAdvanced, ClothesType, int>(clothPiece.Type, clothPiece.CurrentStage);
	}

	public void PutOn(ClothPiece clothPiece)
	{
		PutOnQuiet(clothPiece);
		EventManager.Trigger<ClothingAdvanced, ClothesType, int>(clothPiece.Type, clothPiece.CurrentStage);
	}

	public void PutAllOn()
	{
		ClothPiece[] clothPieces = _clothPieces;
		foreach (ClothPiece clothPiece in clothPieces)
		{
			PutOnQuiet(clothPiece);
		}
	}

	private void PutOnQuiet(ClothPiece clothPiece)
	{
		clothPiece.TakenOff = false;
		Stage[] stages = clothPiece.Stages;
		foreach (Stage stage in stages)
		{
			DeactivateStage(stage);
		}
		ActivateStage(clothPiece.Stages[0]);
		clothPiece.CurrentStage = 0;
		HandleObstruction();
	}

	public void ActivateStage(Stage stage)
	{
		if (stage.GO != null)
		{
			stage.Activate(value: true);
		}
		if (stage.StageType == StageType.Trigger)
		{
			_animator.SetBool(stage.Trigger, value: false);
		}
		else if (stage.StageType == StageType.Texture)
		{
			Dictionary<int, Stage> dictionary = new Dictionary<int, Stage>(_accessoryHashes);
			foreach (var (num2, stage3) in _accessoryHashes)
			{
				if (stage3 == null)
				{
					_renderer.material.SetTexture(num2, stage.Texture);
					dictionary[num2] = stage;
					break;
				}
			}
			_accessoryHashes = dictionary;
		}
		if (stage.BlendShape != -1)
		{
			((SkinnedMeshRenderer)_renderer).SetBlendShapeWeight(stage.BlendShape, 1f);
		}
		if (stage.Mask != null)
		{
			ApplyMask(stage.Mask);
		}
	}

	public void DeactivateStage(Stage stage)
	{
		stage.Activate(value: false);
		if (stage.StageType == StageType.Trigger)
		{
			_animator.SetBool(stage.Trigger, value: true);
		}
		else if (stage.StageType == StageType.Texture)
		{
			Dictionary<int, Stage> dictionary = new Dictionary<int, Stage>(_accessoryHashes);
			foreach (var (num2, stage3) in _accessoryHashes)
			{
				if (stage3 == stage)
				{
					_renderer.material.SetTexture(num2, _clear);
					dictionary[num2] = null;
				}
			}
			_accessoryHashes = dictionary;
		}
		if (stage.Mask != null)
		{
			RemoveMask(stage.Mask);
		}
	}

	public void NextStage(ClothesType type)
	{
		ClothPiece clothPiece = FindByType(type);
		NextStage(clothPiece);
	}

	private void NextStage(ClothPiece clothPiece)
	{
		if (clothPiece.CurrentStage < clothPiece.Stages.Length - 1)
		{
			DeactivateStage(clothPiece.Stages[clothPiece.CurrentStage]);
			ActivateStage(clothPiece.Stages[clothPiece.CurrentStage + 1]);
			clothPiece.CurrentStage++;
			HandleObstruction();
			EventManager.Trigger<ClothingAdvanced, ClothesType, int>(clothPiece.Type, clothPiece.CurrentStage);
		}
		else
		{
			TakeOff(clothPiece);
		}
	}

	public void NextStageAccessory(string accessoryName)
	{
		ClothPiece clothPiece = FindAccessory(accessoryName);
		if (clothPiece == null)
		{
			Debug.LogError("No accessory with name " + accessoryName);
		}
		else
		{
			NextStage(clothPiece);
		}
	}

	public ClothPiece FindAccessory(string accessoryName)
	{
		ClothPiece[] clothPieces = _clothPieces;
		foreach (ClothPiece clothPiece in clothPieces)
		{
			if (clothPiece.Type == ClothesType.Accessory && clothPiece.AccessoryName == accessoryName)
			{
				return clothPiece;
			}
		}
		return null;
	}

	public void RemoveMask(Mask mask)
	{
		_renderer.material.SetTexture(Shader.PropertyToID(mask.ShaderName), null);
	}

	public void ApplyMask(Mask mask)
	{
		_renderer.material.SetTexture(Shader.PropertyToID(mask.ShaderName), mask.MaskTex);
	}

	private ClothPiece FindByType(ClothesType type)
	{
		if (type == ClothesType.Accessory)
		{
			Debug.LogError("Shouldn't look up accessories like that!");
		}
		ClothPiece[] clothPieces = ClothPieces;
		foreach (ClothPiece clothPiece in clothPieces)
		{
			if (clothPiece.Type == type)
			{
				return clothPiece;
			}
		}
		Debug.LogError($"No clothing of type {type}!");
		return null;
	}

	public EmbarassmentLevel Embarrased()
	{
		if (FindByType(ClothesType.Pants).TakenOff || FindByType(ClothesType.Shirt).TakenOff)
		{
			return EmbarassmentLevel.MajorClothing;
		}
		ClothPiece[] clothPieces = _clothPieces;
		for (int i = 0; i < clothPieces.Length; i++)
		{
			if (clothPieces[i].CurrentStage > 0)
			{
				return EmbarassmentLevel.WrongState;
			}
		}
		if (FindByType(ClothesType.ShoeL).TakenOff || FindByType(ClothesType.ShoeR).TakenOff)
		{
			return EmbarassmentLevel.Shoes;
		}
		if (!FindByType(ClothesType.Pants).TakenOff && FindByType(ClothesType.Panties).TakenOff)
		{
			return EmbarassmentLevel.OnlyPanties;
		}
		return EmbarassmentLevel.None;
	}
}
