using System;
using _Project.Develop.Runtime.Gameplay.Configs.Buildings;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Gameplay.Features.AI;
using _Project.Develop.Runtime.Gameplay.Features.TeamsFeutere;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.Mines
{
	public class BuildingsFactory
	{
		private readonly EntitiesFactory _entitiesFactory;
		private readonly BrainsFactory _brainsFactory;
		private readonly EntitiesLifeContext _entitiesLifeContext;

		public BuildingsFactory(DIContainer container)
		{
			_entitiesFactory = container.Resolve<EntitiesFactory>();
			_brainsFactory = container.Resolve<BrainsFactory>();
			_entitiesLifeContext = container.Resolve<EntitiesLifeContext>();
		}

		public Entity Create(Vector3 position, BuildingConfig config)
		{
			switch (config)
			{
				case MineBuildingConfig mineConfig:
					return CreateMine(position, mineConfig);

				case TurretBuildingConfig turretConfig:
					return CreateTurret(position, turretConfig);

				case PuddleBuildingConfig puddleConfig:
					return CreatePuddle(position, puddleConfig);

				default:
					throw new ArgumentException($"Unknown building config: {config.GetType().Name}");
			}
		}

		private Entity CreatePuddle(Vector3 position, PuddleBuildingConfig config)
		{
			Entity puddle = _entitiesFactory.CreatePuddleEntity(position, config);

			puddle.AddTeam(new ReactiveVariable<Teams>(Teams.Player));

			_entitiesLifeContext.Add(puddle);

			return puddle;
		}

		private Entity CreateMine(Vector3 position, MineBuildingConfig config)
		{
			Entity mine = _entitiesFactory.CreateMineEntity(position, config);

			mine.AddTeam(new ReactiveVariable<Teams>(Teams.Player));

			_entitiesLifeContext.Add(mine);

			_brainsFactory.CreateMineBrain(mine);

			return mine;
		}

		private Entity CreateTurret(Vector3 position, TurretBuildingConfig config)
		{
			Entity turret = _entitiesFactory.CreateTurretEntity(position, config);

			turret.AddTeam(new ReactiveVariable<Teams>(Teams.Player));

			_entitiesLifeContext.Add(turret);

			_brainsFactory.CreateTurretBrain(turret);

			return turret;
		}
	}
}
