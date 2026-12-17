using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


public class GridMacineplacer : MonoBehaviour
{
    [SerializeField] private Base baseManager;

    [Header("配置に必要な設定")]
    [SerializeField] private GridSystem grid_system;

    //選択しているPrefab
    private GameObject selected_prefab;

    [Header("配置できる機械")]
    [SerializeField]
    private List<GameObject> machine_prefabs = new List<GameObject>();


    // 配置済みのマスと機械を記録
    private Dictionary<Vector2Int, GameObject> placed_machines =
        new Dictionary<Vector2Int, GameObject>();

    private EXshopGrid gridsystem;

    // 配置モードか撤去モードか
    private bool isRemovalMode = false;

    // 選択中の機械の回転角度
    private int selected_rotation = 0;

    private Camera main_camera;

    // 移動中の機械
    private GameObject moving_machine;

    // 移動前のマス
    private Vector2Int original_cell;

    // ドラッグ中かどうか
    private bool isDragging = false;

    // 設置プレビュー用
    private GameObject preview_object;
    private SpriteRenderer[] preview_renderers;

    // 機械ごとの左下の配置マスを記録
    private Dictionary<GameObject, Vector2Int> machine_start_cells =
        new Dictionary<GameObject, Vector2Int>();

    // ドラッグ開始時のクリック位置と機械の左下の差
    private Vector2Int drag_cell_offset;

    public void SetGridSystem(EXshopGrid grid)
    {
        gridsystem = grid;
    }

    //MachineBaseを取得
    private Machine_Base GetMachineBase(GameObject machine)
    {
        Machine_Base machine_base = machine.GetComponent<Machine_Base>();

        if (machine_base == null)
        {
            Debug.LogError(
                $"{machine.name} に MachineBase がありません。"
            );
        }

        return machine_base;
    }

    // 選択中の機械の回転後サイズを取得
    private Vector2Int GetSelectedRotatedSize()
    {
        Machine_Base machineBase = GetMachineBase(selected_prefab);

        if (machineBase == null)
        {
            return Vector2Int.zero;
        }

        int width = machineBase.Width;
        int height = machineBase.Height;

        // 90度または270度なら縦横を入れ替える
        if (selected_rotation == 90 || selected_rotation == 270)
        {
            return new Vector2Int(height, width);
        }

        return new Vector2Int(width, height);
    }

    private void Awake()
    {
        main_camera = Camera.main;

        if (main_camera == null)
        {
            Debug.LogError(
                "MainCameraタグのカメラが見つかりません。"
            );
        }
    }

    private void Update()
    {
        if (main_camera == null ||grid_system == null )
        {
            return;
        }

        // プレビューの位置を更新
        if (selected_prefab != null && !isDragging)
        {
            UpdatePreview();
        }
        // 右クリックで選択解除
        if (Input.GetMouseButtonDown(1))
        {
            selected_prefab = null;
            if (preview_object != null)
            {
                Destroy(preview_object);
                preview_object = null;
                preview_renderers = null;
            }
            Debug.Log("選択解除");
            return;
        }


        // 左クリックしたとき
        if (Input.GetMouseButtonDown(0))
        {

            if (EventSystem.current != null)
            {
                bool isUI = EventSystem.current.IsPointerOverGameObject();

                //Debug.Log("UI判定：" + isUI);

                if (isUI)
                {
                    //Debug.Log("UI上なので配置を中止");
                    return;
                }
            }

            //Uiクリック時は配置しない
            //if(EventSystem.current!=null&&EventSystem.current.IsPointerOverGameObject())
            //{
            //    return;

            //}


            if (isRemovalMode)
            {
                RemoveMachine();
            }
            else
            {
                Vector2Int cell = GetMouseCellPosition();

                // 既存機械があればドラッグ
                if (placed_machines.ContainsKey(cell))
                {
                    StartDragging();
                }
                // 空いていれば選択中の機械を配置
                else if (selected_prefab != null)
                {
                    PlaceMachine();
                }
            }
        }
        // ドラッグ中
        if (isDragging)
        {
            UpdateDragging();

            // 左クリックを離した
            if (Input.GetMouseButtonUp(0))
            {
                EndDragging();
            }
        }

        // Rキーで機械を回転
        if (Input.GetKeyDown(KeyCode.R))
        {
            if (selected_prefab != null && !isDragging)
            {
                selected_rotation = (selected_rotation + 90) % 360;

                if (preview_object != null)
                {
                    preview_object.transform.rotation =
                        Quaternion.Euler(0, 0, -selected_rotation);
                }

                Debug.Log("機械を回転：" + selected_rotation);
            }
        }
    }

