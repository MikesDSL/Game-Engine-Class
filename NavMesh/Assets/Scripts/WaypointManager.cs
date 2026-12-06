using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class WaypointManager : MonoBehaviour
{
    [SerializeField]
    private List<Waypoint> waypoints = new List<Waypoint>();
    private static WaypointManager instance = null;
    public static WaypointManager Instance { get { return instance; } }


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            if (waypoints.Count == 0)
            {
                waypoints = transform.GetComponentsInChildren<Waypoint>().ToList();
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }


    public Waypoint GetWaypoint(int index)
    {
        if (index < waypoints.Count)
        {
            return waypoints[index];
        }
        return null;
    }

    public Waypoint GetRandomWaypoint()
    {
        if (waypoints.Count == 0)
        {
            return null;
        }

        int randIndex = Random.Range(0, waypoints.Count);
        return waypoints[randIndex];
    }

    public Waypoint GetCloserWaypoint(Vector3 pos)
    {
        if (waypoints.Count == 0)
        {
            return null;
        }
        Waypoint closestWaypoint = null;
        float closestDistSq = float.MaxValue;
        foreach (Waypoint waypoint in waypoints)
        {
            float distSq = Vector3.SqrMagnitude(waypoint.transform.position - pos);
            if (distSq < closestDistSq)
            {
                closestWaypoint = waypoint;
                closestDistSq = distSq;
            }
        }
        return closestWaypoint;
    }
    public Waypoint GetRandomInRange(Vector3 pos, float range)
    {
        float rangeSq = range * range;
        List<Waypoint> validWaypoints = new List<Waypoint>();
        foreach (Waypoint waypoint in waypoints)
        {
            float distSq = Vector3.SqrMagnitude(waypoint.transform.position - pos);
            if (distSq <= rangeSq)
            {
                validWaypoints.Add(waypoint);
            }
        }
        if (validWaypoints.Count == 0)
        {
            return null;
        }
        int randIndex = Random.Range(0, validWaypoints.Count);
        return validWaypoints[randIndex];
    }
}