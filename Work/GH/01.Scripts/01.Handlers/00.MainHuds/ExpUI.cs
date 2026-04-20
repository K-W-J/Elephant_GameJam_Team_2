using System;
using Core;
using Core.EventSystems;
using Core.LevelSystem;
using GH.Visuals.Elements;
using UnityEngine;

namespace GH.Handlers.MainHuds
{
    public class ExpUI : MinorUI
    {
        [SerializeField] private GameEventChannelSO levelChannel;
        [SerializeField] private ProgressBar expProgressBar;
        [SerializeField] private float maxExpStep = 1.3f; // Default step for max EXP, can be changed later
        [SerializeField] private float maxExp = 10;
        [SerializeField] private InactivableButton upgradeButton;
        
        private ElementContainer[] _elementContainers;
        private float _currentExp;

        private int UpgradeCount =>
            _currentExp == 0
                ? 0
                : Mathf.FloorToInt(Mathf.Log((_currentExp * (maxExpStep - 1)) / maxExp + 1, maxExpStep));

        private void Awake()
        {
            if (expProgressBar == null)
            {
                Debug.LogError("ProgressBar is not assigned in MainHudUI.");
            }

            levelChannel?.AddListener<AddExpEvent>(HandleAddExpEvent);
            
            _elementContainers = GetComponentsInChildren<ElementContainer>();
        }

        private void Start()
        {
            SetUpgradeButtonActive(false, true);
            SetExp(0);
        }

        private void OnDestroy()
        {
            levelChannel?.RemoveListener<AddExpEvent>(HandleAddExpEvent);
        }

        private void HandleAddExpEvent(AddExpEvent obj) => SetExp(_currentExp + obj.exp);

        public void SetExp(float exp)
        {
            _currentExp = exp;
            UpdateProgressBar();

            SetUpgradeCount(UpgradeCount);
        }

        private void UpdateProgressBar() => expProgressBar?.UpdateView(_currentExp, maxExp);

        private void SetUpgradeButtonActive(bool isActive, bool isImmediate = false) =>
            upgradeButton.SetActive(isActive, isImmediate);

        public void SetUpgradeCount(int count)
        {
            if (upgradeButton == null)
            {
                Debug.LogError("InactivableButton is not assigned in MainHudUI.");
                return;
            }

            upgradeButton.SetActive(count > 0);
            upgradeButton.SetCount(count);
        }

        public void OnUpgradeButtonClicked()
        {
            SetUpgradeButtonActive(false, true);

            parentUI.UIEventChannel?.RaiseEvent(UIEvents.ChangeUIState.Initialize(UIStateType.Upgrade));
            parentUI.UIEventChannel?.RaiseEvent(UIEvents.UpgradeButtonClicked.Initialize(UpgradeCount));

            var upgradeCount = UpgradeCount;
            var usedExp =
                Mathf.FloorToInt((maxExp * (Mathf.Pow(maxExpStep, upgradeCount) - 1)) / (maxExpStep - 1));

            Debug.Log(
                $"Upgrade Count: {upgradeCount}, Used EXP: {usedExp}, Current EXP: {_currentExp}, Max EXP: {maxExp}");

            levelChannel?.RaiseEvent(
                LevelEvents.AddExpEvent.Initializer(-usedExp));
            maxExp = Mathf.RoundToInt(maxExp * Mathf.Pow(maxExpStep, upgradeCount));

            UpdateProgressBar();

            foreach (var container in _elementContainers)
            {
                container.SetToggle(false);
            }
        }

#if UNITY_EDITOR
        [ContextMenu("add EXP")]
        public void AddExp()
        {
            levelChannel?.RaiseEvent(LevelEvents.AddExpEvent.Initializer(10));
        }
#endif
    }
}