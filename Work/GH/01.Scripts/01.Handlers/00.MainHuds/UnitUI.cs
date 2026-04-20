using System;
using System.Collections.Generic;
using Core;
using GH.Visuals.Effects;
using GH.Visuals.Elements;
using UnityEngine;
using Work.HS.Code.Units;

namespace GH.Handlers.MainHuds
{
    public class UnitUI : MinorUI
    {
        [SerializeField] private Transform trackerContainer;
        [SerializeField] private GameObject trackerPrefab;

        [SerializeField] private NewUnitUI newUnitUI;

        private Dictionary<UnitType, UnitTracker> _unitTrackers = new Dictionary<UnitType, UnitTracker>();

        private void Start()
        {
            parentUI.UIEventChannel.AddListener<GameStartedEvent>(HandleGameStartedEvent);
        }

        public override void Show()
        {
            foreach (var t in _unitTrackers.Values)
            {
                t.PlusButton.SetActive(UnitManager.Instance.isCanAddUnit, true, true);
            }
        }

        private void OnDestroy()
        {
            foreach (var tracker in _unitTrackers.Values)
            {
                tracker.OnCountChanged -= HandleTrackerButtonClicked;
            }
            parentUI.UIEventChannel.RemoveListener<GameStartedEvent>(HandleGameStartedEvent);
            _unitTrackers.Clear();
        }

        private void HandleGameStartedEvent(GameStartedEvent obj)
        {
            foreach (var tracker in GetComponentsInChildren<UnitTracker>())
            {
                tracker.OnCountChanged += HandleTrackerButtonClicked;
                _unitTrackers.Add(tracker.UnitType, tracker);
                tracker.Initialize(tracker.UnitType, UnitManager.Instance?.GetUnitSpawnData(tracker.UnitType),
                    UnitManager.Instance.GetUnitSpawnData(tracker.UnitType).UnitCount);
                tracker.PlusButton.SetActive(UnitManager.Instance.isCanAddUnit, true, true);
            }
        }

        public void AddNewUnit(UnitData unitData)
        {
            newUnitUI.SetUp(unitData.name, unitData.icon, unitData.description);

            AddTracker(unitData);
        }

        public void AddTracker(UnitData unitData)
        {
            var tracker = Instantiate(trackerPrefab, trackerContainer).GetComponent<UnitTracker>();
            _unitTrackers.Add(unitData.unitType, tracker);
            tracker.Initialize(unitData.unitType, unitData, unitData.UnitCount);
            tracker.OnCountChanged += HandleTrackerButtonClicked;
            tracker.PlusButton.SetActive(UnitManager.Instance.isCanAddUnit, true, true);
        }

        public void UpdateTrackerList()
        {
            var unitTypes = UnitManager.Instance.GetCanSpawnUnit;
            foreach (var unitType in unitTypes)
            {
                if (!_unitTrackers.ContainsKey(unitType.unitType))
                {
                    AddTracker(unitType);
                }
            }
        }

        public void HandleTrackerButtonClicked(int dir, UnitType unitType)
        {
            if (dir < 0)
            {
                UnitManager.Instance?.RemoveUnit(unitType);
            }
            else if (dir > 0)
                UnitManager.Instance?.AddUnit(unitType);

            foreach (var t in _unitTrackers.Values)
            {
                t.PlusButton.SetActive(UnitManager.Instance.isCanAddUnit);
            }
        }
    }
}