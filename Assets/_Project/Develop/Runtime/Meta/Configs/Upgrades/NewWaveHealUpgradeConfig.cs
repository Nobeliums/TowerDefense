using _Project.Develop.Runtime.Meta.Features.Upgrades;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Configs.Upgrades
{
	[CreateAssetMenu(fileName = "NewWaveHealUpgradeConfig", menuName = "Project/Meta/Upgrades/NewWaveHealUpgradeConfig")]
	public class NewWaveHealUpgradeConfig : UpgradeConfig
	{
		public override UpgradeType Type => UpgradeType.NewWaveHeal;

		[field: SerializeField, Range(0f, 100f)] public float HealPercent { get; private set; } = 20f;
	}
}
