using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    private const int FirstWaypointIndex = 0;
    
    [SerializeField] private Route _route;
    [SerializeField] private float _speed  = 2f;
    
    private Transform _currentWaypoint;
    private int _currentWaypointIndex = 0;
    
    private void Start()
    {
        _currentWaypoint = _route.Waypoints[FirstWaypointIndex];
        transform.position = _currentWaypoint.position;
    }
    
    private void Update()
    {
        if (transform.position == _currentWaypoint.position)
        {
            SetNextWaypoint();
        }
        
        MoveToWaypoint();
    }
    
    private void MoveToWaypoint()
    {
        transform.LookAt(_currentWaypoint);
        transform.position = Vector3.MoveTowards(transform.position, _currentWaypoint.position, _speed * Time.deltaTime);
    }
    
    private void SetNextWaypoint()
    {
        _currentWaypointIndex++;
        _currentWaypointIndex %= _route.Waypoints.Length;
        _currentWaypoint = _route.Waypoints[_currentWaypointIndex];
    }
}
