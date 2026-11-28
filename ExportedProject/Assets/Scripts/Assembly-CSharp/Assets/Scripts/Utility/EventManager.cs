using System;
using System.Collections.Generic;
using UnityEngine.Events;

namespace Assets.Scripts.Utility
{
	public class EventManager
	{
		private static Dictionary<Type, UnityEventBase> _events = new Dictionary<Type, UnityEventBase>
		{
			{
				typeof(ActuallyPaused),
				new ActuallyPaused()
			},
			{
				typeof(ActuallyUnpaused),
				new ActuallyUnpaused()
			},
			{
				typeof(TimePaused),
				new TimePaused()
			},
			{
				typeof(TimeUnpaused),
				new TimeUnpaused()
			},
			{
				typeof(InteractedWithGirl),
				new InteractedWithGirl()
			},
			{
				typeof(StoppedGirlInteraction),
				new StoppedGirlInteraction()
			},
			{
				typeof(ClothingAdvanced),
				new ClothingAdvanced()
			},
			{
				typeof(PoseChanged),
				new PoseChanged()
			},
			{
				typeof(SelectedAnimation),
				new SelectedAnimation()
			},
			{
				typeof(ButtonPressed),
				new ButtonPressed()
			},
			{
				typeof(ChangedHeldItem),
				new ChangedHeldItem()
			},
			{
				typeof(PickedUp),
				new PickedUp()
			},
			{
				typeof(ShowHint),
				new ShowHint()
			}
		};

		private static TEventType GetEvent<TEventType>() where TEventType : UnityEventBase
		{
			return (TEventType)_events[typeof(TEventType)];
		}

		public static void AddListener<TEventType>(UnityAction listener) where TEventType : UnityEvent
		{
			GetEvent<TEventType>().AddListener(listener);
		}

		public static void AddListener<TEventType, TFirstArg>(UnityAction<TFirstArg> listener) where TEventType : UnityEvent<TFirstArg>
		{
			GetEvent<TEventType>().AddListener(listener);
		}

		public static void AddListener<TEventType, TFirstArg, TSecondArg>(UnityAction<TFirstArg, TSecondArg> listener) where TEventType : UnityEvent<TFirstArg, TSecondArg>
		{
			GetEvent<TEventType>().AddListener(listener);
		}

		public static void RemoveListener<TEventType>(UnityAction listener) where TEventType : UnityEvent
		{
			GetEvent<TEventType>().RemoveListener(listener);
		}

		public static void RemoveListener<TEventType, TFirstArg>(UnityAction<TFirstArg> listener) where TEventType : UnityEvent<TFirstArg>
		{
			GetEvent<TEventType>().RemoveListener(listener);
		}

		public static void Trigger<TEventType>() where TEventType : UnityEvent
		{
			GetEvent<TEventType>().Invoke();
		}

		public static void Trigger<TEventType, TFirstArg>(TFirstArg firstArg) where TEventType : UnityEvent<TFirstArg>
		{
			GetEvent<TEventType>().Invoke(firstArg);
		}

		public static void Trigger<TEventType, TFirstArg, TSecondArg>(TFirstArg firstArg, TSecondArg secondArg) where TEventType : UnityEvent<TFirstArg, TSecondArg>
		{
			GetEvent<TEventType>().Invoke(firstArg, secondArg);
		}
	}
}
