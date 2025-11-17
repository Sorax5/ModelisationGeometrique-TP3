using System;
using System.Collections.Generic;
using UnityEngine;

public class VolumetricTree : MonoBehaviour
{
    [SerializeField] private float size = 10.0f;
    [SerializeField] private int maxDepth = 5;
    [SerializeField] private int maxTime = 5;

    [SerializeField] private int minDepthGizmo = 0;
    [SerializeField] private int maxDepthGizmo = 2;

    [SerializeField] private List<Sphere> spheres = new List<Sphere>();

    private Limb rootLimb;
    private GenerationContext generationContext;

    public List<Sphere> Spheres => spheres;
    public int MaxDepth => maxDepth;
    public GenerationContext GenerationContext => generationContext;

    private void Start()
    {
        generationContext = new GenerationContext()
        {
            timeBudget = TimeSpan.FromSeconds(maxTime)
        };
        generationContext.stopwatch.Start();
        rootLimb = new Limb(this, 0, size, transform.position);
        generationContext.stopwatch.Stop();

        Debug.Log($"Volumetric tree generation completed in {generationContext.stopwatch.Elapsed.TotalSeconds} seconds.");
    }

    private void OnDrawGizmos()
    {
        


        if (rootLimb != null)
        {
            rootLimb.OnDrawGizmo(minDepthGizmo, maxDepthGizmo);
        }
        else
        {
            Gizmos.color = Color.black;
            Gizmos.DrawWireCube(transform.position, new Vector3(size, size, size));
        }
        foreach (var sphere in spheres)
        {
            Gizmos.color = new Color(1, 0, 0, 0.5f);
            Gizmos.DrawSphere(sphere.WorldPosition, sphere.radius);
        }
    }
}
