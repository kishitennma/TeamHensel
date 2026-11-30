using System.Collections.Generic;
using UnityEngine;

public class GridLine : MonoBehaviour
{
    [SerializeField] private Grid grid;
    [SerializeField] private Camera grid_camera;

    [Header("表示範囲")]
    [SerializeField] private int startX = -10;
    [SerializeField] private int startY = -10;
    [SerializeField] private int width = 20;
    [SerializeField] private int height = 20;

    [Header("線の設定")]
    [SerializeField] private Color line_color = Color.gray;

    // 画面上での線の太さ（ピクセル）
    [SerializeField] private float line_width_pixels = 2f;

    // 作成したLineRendererを保存
    private List<LineRenderer> line_list = new List<LineRenderer>();

    private void Start()
    {
        if (grid_camera == null)
        {
            grid_camera = Camera.main;
        }

        DrawGrid();
    }

    private void LateUpdate()
    {
        Update_Line_Width();
    }

    // ズームに合わせて線の太さを調整
    private void Update_Line_Width()
    {
        if (grid_camera == null)
            return;

        // Orthographicカメラ用
        if (!grid_camera.orthographic)
            return;

        float world_width =
            grid_camera.orthographicSize * 2f
            * line_width_pixels / Screen.height;

        foreach (LineRenderer line in line_list)
        {
            if (line != null)
            {
                line.startWidth = world_width;
                line.endWidth = world_width;
            }
        }
    }

    private void DrawGrid()
    {
        GameObject gridLines = new GameObject("GridLines");
        gridLines.transform.SetParent(transform);

        // 縦線
        for (int x = startX; x <= startX + width; x++)
        {
            Vector3 start = grid.CellToWorld(
                new Vector3Int(x, startY, 0));

            Vector3 end = grid.CellToWorld(
                new Vector3Int(x, startY + height, 0));

            CreateLine(gridLines.transform, start, end);
        }

        // 横線
        for (int y = startY; y <= startY + height; y++)
        {
            Vector3 start = grid.CellToWorld(
                new Vector3Int(startX, y, 0));

            Vector3 end = grid.CellToWorld(
                new Vector3Int(startX + width, y, 0));

            CreateLine(gridLines.transform, start, end);
        }

        // 初回の線幅を設定
        Update_Line_Width();
    }

    private void CreateLine(
        Transform parent, Vector3 start, Vector3 end)
    {
        GameObject lineObject = new GameObject("GridLine");
        lineObject.transform.SetParent(parent);

        LineRenderer line =
            lineObject.AddComponent<LineRenderer>();

        line.positionCount = 2;
        line.SetPosition(0, start);
        line.SetPosition(1, end);

        line.material =
            new Material(Shader.Find("Sprites/Default"));

        line.startColor = line_color;
        line.endColor = line_color;

        line.sortingOrder = -10;

        // 管理リストに登録
        line_list.Add(line);
    }
}