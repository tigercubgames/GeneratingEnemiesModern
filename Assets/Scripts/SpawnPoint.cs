using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [SerializeField] private Enemy _enemyPrefab;
    [SerializeField] private Target _assignedTarget;
    
    public Enemy EnemyPrefab => _enemyPrefab;
    public Target AssignedTarget => _assignedTarget;
    public Vector3 Position => transform.position;
}