    // 配置モード
    public void SetPlacementMode()
    {
        isRemovalMode = false;

        Debug.Log("配置モードに切り替えました。");
    }

    //撤去モード
    public void SetRemovalMode()
    {
        isRemovalMode = true;
        selected_prefab = null;

        if (preview_object != null)
        {
            Destroy(preview_object);
            preview_object = null;
            preview_renderers = null;
        }

        Debug.Log("撤去モードに切り替えました。");
    }

    // 設置プレビューを作成
    private void CreatePreview()
    {
        if (preview_object != null)
        {
            Destroy(preview_object);
        }

        preview_object = Instantiate(selected_prefab);

        preview_object.transform.rotation =
         Quaternion.Euler(0, 0, -selected_rotation);

        // SpriteRendererを取得
        preview_renderers =
            preview_object.GetComponentsInChildren<SpriteRenderer>();

        // プレビュー側のスクリプトを停止
        MonoBehaviour[] scripts =
            preview_object.GetComponentsInChildren<MonoBehaviour>();

        foreach (MonoBehaviour script in scripts)
        {
            script.enabled = false;
        }

        // Colliderを無効化
        Collider2D[] colliders =
            preview_object.GetComponentsInChildren<Collider2D>();

        foreach (Collider2D col in colliders)
        {
            col.enabled = false;
        }

        // 半透明にする
        SetPreviewColor();
    }

    // プレビューを半透明にする
    private void SetPreviewColor()
    {
        if (preview_renderers == null)
        {
            return;
        }

        Color color = Color.white;
        color.a = 0.4f;

        foreach (SpriteRenderer sprite in preview_renderers)
        {
            sprite.color = color;
        }
    }


