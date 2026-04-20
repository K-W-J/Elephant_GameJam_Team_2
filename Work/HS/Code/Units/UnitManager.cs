using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using Grounds;
using UnityEngine;
using UnityEngine.Events;
using Work.HS.Code.Units.Bosses;
using Work.HS.Code.Upgrade;
using Random = UnityEngine.Random;

namespace Work.HS.Code.Units
{
    public enum UnitType
    {
        Planter,
        Harvest,
        Flower,
        Chicken,
        Apple,
        Piercer
    }
    
    public enum UnitPartType // 수확하는 애인지 작물 심는 앤인지
    {
        Planter,
        Harvest,
        None
    }
    
    [Serializable]
    public class UnitData
    {
        public string name;
        [TextArea(3,5)]
        public string description;
        public Sprite icon;
        
        public Unit unitPrefab;
        public UpgradeDataSO unitUpgrade;
        public bool isUnlocked;
        public UnitType unitType;
        public UnitPartType unitPartType;
        public float moveSpeed;
        public int power;
        [NonSerialized] public int UnitCount;
        [NonSerialized] public List<Unit> Units = new List<Unit>();
    }
    
    public class UnitManager : MonoSingleton<UnitManager>
    {
        [SerializeField] private UpgradeDataSO maxUnitUpgrade;
        [SerializeField] private List<UnitData>  unitSpawnDataList = new List<UnitData>();
        
        [SerializeField] private Boss bossPrefab;
        [SerializeField] private List<int> bossHpList  = new List<int>();
        
        private Dictionary<UnitType, UnitData> unitSpawnDataDict = new Dictionary<UnitType, UnitData>();
        private int _unitTotalCount;
        
        private int _bossCount;
        public bool IsCanSpawnBoss { get; private set; }
        public float BossTimer { get; private set; }

        public UnityEvent<UnitData> OnUnlockUnitEvent;
        public UnityEvent OnGameClearEvent;

        private void Awake()
        {
            foreach (var unitSpawnData in unitSpawnDataList)
                unitSpawnDataDict.Add(unitSpawnData.unitType, unitSpawnData);
        }

        public void StartGameEvent()
        {
            AddUnit(UnitType.Planter);
            AddUnit(UnitType.Harvest);
        }

        public void AddUnit(UnitType unitType)
        {
            if (unitSpawnDataDict.TryGetValue(unitType, out var unitSpawnData))
            {
                var unit = Instantiate(unitSpawnData.unitPrefab, transform);
                Vector3 position = GetSpawnPos(unitSpawnData.unitPartType);
                
                unit.SpawnUnit(position, unitSpawnData.moveSpeed, unitSpawnData.power, unitSpawnData); // 위치는 나중에 생각함
                unitSpawnData.Units.Add(unit);
                unitSpawnData.UnitCount++;
                _unitTotalCount++;
            }
        }

        private Vector2 GetSpawnPos(UnitPartType unitPartType)
        {
            Vector2 pos;
            List<Ground> grounds;
            
            switch (unitPartType)
            {
                case UnitPartType.Planter:
                    grounds = GroundManager.Instance.GetPlantGrounds();
                    pos = (grounds.Count > 0)
                        ? grounds[Random.Range(0, grounds.Count)].transform.position 
                        : GroundManager.Instance.GetCanSpawnGrounds()[Random.Range(0, GroundManager.Instance.GetCanSpawnGrounds().Count)].transform.position;
                    break;
                case UnitPartType.Harvest:
                    grounds = GroundManager.Instance.GetEmptyGrounds();
                    pos = (grounds.Count > 0)
                        ? grounds[Random.Range(0, grounds.Count)].transform.position 
                        : GroundManager.Instance.GetCanSpawnGrounds()[Random.Range(0, GroundManager.Instance.GetCanSpawnGrounds().Count)].transform.position;
                    break;
                case UnitPartType.None:
                    pos = GroundManager.Instance.GetCanSpawnGrounds()[Random.Range(0, GroundManager.Instance.GetCanSpawnGrounds().Count)].transform.position;
                    break;
                default:
                    pos = Vector3.zero;
                    break;
            }

            return pos;
        }
        
        public void RemoveUnit(UnitType unitType) // 0인데 실행되는 경우는 고려 안함
        {
            if (unitSpawnDataDict.TryGetValue(unitType, out var unitSpawnData))
            {
                Unit unit = unitSpawnData.Units[Random.Range(0, unitSpawnData.UnitCount)];
                
                unit.SetStopImmediate();
                unitSpawnData.UnitCount--;
                _unitTotalCount--; 
                unitSpawnData.Units.Remove(unit);
                unit.transform.DOScale(Vector3.zero, 0.4f).SetEase(Ease.InBack).OnComplete(() =>
                {
                    Destroy(unit.gameObject);
                });
            }
        }

        public Boss SpawnBoss()
        {
            IsCanSpawnBoss = false;
            var boss = Instantiate(bossPrefab);
            boss.SetHealth(_bossCount, bossHpList[_bossCount]);
            boss.SpawnUnit(Vector3.zero, 0.3f, 1, null);
            boss.OnDeadEvent += HandleBossDeadEvent;

            return boss;
        }

        private void HandleBossDeadEvent(bool isDead)
        {
            if (isDead)
            {
                if (_bossCount == 4)
                {
                    OnGameClearEvent?.Invoke();
                    return;
                }
                UnitData unitData = GetRandomUnlockUnit();
                unitData.isUnlocked = true;
                unitData.unitUpgrade.isUnlocked = true;
                OnUnlockUnitEvent?.Invoke(unitData);
                _bossCount++;
            }
            BossTimer = 0;
        }

        private void Update()
        {
            CountBossTimer();
        }

        private void CountBossTimer()
        {
            if (IsCanSpawnBoss == false && BossTimer < 100f)
            {
                BossTimer += Time.deltaTime;
                if (BossTimer >= 100f)
                    IsCanSpawnBoss = true;
            }
        }

        public bool isCanAddUnit => _unitTotalCount < maxUnitUpgrade.currentLevel + 2;
        public UnitData GetUnitSpawnData(UnitType unitType) => unitSpawnDataDict[unitType];
        public List<UnitData> GetCanSpawnUnit => unitSpawnDataDict.Where(pair => pair.Value.isUnlocked).Select(pair => pair.Value).ToList();
        public UnitData GetRandomUnlockUnit()
        {
            var unitList = unitSpawnDataList.Where(unitData => unitData.isUnlocked == false).ToList();
            return unitList[Random.Range(0, unitList.Count)];
        }

        #region Test
        [Header("Test")]
        [SerializeField] private UnitType testUnitType;
        [ContextMenu("Spawn")]
        public void TestSpawnUnit() => AddUnit(testUnitType);
        [ContextMenu("Remove")]
        public void TestRemoveUnit() => RemoveUnit(testUnitType);
        #endregion
    }
}