using System.Collections.Generic;
using UnityEngine;

public class Waypoint : MonoBehaviour
{
    [SerializeField]
    private float gizmoRadius = 1.0f;
    [SerializeField]
    private Color gizmoColor = Color.purple;
    [SerializeField]
    private List<Waypoint> neighbors = new List<Waypoint>();

    private void OnDrawGizmos()
    {
        Gizmos.color = gizmoColor;
        Gizmos.DrawSphere(transform.position, gizmoRadius);
    }

    public Waypoint GetRandomNeighbor()
    {
        if (neighbors.Count == 0)
        {
            return null;
        }

        int randIndex = Random.Range(0, neighbors.Count);
        return neighbors[randIndex];
    }


    public Waypoint GetNonRepeatingWaypoint(Vector3 fwd)
    {
        if (neighbors.Count == 0)
        {
            return null;
        }
        if (neighbors.Count == 1)
        {
            return neighbors[0];
        }

        int randIndex = 0;
        int maxAttempts = 5;
        bool isValid = false;
        while (!isValid && maxAttempts > 0)
        {
            randIndex = Random.Range(0, neighbors.Count);
            Vector3 dir = Vector3.Normalize(transform.position - neighbors[randIndex].transform.position);
            isValid = Vector3.Dot(dir, fwd) < 0.8f;
            --maxAttempts;

        }
        return neighbors[randIndex];
    }
}