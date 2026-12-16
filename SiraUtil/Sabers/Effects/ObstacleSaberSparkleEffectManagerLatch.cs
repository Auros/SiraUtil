using HarmonyLib;
using SiraUtil.Affinity;
using System;
using System.Collections.Generic;
using Zenject;

namespace SiraUtil.Sabers.Effects
{
    internal class ObstacleSaberSparkleEffectManagerLatch : IDisposable, IAffinity
    {
        private readonly ColorManager _colorManager;
        private readonly SiraSaberFactory _siraSaberFactory;
        private readonly DiContainer _container;
        private readonly Queue<SiraSaber> _earlySabers = new();
        private ObstacleSaberSparkleEffectManager? _obstacleSaberSparkleEffectManager;

        public ObstacleSaberSparkleEffectManagerLatch(ColorManager colorManager, SiraSaberFactory siraSaberFactory, DiContainer container)
        {
            _colorManager = colorManager;
            _siraSaberFactory = siraSaberFactory;
            _container = container;
            _siraSaberFactory.SaberCreated += SiraSaberFactory_SaberCreated;
        }

        private void SiraSaberFactory_SaberCreated(SiraSaber siraSaber)
        {
            if (_obstacleSaberSparkleEffectManager == null)
            {
                _earlySabers.Enqueue(siraSaber);
            }
            else
            {
                AddSaber(siraSaber.Saber);
            }
        }

        public void Dispose()
        {
            _siraSaberFactory.SaberCreated -= SiraSaberFactory_SaberCreated;
        }

        private void AddSaber(Saber saber)
        {
            if (_obstacleSaberSparkleEffectManager == null)
            {
                return;
            }

            _obstacleSaberSparkleEffectManager._sabers = _obstacleSaberSparkleEffectManager._sabers.AddToArray(saber);

            ObstacleSaberSparkleEffect effect = CreateNewObstacleSaberSparkleEffect();
            _obstacleSaberSparkleEffectManager._effects = _obstacleSaberSparkleEffectManager._effects.AddToArray(effect);
        }

        private ObstacleSaberSparkleEffect CreateNewObstacleSaberSparkleEffect()
        {
            ObstacleSaberSparkleEffect obstacleSaberSparkleEffect = _container.InstantiatePrefabForComponent<ObstacleSaberSparkleEffect>(_obstacleSaberSparkleEffectManager!._obstacleSaberSparkleEffectPrefab);
            obstacleSaberSparkleEffect.name = $"SiraUtil | {obstacleSaberSparkleEffect.name}";
            obstacleSaberSparkleEffect.color = _colorManager.GetObstacleEffectColor();
            return obstacleSaberSparkleEffect;
        }


        [AffinityPostfix]
        [AffinityPatch(typeof(ObstacleSaberSparkleEffectManager), nameof(ObstacleSaberSparkleEffectManager.Start))]
        internal void SparklesStarting(ObstacleSaberSparkleEffectManager __instance)
        {
            _obstacleSaberSparkleEffectManager = __instance;
            foreach (SiraSaber siraSaber in _earlySabers)
            {
                AddSaber(siraSaber.Saber);
            }

            _earlySabers.Clear();
        }
    }
}