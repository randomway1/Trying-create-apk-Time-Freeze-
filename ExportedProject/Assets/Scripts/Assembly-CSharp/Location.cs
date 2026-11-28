using UnityEngine;

public abstract class Location : MonoBehaviour
{
	public Transform Entrance;

	public Transform Exit;

	public Transform[] Points;

	public abstract void HandleLocationEnter(WalkingGirl girl);

	public abstract void HandleLocationTraverse(WalkingGirl girl, NavigationManager navigationManager);

	public abstract void HandleLocationExit(WalkingGirl girl, NavigationManager navigationManager);
}
