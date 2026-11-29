using System;
using System.Collections;
using System.Collections.Generic;
using _Project.Develop.Runtime.Gameplay.Configs;
using _Project.Develop.Runtime.Gameplay.Configs.Buildings;
using _Project.Develop.Runtime.Gameplay.Configs.Effects;
using _Project.Develop.Runtime.Gameplay.Configs.Levels;
using _Project.Develop.Runtime.Gameplay.Configs.Stages;
using _Project.Develop.Runtime.Meta.Configs;
using _Project.Develop.Runtime.Meta.Configs.Abilities;
using _Project.Develop.Runtime.Utilities.ResourcesManagement;
using UnityEngine;

namespace _Project.Develop.Runtime.Utilities.ConfigManagement
{
    public class ResourcesConfigLoader : IConfigLoader
    {
        private readonly ResourceLoadService _resources;

        private Dictionary<Type, string> _configsPaths = new()
        {
            {typeof(StartWalletConfig), "Configs/StartWalletConfig"},
            {typeof(StartWalletViewConfig), "Configs/StartWalletViewConfig"},
            {typeof(GhostConfig), "Configs/Ghost/GhostConfig"},
            {typeof(GhostTeleportConfig), "Configs/TeleportGhost/TeleportGhostConfig"},
            {typeof(ClearAllEnemiesStageConfig), "Configs/Stages/ClearAllEnemiesStageConfig"},
            {typeof(LevelListConfig), "Configs/Levels/LevelListConfig"},
            {typeof(PlayerConfig), "Configs/Player/PlayerConfig" },
            {typeof(ExplosionEffectConfig), "Configs/Effects/ExplosionEffectConfig" },
            {typeof(AbilitiesContainerConfig), "Configs/Abilities/AbilitiesContainerConfig" },
            {typeof(BuildingsContainerConfig), "Configs/Buildings/BuildingsContainerConfig" }
        };
        
        public ResourcesConfigLoader(ResourceLoadService resources)
        {
            _resources = resources;
        }
        
        public IEnumerator LoadAsync(Action<Dictionary<Type, object>> callback)
        {
            Dictionary<Type, object> loadedConfigs = new Dictionary<Type, object>();
            
            foreach (KeyValuePair<Type, string> configPath in _configsPaths)
            {
                ScriptableObject config = _resources.Load<ScriptableObject>(configPath.Value);
                
                if (config != null)
                    loadedConfigs.Add(configPath.Key, config);

                yield return null;
            }
            
            callback?.Invoke(loadedConfigs);
        }
    }
}