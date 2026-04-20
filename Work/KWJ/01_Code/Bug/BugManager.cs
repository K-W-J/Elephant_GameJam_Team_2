using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using Random = UnityEngine.Random;


namespace Work.KWJ._01_Code.Script.Bug
{
    public enum BugType
    {
        None = -1,
        
        StagBeetle,
        Spider,
        LadyBug,
        Ant,
        
        Max
    }
    
    public class BugManager : MonoBehaviour
    {
        [field:SerializeField] public List<Transform> BugSpawnPoints { get; private set; } =  new List<Transform>();
        
        [SerializeField] private GameObject[] bugs;
        
        [SerializeField] private float createTerm;
        private float _currentTime;

        private void Awake()
        {
            DOTween.SetTweensCapacity(2000, 500);
        }

        private void Update()
        {
            _currentTime += Time.deltaTime;

            if (_currentTime >= createTerm)
            {
                _currentTime = 0;
                CreateBug();
            }
        }

        private void CreateBug()
        {
            int num = Random.Range(0, bugs.Length);

            GameObject bugObject = Instantiate(bugs[num]);
            Bug bug = bugObject.GetComponent<Bug>();

            BugTypeCheck(bug);
        }

        private Vector3 RandSpawnPoint() => 
            BugSpawnPoints[Random.Range(0, BugSpawnPoints.Count)].position;

        private void BugTypeCheck(Bug bug)
        {
            switch (bug.BugType)
            {
                case BugType.StagBeetle:
                {
                    StagBeetleBug stagBeetle = bug as StagBeetleBug;
                    
                    if (stagBeetle != null)
                    {
                        stagBeetle.transform.position =
                            RandSpawnPoint();
                        
                        stagBeetle.Initialize();
                    }

                    break;
                }
                case BugType.LadyBug:
                {
                    Ladybug ladybug = bug as Ladybug;
                    
                    if (ladybug != null)
                    {
                        ladybug.transform.position = 
                            RandSpawnPoint();
                        
                        ladybug.Initialize();
                    }

                    break;
                }
                case BugType.Ant:
                {
                    AntBug ant = bug as AntBug;
                    
                    if (ant != null)
                    {
                        ant.transform.position = 
                            RandSpawnPoint();
                        
                        ant.Initialize();
                    }

                    
                    break;
                }
                default:
                {
                    Debug.LogWarning("옳지 않은 Enum 값입니다.");
                    break;
                }
            }

            bug.transform.SetParent(transform);
        }
    }
}