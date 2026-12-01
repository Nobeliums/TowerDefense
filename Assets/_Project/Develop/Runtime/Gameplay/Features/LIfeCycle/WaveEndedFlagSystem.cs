using System;
using _Project.Develop.Runtime.Gameplay.Configs.Stages;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Systems;
using _Project.Develop.Runtime.Utilities.Reactive;

namespace _Project.Develop.Runtime.Gameplay.Features.LIfeCycle
{
	public class WaveEndedFlagSystem : IInitializableSystem, IDisposableSystem
	{
		private IReadOnlyReactiveVariable<StageResults> _stageResult;
		private ReactiveVariable<bool> _isWaveEnded;
		
		private IDisposable _waveChangedSubscription;

		public WaveEndedFlagSystem(IReadOnlyReactiveVariable<StageResults> stageResult)
		{
			_stageResult = stageResult;
		}
		
		public void OnInit(Entity entity)
		{
			_isWaveEnded = entity.IsWaveEnded;

			_waveChangedSubscription = _stageResult.Subscribe(OnStageResultChanged);
		}

		private void OnStageResultChanged(StageResults oldValue, StageResults newValue)
		{
			if (newValue == StageResults.Completed)
				_isWaveEnded.Value = true;
		}

		public void OnDispose()
		{
			_waveChangedSubscription.Dispose();
		}
	}
}