using System.Collections.Generic;
using System.Linq;
using Core;
using GH.Visuals;
using GH.Visuals.Effects;
using GH.Visuals.Elements;
using UnityEngine;
using Work.HS.Code.Upgrade;

namespace GH.Handlers
{
    public class UpgradeUI : UIState
    {
        [SerializeField] private UITransitionPlayer showTransition;
        [SerializeField] private UITransitionPlayer cardTransition;
        [SerializeField] private InactivableButton rerollButton;
        [SerializeField] private int rerollCount = 2;
        
        private List<UpgradeCard> _upgradeCards;
        private PointerHandler[] _pointerHandlers;

        private bool _isRerolling = false;
        private bool _selectedUpgrade = false;

        private int _remainUpgradeCount = 0;
        private int _rerollCountLeft;

        private void Awake()
        {
            _pointerHandlers = GetComponentsInChildren<PointerHandler>();
            _upgradeCards = GetComponentsInChildren<UpgradeCard>().ToList();

            foreach (var upgradeCard in _upgradeCards)
            {
                upgradeCard.OnUpgradeClicked += HandleUpgradeClicked;
            }

            UIEventChannel.AddListener<UpgradeButtonClickedEvent>(HandleUpgradeButtonClicked);

            _rerollCountLeft = rerollCount;
        }

        private void OnDestroy()
        {
            UIEventChannel.RemoveListener<UpgradeButtonClickedEvent>(HandleUpgradeButtonClicked);
            foreach (var upgradeCard in _upgradeCards)
            {
                upgradeCard.OnUpgradeClicked -= HandleUpgradeClicked;
            }
        }

        private void HandleUpgradeButtonClicked(UpgradeButtonClickedEvent obj) =>
            _remainUpgradeCount = obj.upgradeCount;

        public override void Show()
        {
            base.Show();
            _rerollCountLeft = rerollCount;
            Debug.Log(_rerollCountLeft);
            rerollButton.SetActive(_rerollCountLeft > 0, true, true);
            
            if (!CanUpgrade())
                return;
            rerollButton.SetCount(_rerollCountLeft);
            SetUpCards();
            if (_pointerHandlers is { Length: > 0 })
            {
                foreach (var pointerHandler in _pointerHandlers)
                    pointerHandler.ResetTransitions();
            }

            HideCards(true);
            ShowCards();

            _isRerolling = false;
            _selectedUpgrade = false;
        }

        private bool CanUpgrade()
        {
            var upgradeDatas = UpgradeManager.Instance.CanUpgradeDataList;
            if (upgradeDatas.Count == 0)
            {
                HideCards();
                return false;
            }
            if (upgradeDatas.Count < 3)
            {
                for (int i = upgradeDatas.Count; i < _upgradeCards.Count; i++)
                {
                    _upgradeCards[i].gameObject.SetActive(false);
                }
            }
            else if (_upgradeCards.Count < 3 && upgradeDatas.Count > _upgradeCards.Count)
            {
                for (int i = _upgradeCards.Count(c => c.gameObject.activeInHierarchy); i < upgradeDatas.Count; i++)
                {
                    _upgradeCards[i].gameObject.SetActive(true);
                }
            }

            return true;
        }

        private void SetUpCards()
        {
            var upgradeDatas = UpgradeManager.Instance.CanUpgradeDataList;

            var index = new List<int>();
            for (var i = 0; i < upgradeDatas.Count; i++)
                index.Add(i);
            for (var i = 0; i < Mathf.Min(upgradeDatas.Count, _upgradeCards.Count); i++)
            {
                var randomIndex = Random.Range(0, index.Count);
                Debug.Log($"Random Index: {randomIndex}, Count: {index.Count} / Available Upgrades: {upgradeDatas.Count}");
                var upgradeData = upgradeDatas[index[randomIndex]];
                index.RemoveAt(randomIndex);
                _upgradeCards[i].SetUpgradeData(upgradeData);
            }
        }

        public void HideCards(bool immediate = false) => showTransition?.PlayInEffects(immediate);

        public void ShowCards(bool immediate = false) => showTransition?.PlayOutEffects(immediate);

        private void HandleUpgradeClicked(UpgradeDataSO obj)
        {
            if (obj.IsCanUpgrade && !_selectedUpgrade)
            {
                obj.Upgrade();
            }

            _selectedUpgrade = true;
            _remainUpgradeCount--;
            if (_remainUpgradeCount > 0)
                Reroll();
            else
                HideCards();
        }

        public void CloseUpgradeUI()
        {
            UIEventChannel?.RaiseEvent(UIEvents.ChangeUIState.Initialize(UIStateType.MainHud));
        }

        public void OnRerollButtonClicked()
        {
            if (_isRerolling || _rerollCountLeft <= 0)
                return;

            _rerollCountLeft--;
            rerollButton.SetCount(_rerollCountLeft);

            if (_rerollCountLeft <= 0)
                rerollButton.SetActive(false);

            Reroll();
        }

        private void Reroll()
        {
            if (!CanUpgrade())
                return;
            cardTransition?.PlayInEffects();
            _isRerolling = true;
        }

        public void RerollEnded()
        {
            if (_isRerolling)
            {
                foreach (var p in _pointerHandlers)
                    p.SetIsClicked(false);
                _selectedUpgrade = false;
                _isRerolling = false;
                SetUpCards();
                cardTransition?.PlayOutEffects();
            }
        }
    }
}