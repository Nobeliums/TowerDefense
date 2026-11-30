using System;

namespace _Project.Develop.Runtime.Features.Gamecycle
{
	public class GameResultBroadcaster
	{
		public event Action Won;
		public event Action Defeated;

		public void InvokeWon() => Won?.Invoke();

		public void InvokeDefeated() => Defeated?.Invoke();
	}
}
