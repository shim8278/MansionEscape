
using UnityEngine;
using UnityEngine.Rendering;

public class HighlightTarget : MonoBehaviour
{
    public Material outlineMaterial;
    public Color outlineColor = Color.white;
    public float outlineWidth = 0.015f;

    private LineRenderer[] lines;
    private Renderer[] targetRenderers;
    private bool isHighlighted = false;

    private static readonly int[,] edges =
    {
        {0, 1}, {1, 3}, {3, 2}, {2, 0},
        {4, 5}, {5, 7}, {7, 6}, {6, 4},
        {0, 4}, {1, 5}, {2, 6}, {3, 7}
    };

    void Start()
    {
        Renderer[] allRenderers =
            GetComponentsInChildren<Renderer>();

        System.Collections.Generic.List<Renderer> list =
            new System.Collections.Generic.List<Renderer>();

        foreach (Renderer r in allRenderers)
        {
            if (r is MeshRenderer ||
                r is SkinnedMeshRenderer)
            {
                list.Add(r);
            }
        }

        targetRenderers = list.ToArray();

        if (outlineMaterial == null)
        {
            Debug.LogWarning(
                name + ": Outline Material을 연결해주세요.");
            enabled = false;
            return;
        }

        lines = new LineRenderer[12];

        for (int i = 0; i < 12; i++)
        {
            GameObject lineObject =
                new GameObject("OutlineLine_" + i);

            lineObject.transform.SetParent(transform);

            LineRenderer line =
                lineObject.AddComponent<LineRenderer>();

            line.useWorldSpace = true;
            line.positionCount = 2;
            line.sharedMaterial = outlineMaterial;
            line.startWidth = outlineWidth;
            line.endWidth = outlineWidth;
            line.startColor = outlineColor;
            line.endColor = outlineColor;
            line.numCapVertices = 2;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;

            lines[i] = line;
            line.enabled = false;
        }
    }

    void LateUpdate()
    {
        if (isHighlighted)
            UpdateOutline();
    }

    public void SetHighlight(bool active)
    {
        isHighlighted = active;

        if (lines == null)
            return;

        foreach (LineRenderer line in lines)
        {
            line.enabled = active;
        }

        if (active)
            UpdateOutline();
    }

    void UpdateOutline()
    {
        if (targetRenderers == null ||
            targetRenderers.Length == 0 ||
            lines == null)
            return;

        Bounds bounds = targetRenderers[0].bounds;

        for (int i = 1; i < targetRenderers.Length; i++)
        {
            bounds.Encapsulate(targetRenderers[i].bounds);
        }

        Vector3 min = bounds.min;
        Vector3 max = bounds.max;

        Vector3[] corners =
        {
            new Vector3(min.x, min.y, min.z),
            new Vector3(max.x, min.y, min.z),
            new Vector3(min.x, max.y, min.z),
            new Vector3(max.x, max.y, min.z),
            new Vector3(min.x, min.y, max.z),
            new Vector3(max.x, min.y, max.z),
            new Vector3(min.x, max.y, max.z),
            new Vector3(max.x, max.y, max.z)
        };

        for (int i = 0; i < 12; i++)
        {
            lines[i].SetPosition(
                0, corners[edges[i, 0]]);

            lines[i].SetPosition(
                1, corners[edges[i, 1]]);
        }
    }
}
