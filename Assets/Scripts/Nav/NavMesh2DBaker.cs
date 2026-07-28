using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Unity.AI.Navigation;

[RequireComponent(typeof(NavMeshSurface))]
public class NavMesh2DBaker : MonoBehaviour
{
    [ContextMenu("Bake 2D NavMesh")]
    public void Bake2D()
    {
        NavMeshSurface surface = GetComponent<NavMeshSurface>();
        if (surface == null) return;

        surface.RemoveData();

        // 1. Создаем меш СРАЗУ вертикально в плоскости XY (как твои 2D спрайты)
        Mesh flatMesh = new Mesh();
        float extent = 50f;
        Vector3[] vertices = new Vector3[]
        {
            new Vector3(-extent, -extent, 0f),
            new Vector3(extent, -extent, 0f),
            new Vector3(extent, extent, 0f),
            new Vector3(-extent, extent, 0f)
        };

        int[] triangles = new int[] { 0, 2, 1, 0, 3, 2 };

        flatMesh.vertices = vertices;
        flatMesh.triangles = triangles;
        flatMesh.RecalculateNormals();
        flatMesh.RecalculateBounds();

        List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>();

        NavMeshBuildSource source = new NavMeshBuildSource
        {
            shape = NavMeshBuildSourceShape.Mesh,
            sourceObject = flatMesh,
            transform = Matrix4x4.identity // Координаты меша остаются чистыми
        };

        sources.Add(source);

        // 2. ВАЖНО: Разворачиваем саму структуру запекания на -90 градусов.
        // Это заставит Unity расстелить синюю сетку ровно по плоскости XY лицом к камере!
        Bounds defaultBounds = new Bounds(Vector3.zero, new Vector3(100f, 100f, 100f));
        NavMeshData data = NavMeshBuilder.BuildNavMeshData(
            surface.GetBuildSettings(),
            sources,
            defaultBounds,
            Vector3.zero,
            Quaternion.Euler(-90f, 0f, 0f) // Поворот мозгов запекальщика под 2D
        );

        surface.navMeshData = data;
        Debug.Log("[NavMesh2DBaker] Синяя 2D сетка успешно запечена в плоскости XY!");
    }
}