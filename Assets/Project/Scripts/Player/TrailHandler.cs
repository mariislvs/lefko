using UnityEngine;
using System.Collections.Generic;

[RequireComponent(typeof(LineRenderer))]
public class TrailHandler : MonoBehaviour
{
    private LineRenderer lineRenderer;
    private List<TrailPoint> points = new List<TrailPoint>();

    [Header("Settings")]
    [Tooltip("Distance between points. Lower = more accurate but more expensive.")]
    public float pointSpacing = 0.1f; 

    [Tooltip("How many invisible points to draw between real points. Higher = Smoother curves.")]
    public int smoothSubdivisions = 5; 

    [Tooltip("How long (in seconds) the trail stays visible.")]
    public float trailLifetime = 0.5f; 

    // Internal class to track point timing
    private class TrailPoint
    {
        public Vector3 position;
        public float timeCreated;

        public TrailPoint(Vector3 pos, float time)
        {
            position = pos;
            timeCreated = time;
        }
    }

    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.useWorldSpace = true; // Crucial for trails
    }

    public void ResetTrail()
    {
        points.Clear();
        lineRenderer.positionCount = 0;
    }

    // LateUpdate runs AFTER the player moves, fixing the "Gap/Lag" issue
    void LateUpdate()
    {
        // 1. Add new point if we moved far enough
        // We always add the CURRENT position if the list is empty to start immediately
        if (points.Count == 0 || Vector3.Distance(points[points.Count - 1].position, transform.position) > pointSpacing)
        {
            points.Add(new TrailPoint(transform.position, Time.time));
        }

        // 2. Update the very last point to ALWAYS be at the player's exact position
        // This ensures there is effectively ZERO gap between player and trail
        if (points.Count > 0)
        {
            points[points.Count - 1].position = transform.position;
            points[points.Count - 1].timeCreated = Time.time;
        }

        // 3. Remove old points (fading out the tail)
        points.RemoveAll(p => Time.time - p.timeCreated > trailLifetime);

        // 4. Draw the smoothed line
        RenderSmoothedTrail();
    }

    void RenderSmoothedTrail()
    {
        if (points.Count < 3)
        {
            // Not enough points to curve yet, just draw simple lines
            lineRenderer.positionCount = points.Count;
            for(int i=0; i<points.Count; i++) lineRenderer.SetPosition(i, points[i].position);
            return;
        }

        List<Vector3> smoothedPoints = new List<Vector3>();

        // Loop through points and generate curves (Catmull-Rom Spline)
        for (int i = 0; i < points.Count - 1; i++)
        {
            Vector3 p0 = i > 0 ? points[i - 1].position : points[i].position;
            Vector3 p1 = points[i].position;
            Vector3 p2 = points[i + 1].position;
            Vector3 p3 = i < points.Count - 2 ? points[i + 2].position : points[i + 1].position;

            for (int t = 0; t <= smoothSubdivisions; t++)
            {
                float tNormalized = (float)t / smoothSubdivisions;
                smoothedPoints.Add(GetCatmullRomPosition(tNormalized, p0, p1, p2, p3));
            }
        }

        lineRenderer.positionCount = smoothedPoints.Count;
        lineRenderer.SetPositions(smoothedPoints.ToArray());
    }

    // Math magic to turn sharp corners into smooth curves
    Vector3 GetCatmullRomPosition(float t, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3)
    {
        return 0.5f * (
            (2f * p1) +
            (-p0 + p2) * t +
            (2f * p0 - 5f * p1 + 4f * p2 - p3) * (t * t) +
            (-p0 + 3f * p1 - 3f * p2 + p3) * (t * t * t));
    }
}