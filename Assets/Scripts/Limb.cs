using System.Collections.Generic;
using UnityEngine;

public class Limb
{
    private VolumetricTree tree;

    private List<Limb> children = new List<Limb>();
    private int depth;
    private float size;
    private bool isFull;
    private Vector3 position;

    public Vector3 Position => position;
    public Vector3 SizeVector => new Vector3(size, size, size);
    public bool IsFull => isFull && isAllChildrenFull();

    public Limb(VolumetricTree tree, int depth, float size, Vector3 position)
    {
        this.tree = tree;
        this.depth = depth;
        this.size = size;
        this.position = position;

        if (IsAllCornerInside())
        {
            CreateVisualRepresentation();
        }
        else if (depth < tree.MaxDepth)
        {
            for (int i = 0; i < 8; i++)
            {
                Limb childLimb = CreateChildLimb(i);
                children.Add(childLimb);
            }
        }
    }

    private Limb CreateChildLimb(int number)
    {
        Vector3 offset = new Vector3(
            ((number & 1) == 0) ? -size / 4 : size / 4,
            ((number & 2) == 0) ? -size / 4 : size / 4,
            ((number & 4) == 0) ? -size / 4 : size / 4
        );
        float childSize = size / 2.0f;
        Limb childLimb = new Limb(tree, depth + 1, childSize, position + offset);
        children.Add(childLimb);

        return childLimb;
    }

    private bool isAllChildrenFull()
    {
        bool isFullAll = true;
        foreach (var child in children)
        {
            isFullAll &= child.isFull;
        }
        return isFullAll;
    }

    public bool IsAllCornerInside()
    {
        bool isAllInside = true;
        List<Vector3> corners = new List<Vector3>();
        float halfSize = size / 2.0f;
        corners.Add(position + new Vector3(-halfSize, -halfSize, -halfSize));
        corners.Add(position + new Vector3(halfSize, -halfSize, -halfSize));
        corners.Add(position + new Vector3(-halfSize, halfSize, -halfSize));
        corners.Add(position + new Vector3(halfSize, halfSize, -halfSize));
        corners.Add(position + new Vector3(-halfSize, -halfSize, halfSize));
        corners.Add(position + new Vector3(halfSize, -halfSize, halfSize));
        corners.Add(position + new Vector3(-halfSize, halfSize, halfSize));
        corners.Add(position + new Vector3(halfSize, halfSize, halfSize));

        foreach (var vector3 in corners)
        {
            bool isInsideAnySphere = false;
            foreach (var treeSphere in tree.Spheres)
            {
                isInsideAnySphere = isInsideAnySphere || treeSphere.IsPointInsideSphere(vector3);
            }

            isAllInside = isAllInside && isInsideAnySphere;
        }

        return isAllInside;
    }

    public GameObject CreateVisualRepresentation()
    {
        GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.parent = tree.transform;
        cube.transform.position = position;
        cube.transform.localScale = new Vector3(size, size, size);
        cube.GetComponent<Renderer>().material.color = new Color(0, 1, 0, 0.5f);
        cube.name = $"Limb_Depth{depth}_Pos{position}";
        return cube;
    }

    public void OnDrawGizmo(int showDepthMax, int showDepthMin)
    {
        int minDepth = Mathf.Min(showDepthMin, showDepthMax);
        int maxDepth = Mathf.Max(showDepthMin, showDepthMax);

        if (depth >= minDepth && depth <= maxDepth)
        {
            Gizmos.color = Color.black;
            Gizmos.DrawWireCube(position, new Vector3(size, size, size));
        }

        foreach (var child in children)
        {
            child.OnDrawGizmo(showDepthMax, showDepthMin);
        }
    }
}
