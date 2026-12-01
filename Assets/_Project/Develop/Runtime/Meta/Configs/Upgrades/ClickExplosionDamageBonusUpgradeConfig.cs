using _Project.Develop.Runtime.Meta.Features.Upgrades;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Configs.Upgrades
{
	[CreateAssetMenu(fileName = "ClickExplosionDamageBonusUpgradeConfig", menuName = "Project/Meta/Upgrades/ClickExplosionDamageBonusUpgradeConfig")]
	public class ClickExplosionDamageBonusUpgradeConfig : UpgradeConfig
	{
		public override UpgradeType Type => UpgradeType.ClickExplosionDamageBonus;

		[field: SerializeField, Min(0f)] public float BonusPercent { get; private set; } = 25f;
	}
}
