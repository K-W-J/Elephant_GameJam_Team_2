using System;
using GH.Visuals.Effects;
using GH.Visuals.Elements;
using UnityEngine;
using Work.HS.Code.Units;
using Work.HS.Code.Units.Bosses;

namespace GH.Handlers.MainHuds
{
    public class BossUI : MinorUI
    {
        [SerializeField] private InactivableButton bossButton;
        [SerializeField] private ProgressBar bossProgressBar;
        [SerializeField] private UITransitionPlayer bossTransition;
        [SerializeField] private ProgressBar bossHealthProgressBar;
        [SerializeField] private ProgressBar bossTimerProgressBar;
        [SerializeField] private UITransitionPlayer progressTransition;

        private Boss _currentBoss;
        private bool _showBossHealth;

        private float _timer;

        private bool _isBossDead;

        private void Start()
        {
            bossButton.SetActive(false, false);
        }

        private void Update()
        {
            if (!_isBossDead)
                BossButton();
            BossHealth();
        }

        private void BossButton()
        {
            var unitManager = UnitManager.Instance;
            bossProgressBar.UpdateView(unitManager.BossTimer, 100);
            if (unitManager.IsCanSpawnBoss)
                bossButton.SetActive(true);
        }

        private void BossHealth()
        {
            if (!_showBossHealth || _currentBoss == null)
                return;

            _timer += Time.deltaTime;
            bossHealthProgressBar.UpdateView(_currentBoss.CurrentHealth, _currentBoss.MaxHealth);
            bossTimerProgressBar.UpdateView(60 - _timer, 60);
        }

        public void OnBossButtonClicked()
        {
            _currentBoss = UnitManager.Instance?.SpawnBoss();
            _currentBoss.OnDeadEvent += OnBossDead;
            bossTransition.PlayInEffects();
            _showBossHealth = true;
            _timer = 0;
            bossButton?.SetActive(false);
            progressTransition.PlayOutEffects();
        }

        private void OnBossDead(bool obj)
        {
            _showBossHealth = false;
            _currentBoss.OnDeadEvent -= OnBossDead;
            bossTransition?.PlayOutEffects();
            progressTransition.PlayInEffects();
        }

        public void OnEnding()
        {
            _isBossDead = true;
            bossButton.SetActive(false);
        }
    }
}