    // 設置可能か確認
    private bool CanPlaceMachine(Vector2Int cellPosition)
    {
        Vector2Int rotatedSize = GetSelectedRotatedSize();

        int width = rotatedSize.x;
        int height = rotatedSize.y;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int checkCell =
                    cellPosition + new Vector2Int(x, y);

                if (placed_machines.ContainsKey(checkCell))
                {
                    return false;
                }
            }
        }

        return true;
    }    // プレビューの位置を更新
    private void UpdatePreview()
    {
        if (preview_object == null || selected_prefab == null)
        {
            return;
        }

        Vector2Int cellPosition = GetMouseCellPosition();

        Machine_Base machine_base = GetMachineBase(selected_prefab);

        if (machine_base == null)
        {
            return;
        }

        Vector2Int rotatedSize = GetSelectedRotatedSize();

        int width = rotatedSize.x;
        int height = rotatedSize.y;
        Vector3 worldPosition =
            grid_system.CellToWorldCenter(cellPosition);

        worldPosition += new Vector3(
            (width - 1) * 0.5f,
            (height - 1) * 0.5f,
            0
        );

        preview_object.transform.position = worldPosition;

        // 設置できない場所ではプレビューを隠す
        bool canPlace = CanPlaceMachine(cellPosition);

        foreach (SpriteRenderer sprite in preview_renderers)
        {
            sprite.enabled = canPlace;
        }
    }

    public void SelectMachine(int prefabIndex)
    {
        if (prefabIndex < 0 || prefabIndex >= machine_prefabs.Count)
        {
            Debug.LogWarning("機械の番号が正しくありません。");
            return;
        }

        GameObject prefab = machine_prefabs[prefabIndex];

        if (prefab == null)
        {
            Debug.LogWarning("選択したPrefabが設定されていません。");
            return;
        }

        // 古いプレビューを削除
        if (preview_object != null)
        {
            Destroy(preview_object);
            preview_object = null;
            preview_renderers = null;
        }

        // プレハブ選択
        selected_prefab = machine_prefabs[prefabIndex];

        Debug.Log("購入しました！");

        selected_rotation = 0;
        selected_prefab = prefab;
        isRemovalMode = false;

        CreatePreview();

        Debug.Log($"機械:{selected_prefab.name}");
    }

    // 機械を撤去
    private void RemoveMachine()
    {

        // クリックしたマスを取得
        Vector2Int cellPosition = GetMouseCellPosition();

        if (!placed_machines.TryGetValue(
              cellPosition, out GameObject machine))
        {
            Debug.Log("このマスには機械がありません");
            return;
        }

        // すべての占有マスを解放
        UnRegisterMachine(machine);

        // 機械を削除
        Destroy(machine);

        Debug.Log($"機械を撤去しました: {cellPosition}");

    }


    private void PlaceMachine()
    {
        if (selected_prefab == null)
        {
            return;
        }

        // MachineBaseTestからサイズを取得
        Machine_Base machine_base = GetMachineBase(selected_prefab);

        if (machine_base == null)
        {
            return;
        }

        Vector2Int rotatedSize = GetSelectedRotatedSize();

        int width = rotatedSize.x;
        int height = rotatedSize.y;        // クリックしたマスを取得

        Vector2Int cellPosition = GetMouseCellPosition();

        // 配置予定の全マスを確認
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int checkCell = cellPosition
                    + new Vector2Int(x, y);

                if (placed_machines.ContainsKey(checkCell))
                {
                    Debug.Log("この範囲には配置できません");
                    return;
                }
            }
        }

        // 機会をできるか確認
        if (!baseManager.TrySpendMoney(machine_base.PurchasePrice))
        {
            Debug.Log("お金が足りません！");
            return;
        }


        // 機械の中心位置を計算
        Vector3 spawnPosition =
            grid_system.CellToWorldCenter(cellPosition);

        spawnPosition += new Vector3(
            (width - 1) * 0.5f,
            (height - 1) * 0.5f,
            0
        );

        // 機械を生成
        GameObject newMachine = Instantiate(
            selected_prefab,
            spawnPosition,
            Quaternion.identity
        );

        Machine_Base new_machine_base = GetMachineBase(newMachine);

        for (int i = 0; i < selected_rotation / 90; i++)
        {
            new_machine_base.Machine_Rotate();
        }

        new_machine_base.Set_GridPos(cellPosition);
        new_machine_base.SetGridSystem(this);
        // 占有マスと配置位置を登録
        RegisterMachine(newMachine, cellPosition);
        Debug.Log($"{selected_prefab.name}を配置しました: {cellPosition}");

    }

    // マウス位置からグリッドのマスを取得
    private Vector2Int GetMouseCellPosition()
    {
        Vector3 mousePosition = Input.mousePosition;

        // Z=0の平面までの距離
        mousePosition.z = -main_camera.transform.position.z;

        // スクリーン座標をワールド座標に変換
        Vector3 worldPosition =
            main_camera.ScreenToWorldPoint(mousePosition);

        return grid_system.WorldToCell(worldPosition);
    }
    //ドラッグ開始距離
    private void StartDragging()
    {
        Vector2Int cell = GetMouseCellPosition();

        if (!placed_machines.TryGetValue(
            cell, out GameObject machine))
        {
            return;
        }

        if (!machine_start_cells.TryGetValue(
               machine, out Vector2Int startCell))
        {
            Debug.LogError("機械の配置位置が見つかりません");
            return;
        }

        moving_machine = machine;
        original_cell = startCell;

        // クリックしたマスと機械の左下の差を保存
        drag_cell_offset = cell - startCell;

        // 元の占有マスをすべて解除
        UnRegisterMachine(machine);

        isDragging = true;

        Debug.Log("機械を移動します");
    }
    //ドラッグ中の処理
    private void UpdateDragging()
    {
        Vector2Int mouseCell = GetMouseCellPosition();

        Vector2Int newStartCell = mouseCell - drag_cell_offset;

        Machine_Base machine_base = GetMachineBase(moving_machine);

        if (machine_base == null)
        {
            return;
        }

        Vector2Int rotatedSize = machine_base.Get_Rotate_Size();

        Vector3 worldPosition =
            grid_system.CellToWorldCenter(newStartCell);

        worldPosition += new Vector3(
            (rotatedSize.x - 1) * 0.5f,
            (rotatedSize.y - 1) * 0.5f,
            0
        );
        moving_machine.transform.position = worldPosition;
    }
    //ドラッグ終了時の処理


    private void EndDragging()
    {
        Vector2Int mouseCell = GetMouseCellPosition();

        // 機械の左下のマス
        Vector2Int newStartCell = mouseCell - drag_cell_offset;

        Machine_Base machine_base = GetMachineBase(moving_machine);

        if (machine_base == null)
        {
            return;
        }

        Vector2Int rotatedSize = machine_base.Get_Rotate_Size();

        int width = rotatedSize.x;
        int height = rotatedSize.y;
        bool canMove = true;

        // 移動先の全マスを確認
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int cell = newStartCell
                    + new Vector2Int(x, y);

                if (placed_machines.ContainsKey(cell))
                {
                    canMove = false;
                    break;
                }
            }

            if (!canMove)
            {
                break;
            }
        }

        if (canMove)
        {
            // 新しい位置に移動
            Vector3 worldPosition =
                grid_system.CellToWorldCenter(newStartCell);

            worldPosition += new Vector3(
                (width - 1) * 0.5f,
                (height - 1) * 0.5f,
                0
            );

            moving_machine.transform.position = worldPosition;

            // Machine_Baseのグリッド座標も更新
            machine_base.Set_GridPos(newStartCell);

            // 新しい占有マスを登録
            RegisterMachine(moving_machine, newStartCell);

            Debug.Log("機械を移動しました");
        }
        else
        {
            // 移動できない場合は元の位置に戻す
            Vector3 worldPosition =
                grid_system.CellToWorldCenter(original_cell);

            worldPosition += new Vector3(
                (width - 1) * 0.5f,
                (height - 1) * 0.5f,
                0
            );

            moving_machine.transform.position = worldPosition;

            RegisterMachine(moving_machine, original_cell);

            Debug.Log("移動先に機械があります");
        }

        moving_machine = null;
        isDragging = false;
    }


    // 機械をグリッドに登録する
    private void RegisterMachine(
        GameObject machine, Vector2Int startCell)
    {
        Machine_Base machineBase = GetMachineBase(machine);

        if (machineBase == null)
        {
            return;
        }

        // 回転後のサイズを取得
        Vector2Int rotatedSize = machineBase.Get_Rotate_Size();

        int width = rotatedSize.x;
        int height = rotatedSize.y;

        Debug.Log($"{machine.name} / Width={width} / Height={height}");

        machine_start_cells[machine] = startCell;

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector2Int cell = startCell
                    + new Vector2Int(x, y);

                placed_machines[cell] = machine;

                Debug.Log($"機械登録：{machine.name} / 座標：{cell}");
            }
        }
    }
    //登録した機械を解除する
    private void UnRegisterMachine(GameObject machine)
    {
        if (!machine_start_cells.TryGetValue(
            machine, out Vector2Int startCell))
        {
            return;
        }

        Machine_Base machineBase = GetMachineBase(machine);

        if (machineBase == null)
        {
            return;
        }

        Vector2Int rotatedSize = machineBase.Get_Rotate_Size();

        for (int x = 0; x < rotatedSize.x; x++)
        {
            for (int y = 0; y < rotatedSize.y; y++)
            {
                Vector2Int cell = startCell
                    + new Vector2Int(x, y);

                // この機械自身の登録だけを解除
                if (placed_machines.TryGetValue(
                    cell, out GameObject registeredMachine)
                    && registeredMachine == machine)
                {
                    placed_machines.Remove(cell);
                }
            }
        }

        machine_start_cells.Remove(machine);
    }


    //---------------------------------------------------------------------------------------------
    //---------------------------------------------------------------------------------------------
    //ほかのスクリプトでの呼び出し
    //Vector3Int bottomLeft = placer.GetMachineBottomLeftCell(targetMachine);


    //左下のマスを取得
    public Vector2Int GetMachineBottomLeftCell(GameObject machine)
    {
        if (machine_start_cells.TryGetValue(machine, out Vector2Int cell))
        {
            return cell;
        }

        Debug.LogError("機械の配置座標が見つかりません");
        return Vector2Int.zero;
    }




