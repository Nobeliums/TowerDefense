using _Project.Develop.Runtime.Gameplay.Configs;
using _Project.Develop.Runtime.Gameplay.Configs.Buildings;
using _Project.Develop.Runtime.Gameplay.Configs.Entities;
using _Project.Develop.Runtime.Gameplay.EntitiesCore.Mono;
using _Project.Develop.Runtime.Gameplay.Features.Explosion;
using _Project.Develop.Runtime.Gameplay.Features.StageFeature;
using _Project.Develop.Runtime.Meta.Configs.Abilities;
using _Project.Develop.Runtime.Meta.Features.Abilities;
using _Project.Develop.Runtime.Gameplay.Features.TeamsFeutere;
using _Project.Develop.Runtime.Gameplay.Features.Tower;
using _Project.Develop.Runtime.Infrastructure.DI;
using _Project.Develop.Runtime.Utilities;
using _Project.Develop.Runtime.Utilities.Conditions;
using _Project.Develop.Runtime.Utilities.ConfigManagement;
using _Project.Develop.Runtime.Utilities.Reactive;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.EntitiesCore
{
	public class EntitiesFactory
	{
		private const int BufferSize = 64;
		
		private readonly DIContainer _container;
		private readonly EntitiesLifeContext _entitiesContext;

		private readonly MonoEntitiesFactory _monoEntitiesFactory;
		private readonly ConfigService _configService;
		private readonly CollidersRegistryService _collidersRegistryService;

		public EntitiesFactory(DIContainer container)
		{
			_container = container;
			_monoEntitiesFactory = _container.Resolve<MonoEntitiesFactory>();
			_entitiesContext = _container.Resolve<EntitiesLifeContext>();
			_configService = _container.Resolve<ConfigService>();
			_collidersRegistryService = _container.Resolve<CollidersRegistryService>();
		}

		public Entity CreateGhostEntity(Vector3 position, GhostConfig config)
		{
			Entity entity = CreateEmpty();

			MonoEntity monoEntity =
				_monoEntitiesFactory.Create(entity, position, "Prefabs/Entities/Enemies/GhostMonoEntity");
			
			Debug.Log(entity.ToString());

			entity
				.AddMoveDirection()
				.AddMoveSpeed(new ReactiveVariable<float>(config.MovementConfig.MoveSpeed))
				.AddRotateDirection()
				.AddIsMoving()
				.AddRotateSpeed(new ReactiveVariable<float>(config.MovementConfig.RotationSpeed))
				.AddMaxHealth(new ReactiveVariable<float>(config.HealthConfig.MaxHealth))
				.AddCurrentHealth(new ReactiveVariable<float>(config.HealthConfig.StartHealth))
				.AddIsDead(new ReactiveVariable<bool>(false))
				.AddInDeathProcess(new ReactiveVariable<bool>(false))
				.AddDeathProcessInitialTime(new ReactiveVariable<float>(config.HealthConfig.DeathProcessInitialTime))
				.AddDeathProcessCurrentTime()
				.AddSpawnInitialTime(new ReactiveVariable<float>(config.SpawnProcessInitialTime))
				.AddSpawnCurrentTime()
				.AddInSpawnProcess(new ReactiveVariable<bool>(false))
				.AddTakeDamageRequest()
				.AddTakeDamageEvent()
				.AddContactsDetectingMask(Layers.CharacterMask)
				.AddContactColliderBuffer(new Buffer<Collider>(BufferSize))
				.AddContactEntitiesBuffer(new Buffer<Entity>(BufferSize))
				.AddBodyContactDamage(new ReactiveVariable<float>(config.AttackConfig.Damage));

			ICompositeCondition canMove = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			ICompositeCondition canRotate = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			ICompositeCondition mustDie = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.CurrentHealth.Value <= 0f));

			ICompositeCondition mustRelease = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value))
				.AddCondition(new FuncCondition(() => entity.InDeathProcess.Value == false));

			ICompositeCondition canApplyDamage = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			entity
				.AddCanMove(canMove)
				.AddCanRotate(canRotate)
				.AddMustDie(mustDie)
				.AddMustSelfRelease(mustRelease)
				.AddCanApplyDamage(canApplyDamage);

			entity
				.AddRigidbodyMovementSystem()
				.AddRigidbodyRotationSystem()
				.AddBodyContactsDetectingSystem()
				.AddBodyContactsEntitiesFilterSystem(_collidersRegistryService)
				.AddDealDamageOnContactSystem()
				.AddApplyDamageSystem()
				.AddDeathSystem()
				.AddDeathProcessTimerSystem()
				.AddSpawnProcessTimerSystem()
				.AddSelfReleaseSystem(_entitiesContext);


			return entity;

		}

		public Entity CreateTowerEntity(Vector3 position, float maxHealth)
		{
			Entity entity = CreateEmpty();

			_monoEntitiesFactory.Create(entity, position, "Prefabs/Entities/Tower");

			entity
				.AddMaxHealth(new ReactiveVariable<float>(maxHealth))
				.AddCurrentHealth(new ReactiveVariable<float>(maxHealth))
				.AddIsDead(new ReactiveVariable<bool>(false))
				.AddTakeDamageRequest()
				.AddTakeDamageEvent();

			ICompositeCondition mustDie = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.CurrentHealth.Value <= 0f));

			ICompositeCondition canApplyDamage = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			entity
				.AddMustDie(mustDie)
				.AddCanApplyDamage(canApplyDamage);

			entity
				.AddApplyDamageSystem()
				.AddDeathSystem();

			AddHeal(entity);
			AddNewWaveHealAbility(entity);
			AddClickExplosion(entity);

			return entity;
		}

		private void AddClickExplosion(Entity entity)
		{
			ExplosionConfig explosionConfig = _configService.GetConfig<PlayerConfig>().ExplosionConfig;

			entity
				.AddExplosionRadius(new ReactiveVariable<float>(explosionConfig.ExplosionRadius))
				.AddBaseExplosionDamage(new ReactiveVariable<float>(explosionConfig.Damage))
				.AddExplosionDamageBonusPercent(new ReactiveVariable<float>(GetClickExplosionDamageBonusPercent()))
				.AddModifiedExplosionDamage()
				.AddExplosionDamageBonusSystem();
		}

		private float GetClickExplosionDamageBonusPercent()
		{
			AbilityService abilityService = _container.Resolve<AbilityService>();

			if (abilityService.TryGetAbility(AbilityType.ClickExplosionDamageBonus, out AbilityConfig abilityConfig) == false)
				return 0f;

			if (abilityConfig is not ClickExplosionDamageBonusAbilityConfig bonusConfig)
			{
				Debug.LogError($"{AbilityType.ClickExplosionDamageBonus} config has wrong type: {abilityConfig.GetType().Name}");
				return 0f;
			}

			return bonusConfig.BonusPercent;
		}

		private void AddHeal(Entity entity)
		{
			ICompositeCondition canHeal = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			entity
				.AddHealRequest()
				.AddHealEvent()
				.AddCanHeal(canHeal)
				.AddHealSystem();
		}

		private void AddNewWaveHealAbility(Entity entity)
		{
			AbilityService abilityService = _container.Resolve<AbilityService>();

			if (abilityService.TryGetAbility(AbilityType.NewWaveHeal, out AbilityConfig abilityConfig) == false)
				return;

			if (abilityConfig is not NewWaveHealAbilityConfig healConfig)
			{
				Debug.LogError($"{AbilityType.NewWaveHeal} config has wrong type: {abilityConfig.GetType().Name}");
				return;
			}

			StageProviderService stageProviderService = _container.Resolve<StageProviderService>();

			entity
				.AddNewWaveHeal(new ReactiveVariable<float>(healConfig.HealPercent))
				.AddNewWaveHealSystem(stageProviderService.CurrentStageNumber);
		}

		public Entity CreateProjectile(Vector3 position, Vector3 direction, float damage, float speed, string prefabPath, Entity owner)
		{
			Entity entity = CreateEmpty();

			MonoEntity monoEntity =
				_monoEntitiesFactory.Create(entity, position, prefabPath);

			entity
				.AddMoveDirection(new ReactiveVariable<Vector3>(direction))
				.AddMoveSpeed(new ReactiveVariable<float>(speed))
				.AddRotateDirection(new ReactiveVariable<Vector3>(direction))
				.AddIsMoving()
				.AddRotateSpeed(new ReactiveVariable<float>(99999))
				.AddIsDead(new ReactiveVariable<bool>(false))
				.AddContactsDetectingMask(Layers.CharacterMask | Layers.EnvironmentMask)
				.AddContactColliderBuffer(new Buffer<Collider>(BufferSize))
				.AddContactEntitiesBuffer(new Buffer<Entity>(BufferSize))
				.AddBodyContactDamage(new ReactiveVariable<float>(damage))
				.AddDeathMask(Layers.EnvironmentMask)
				.AddIsTouchDeathMask()
				.AddTeam(new ReactiveVariable<Teams>(owner.Team.Value))
				.AddIsTouchAnotherTeam();

			ICompositeCondition canMove = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			ICompositeCondition canRotate = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			ICompositeCondition mustDie = new CompositeCondition(LogicOperations.Or)
				.AddCondition(new FuncCondition(() => entity.IsTouchDeathMask.Value))
				.AddCondition(new FuncCondition(() => entity.IsTouchAnotherTeam.Value));

			ICompositeCondition mustRelease = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value));

			entity
				.AddCanMove(canMove)
				.AddCanRotate(canRotate)
				.AddMustDie(mustDie)
				.AddMustSelfRelease(mustRelease);

			entity
				.AddRigidbodyMovementSystem()
				.AddRigidbodyRotationSystem()
				.AddBodyContactsDetectingSystem()
				.AddBodyContactsEntitiesFilterSystem(_collidersRegistryService)
				.AddDealDamageOnContactSystem()
				.AddDeathMaskTouchDetectorSystem()
				.AddAnotherTeamTouchDetectorSystem()
				.AddDeathSystem()
				.AddSelfReleaseSystem(_entitiesContext);
			
			_entitiesContext.Add(entity);
			
			return entity;
			
		}

		public Entity CreateExplosionGhost(Vector3 position, ExplosionGhostConfig config)
		{
			Entity entity = CreateEmpty();

			MonoEntity monoEntity =
				_monoEntitiesFactory.Create(entity, position, "Prefabs/Entities/Enemies/GhostMonoEntity");
			
			entity				.AddMoveDirection()
				.AddMoveSpeed(new ReactiveVariable<float>(config.MovementConfig.MoveSpeed))
				.AddRotateDirection()
				.AddIsMoving()
				.AddRotateSpeed(new ReactiveVariable<float>(config.MovementConfig.RotationSpeed))
				.AddMaxHealth(new ReactiveVariable<float>(config.HealthConfig.MaxHealth))
				.AddCurrentHealth(new ReactiveVariable<float>(config.HealthConfig.StartHealth))
				.AddIsDead(new ReactiveVariable<bool>(false))
				.AddInDeathProcess(new ReactiveVariable<bool>(false))
				.AddDeathProcessInitialTime(new ReactiveVariable<float>(config.HealthConfig.DeathProcessInitialTime))
				.AddDeathProcessCurrentTime()
				.AddSpawnInitialTime(new ReactiveVariable<float>(config.SpawnProcessInitialTime))
				.AddSpawnCurrentTime()
				.AddInSpawnProcess(new ReactiveVariable<bool>(false))
				.AddTakeDamageRequest()
				.AddTakeDamageEvent()
				.AddExplosionDamage(new ReactiveVariable<float>(config.ExplosionConfig.Damage))
				.AddExplosionRadius(new ReactiveVariable<float>(config.ExplosionConfig.ExplosionRadius))
				.AddExplosionTriggerDistance(new ReactiveVariable<float>(config.ExplosionTriggerDistance))
				.AddIsDetonated()
				.AddCurrentTarget();

			ICompositeCondition canMove = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			ICompositeCondition canRotate = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			ICompositeCondition mustDie = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new CompositeCondition(LogicOperations.Or)
					.AddCondition(new FuncCondition(() => entity.CurrentHealth.Value <= 0f))
					.AddCondition(new FuncCondition(() => entity.IsDetonated.Value)));

			ICompositeCondition mustRelease = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value))
				.AddCondition(new FuncCondition(() => entity.InDeathProcess.Value == false));

			ICompositeCondition canApplyDamage = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			entity
				.AddCanMove(canMove)
				.AddCanRotate(canRotate)
				.AddMustDie(mustDie)
				.AddMustSelfRelease(mustRelease)
				.AddCanApplyDamage(canApplyDamage);

			entity
				.AddRigidbodyMovementSystem()
				.AddRigidbodyRotationSystem()
				.AddApplyDamageSystem()
				.AddDeathSystem()
				.AddDeathProcessTimerSystem()
				.AddSpawnProcessTimerSystem()
				.AddSelfReleaseSystem(_entitiesContext)
				.AddExplosionTriggerSystem(Layers.CharacterMask, _container.Resolve<ExplosionService>());


			return entity;
		}

		public Entity CreateShooterEntity(Vector3 position, ShooterConfig config)
		{
			Entity entity = CreateEmpty();

			_monoEntitiesFactory.Create(entity, position, "Prefabs/Entities/Enemies/Shooter");

			entity
				.AddMoveDirection()
				.AddMoveSpeed(new ReactiveVariable<float>(config.MovementConfig.MoveSpeed))
				.AddRotateDirection()
				.AddIsMoving()
				.AddRotateSpeed(new ReactiveVariable<float>(config.MovementConfig.RotationSpeed))
				.AddMaxHealth(new ReactiveVariable<float>(config.HealthConfig.MaxHealth))
				.AddCurrentHealth(new ReactiveVariable<float>(config.HealthConfig.StartHealth))
				.AddIsDead(new ReactiveVariable<bool>(false))
				.AddInDeathProcess(new ReactiveVariable<bool>(false))
				.AddDeathProcessInitialTime(new ReactiveVariable<float>(config.HealthConfig.DeathProcessInitialTime))
				.AddDeathProcessCurrentTime()
				.AddSpawnInitialTime(new ReactiveVariable<float>(config.SpawnProcessInitialTime))
				.AddSpawnCurrentTime()
				.AddInSpawnProcess(new ReactiveVariable<bool>(false))
				.AddTakeDamageRequest()
				.AddTakeDamageEvent()
				.AddCurrentTarget()
				.AddAttackRange(new ReactiveVariable<float>(config.AttackRange))
				.AddStartAttackRequest()
				.AddStartAttackEvent()
				.AddAttackProcessInitialTime(new ReactiveVariable<float>(config.AttackConfig.InitialAttackTime))
				.AddAttackProcessCurrentTime()
				.AddInAttackProcess(new ReactiveVariable<bool>(false))
				.AddAttackDelayTime(new ReactiveVariable<float>(config.AttackConfig.AttackDelayTime))
				.AddAttackDelayEndEvent()
				.AddEndAttackEvent()
				.AddAttackCanceledEvent()
				.AddAttackCooldownInitialTime(new ReactiveVariable<float>(config.AttackConfig.AttackCooldownInitialTime))
				.AddAttackCooldownCurrentTime()
				.AddInAttackCooldown(new ReactiveVariable<bool>(false))
				.AddInstantAttackDamage(new ReactiveVariable<float>(config.AttackConfig.Damage))
				.AddProjectileSpeed(new ReactiveVariable<float>(config.ProjectileSpeed))
				.AddProjectilePrefabPath(config.ProjectilePrefabPath);

			ICompositeCondition canMove = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			ICompositeCondition canRotate = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			ICompositeCondition mustDie = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.CurrentHealth.Value <= 0f));

			ICompositeCondition mustRelease = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value))
				.AddCondition(new FuncCondition(() => entity.InDeathProcess.Value == false));

			ICompositeCondition canApplyDamage = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			ICompositeCondition canStartAttack = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false))
				.AddCondition(new FuncCondition(() => entity.InAttackProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.InAttackCooldown.Value == false))
				.AddCondition(new FuncCondition(() => entity.CurrentTarget.Value != null));

			ICompositeCondition mustCancelAttack = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value));

			entity
				.AddCanMove(canMove)
				.AddCanRotate(canRotate)
				.AddMustDie(mustDie)
				.AddMustSelfRelease(mustRelease)
				.AddCanApplyDamage(canApplyDamage)
				.AddCanStartAttack(canStartAttack)
				.AddMustCancelAttack(mustCancelAttack);

			entity
				.AddRigidbodyMovementSystem()
				.AddRigidbodyRotationSystem()
				.AddApplyDamageSystem()
				.AddDeathSystem()
				.AddDeathProcessTimerSystem()
				.AddSpawnProcessTimerSystem()
				.AddStartAttackSystem()
				.AddAttackProcessTimerSystem()
				.AddAttackDelayEndTriggerSystem()
				.AddEndAttackSystem()
				.AddAttackCancelSystem()
				.AddAttackCooldownTimerSystem()
				.AddInstantShootSystem(this)
				.AddSelfReleaseSystem(_entitiesContext);

			return entity;
		}

		public Entity CreateTurretEntity(Vector3 position, TurretBuildingConfig config)
		{
			Entity entity = CreateEmpty();

			_monoEntitiesFactory.Create(entity, position, "Prefabs/Entities/Buildings/Turret");

			entity
				.AddRotateDirection()
				.AddRotateSpeed(new ReactiveVariable<float>(config.RotationSpeed))
				.AddCurrentTarget()
				.AddStartAttackRequest()
				.AddStartAttackEvent()
				.AddAttackProcessInitialTime(new ReactiveVariable<float>(config.AttackProcessTime))
				.AddAttackProcessCurrentTime()
				.AddInAttackProcess(new ReactiveVariable<bool>(false))
				.AddAttackDelayTime(new ReactiveVariable<float>(config.AttackDelayTime))
				.AddAttackDelayEndEvent()
				.AddEndAttackEvent()
				.AddAttackCooldownInitialTime(new ReactiveVariable<float>(config.AttackCooldownTime))
				.AddAttackCooldownCurrentTime()
				.AddInAttackCooldown(new ReactiveVariable<bool>(false))
				.AddInstantAttackDamage(new ReactiveVariable<float>(config.Damage))
				.AddProjectileSpeed(new ReactiveVariable<float>(config.ProjectileSpeed))
				.AddProjectilePrefabPath(config.ProjectilePrefabPath);

			ICompositeCondition canRotate = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.CurrentTarget.Value != null));

			ICompositeCondition canStartAttack = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InAttackProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.InAttackCooldown.Value == false))
				.AddCondition(new FuncCondition(() => entity.CurrentTarget.Value != null));

			entity
				.AddCanRotate(canRotate)
				.AddCanStartAttack(canStartAttack);

			entity
				.AddRigidbodyRotationSystem()
				.AddStartAttackSystem()
				.AddAttackProcessTimerSystem()
				.AddAttackDelayEndTriggerSystem()
				.AddEndAttackSystem()
				.AddAttackCooldownTimerSystem()
				.AddInstantShootSystem(this);

			return entity;
		}

		public Entity CreatePuddleEntity(Vector3 position, PuddleBuildingConfig config)
		{
			Entity entity = CreateEmpty();

			_monoEntitiesFactory.Create(entity, position, "Prefabs/Entities/Buildings/Puddle");

			entity
				.AddPeriodicDamage(new ReactiveVariable<float>(config.PeriodicDamage))
				.AddPeriodicDamageInitialTime(new ReactiveVariable<float>(config.PeriodicDamageInitialTime))
				.AddPeriodicDamageCurrentTime()
				.AddContactsDetectingMask(Layers.CharacterMask)
				.AddContactColliderBuffer(new Buffer<Collider>(BufferSize))
				.AddContactEntitiesBuffer(new Buffer<Entity>(BufferSize))
				.AddIsWaveEnded(new ReactiveVariable<bool>(false));

			ICompositeCondition mustRelease = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsWaveEnded.Value));

			entity.AddMustSelfRelease(mustRelease);

			StageProviderService stageProviderService = _container.Resolve<StageProviderService>();

			entity
				.AddBodyContactsDetectingSystem()
				.AddBodyContactsEntitiesFilterSystem(_collidersRegistryService)
				.AddPeriodicDamageSystem()
				.AddWaveEndedFlagSystem(stageProviderService.CurrentStageResult)
				.AddSelfReleaseSystem(_entitiesContext);

			return entity;
		}

		public Entity CreateMineEntity(Vector3 position, MineBuildingConfig config)
		{
			Entity entity = CreateEmpty();

			_monoEntitiesFactory.Create(entity, position, "Prefabs/Entities/Buildings/Mine");

			entity
				.AddIsDead(new ReactiveVariable<bool>(false))
				.AddCurrentTarget()
				.AddExplosionDamage(new ReactiveVariable<float>(config.ExplosionConfig.Damage))
				.AddExplosionRadius(new ReactiveVariable<float>(config.ExplosionConfig.ExplosionRadius))
				.AddExplosionTriggerDistance(new ReactiveVariable<float>(config.TriggerDistance))
				.AddIsDetonated();

			ICompositeCondition mustDie = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDetonated.Value));

			ICompositeCondition mustRelease = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value));

			entity
				.AddMustDie(mustDie)
				.AddMustSelfRelease(mustRelease);

			entity
				.AddExplosionTriggerSystem(Layers.CharacterMask, _container.Resolve<ExplosionService>())
				.AddDeathSystem()
				.AddSelfReleaseSystem(_entitiesContext);

			return entity;
		}

		public Entity CreateTeleportGhost(Vector3 position, GhostTeleportConfig config)
		{
			Entity entity = CreateEmpty();

			MonoEntity monoEntity =
				_monoEntitiesFactory.Create(entity, position, "Prefabs/Entities/Enemies/TeleportGhostMonoEntity");

			entity
				.AddMaxHealth(new ReactiveVariable<float>(config.HealthConfig.MaxHealth))
				.AddCurrentHealth(new ReactiveVariable<float>(config.HealthConfig.StartHealth))
				.AddIsDead(new ReactiveVariable<bool>(false))
				.AddInDeathProcess(new ReactiveVariable<bool>(false))
				.AddDeathProcessInitialTime(new ReactiveVariable<float>(config.HealthConfig.DeathProcessInitialTime))
				.AddDeathProcessCurrentTime()
				.AddSpawnInitialTime(new ReactiveVariable<float>(config.SpawnProcessInitialTime))
				.AddSpawnCurrentTime()
				.AddInSpawnProcess(new ReactiveVariable<bool>(false))
				.AddTakeDamageRequest()
				.AddTakeDamageEvent()
				.AddCurrentEnergy(new ReactiveVariable<float>(config.EnergyConfig.StartEnergy))
				.AddMaxEnergy(new ReactiveVariable<float>(config.EnergyConfig.MaxEnergy))
				.AddPercentByMaxRegenerationEnergy(
					new ReactiveVariable<float>(config.EnergyConfig.EnergyRegenerationPercentByMax))
				.AddRegenerationEnergyInitialTime(
					new ReactiveVariable<float>(config.EnergyConfig.EnergyRegeneretionPeriodInitialTime))
				.AddRegenerationEnergyCurrentTime()
				.AddSpendEnergyRequest()
				.AddSpendEnergyEvent()
				.AddRegenerationEnergyRequest()
				.AddRegenerationEnergyEvent()
				.AddTeleportRadius(new ReactiveVariable<float>(config.TeleportConfig.TeleportRadius))
				.AddTeleportEnergyCost(new ReactiveVariable<float>(config.TeleportConfig.TeleportEnergyCost))
				.AddTeleportEvent()
				.AddTeleportCooldownInitialTime(new ReactiveVariable<float>(config.TeleportConfig.TeleportCooldown))
				.AddInTeleportCooldown()
				.AddTeleportDamage(new ReactiveVariable<float>(config.AttackConfig.Damage))
				.AddTeleportTakeDamageRadius(new ReactiveVariable<float>(config.AttackConfig.TeleportTakeDamageRadius))
				.AddContactsDetectingMask(Layers.CharacterMask)
				.AddTeleportTakeDamageColliderBuffer(new Buffer<Collider>(BufferSize))
				.AddTeleportRequest();

			ICompositeCondition mustDie = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.CurrentHealth.Value <= 0f));

			ICompositeCondition mustRelease = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.IsDead.Value))
				.AddCondition(new FuncCondition(() => entity.InDeathProcess.Value == false));

			ICompositeCondition canApplyDamage = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false));

			ICompositeCondition canSpendEnergy = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false))
				.AddCondition(new FuncCondition(() => entity.InDeathProcess.Value == false));
			
			ICompositeCondition canRegenerateEnergy = new CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false))
				.AddCondition(new FuncCondition(() => entity.InDeathProcess.Value == false));
			
			ICompositeCondition canTeleport = new  CompositeCondition()
				.AddCondition(new FuncCondition(() => entity.InSpawnProcess.Value == false))
				.AddCondition(new FuncCondition(() => entity.IsDead.Value == false))
				.AddCondition(new FuncCondition(() => entity.InDeathProcess.Value == false))
				.AddCondition(new FuncCondition(
					() => entity.CurrentEnergy.Value
					      >= entity.TeleportEnergyCost.Value))
				.AddCondition(new FuncCondition(() => entity.InTeleportCooldown.Value == false));

			entity
				.AddMustDie(mustDie)
				.AddMustSelfRelease(mustRelease)
				.AddCanApplyDamage(canApplyDamage)
				.AddCanSpendEnergy(canSpendEnergy)
				.AddCanRegenerateEnergy(canRegenerateEnergy)
				.AddCanTeleport(canTeleport);

			entity
				.AddSpendEnergySystem()
				.AddTeleportMovementSystem()
				.AddEnergyRegenerationSystem()
				.AddEnergyRegenerationTimerSystem()
				.AddApplyDamageSystem()
				.AddDeathSystem()
				.AddDeathProcessTimerSystem()
				.AddSpawnProcessTimerSystem()
				.AddSelfReleaseSystem(_entitiesContext)
				.AddTeleportTakeDamageSystem(_collidersRegistryService);
			
			
			return entity;
		}
		
		public Entity CreateTeleportToTargetGhost(Vector3 position, GhostTeleportConfig config)
		{
			Entity entity = CreateTeleportGhost(position, config);

			entity.AddCurrentTarget();
			entity.AddMinPercentOfEnergyToTeleport(new ReactiveVariable<float>(config.TeleportConfig.MinPercentOfEnergyToTeleport));
			
			return entity;
		}

		private Entity CreateEmpty() => new Entity();

	}
}