// 指定したマスにオブジェクト(機械)があるか
public bool HasObjectAt(Vector2Int cell)
    {
        return placed_machines.TryGetValue(cell, out GameObject obj)
               && obj != null;
    }
    /*  if (placer.HasObjectAt(pos))
    //{
    //    Debug.Log("オブジェクトがあります");
    //}
    //else
    //{
    //    Debug.Log("オブジェクトはありません");
    }*/




    // 指定したマスのオブジェクト(機械)を取得
    public GameObject GetObjectAt(Vector2Int cell)
    {
        if (placed_machines.TryGetValue(cell, out GameObject obj))
        {
            Debug.Log($"座標：{cell} / オブジェクト：{obj.name}");
            return obj;
        }

        return null;
    }
    /*
     GameObject obj = placer.GetObjectAt(pos);

    if (obj != null)
    {
        Debug.Log("オブジェクト名：" + obj.name);
    }
    */


    // 指定したマスのオブジェクトについているスクリプトを取得
    public T GetComponentAt<T>(Vector2Int cell) where T : Component
    {
        GameObject obj = GetObjectAt(cell);

        if (obj == null)
        {
            Debug.Log($"座標 {cell} にオブジェクトが登録されていません");
            return null;
        }

        return obj.GetComponent<T>();
    }


    //俺が追加した
    // 外部から機械をグリッドに登録
    public void RegisterExternalMachine(
        GameObject machine, Vector2Int startCell)
    {
        Machine_Base machineBase = GetMachineBase(machine);

        if (machineBase == null) return;

        machineBase.Set_GridPos(startCell);
        machineBase.SetGridSystem(this);

        RegisterMachine(machine, startCell);
    }

    // 外部から機械の登録を解除
    public void UnregisterExternalMachine(GameObject machine)
    {
        UnRegisterMachine(machine);
    }
}
