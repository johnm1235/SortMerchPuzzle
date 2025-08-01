using UnityEngine;
using System.Collections.Generic;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;     // acceso rápido
    [Header("Grid")]
    [SerializeField] int columns = 4;
    [SerializeField] int rows = 6;
    [SerializeField] float cellSize = 1.1f;         // separación ligera
    [SerializeField] Transform gridRoot;            // Empty en escena

    // columna → pila de bloques (bottom-up)
    private List<Block>[] _stacks;

    void Awake()
    {
        if (Instance == null) Instance = this;
        _stacks = new List<Block>[columns];
        for (int i = 0; i < columns; i++)
            _stacks[i] = new List<Block>(rows);
    }

    /// <summary> Posición world del centro de la celda destino. </summary>
    public Vector3 GetCellWorldPos(int column, int row)
    {
        // (0,0) abajo-izquierda
        return gridRoot.position +
               new Vector3(column * cellSize, row * cellSize, 0);
    }

    /// <summary> Intenta colocar bloque; devuelve true si válido. </summary>
    public bool TryPlaceBlock(Block block, int column)
    {
        var stack = _stacks[column];
        if (stack.Count >= rows) return false; // overflow

        block.transform.position = GetCellWorldPos(column, stack.Count);
        block.LockToGrid(column);
        stack.Add(block);

        Spawner.Instance.NotifyBlockPlaced();
        // ¿Columna completa?
        if (stack.Count >= rows)
        {
            //GameManager.Instance.GameOver();
            //return false;
            ClearColumn(column);
            GameManager.Instance.AddCoins(10);
        }
        return true;
    }


    void ClearColumn(int column)
    {
        foreach (var b in _stacks[column])
            Destroy(b.gameObject);           // efecto rápido; luego partículas
        _stacks[column].Clear();
        GameManager.Instance.OnColumnCleared();
        Debug.Log($"🟢 ClearColumn {column} OK");

    }

    public bool IsOverflow(int column) => _stacks[column].Count >= rows;

    /// <summary>
    /// Convierte la coordenada X del mundo en índice de columna (0-columns-1).
    /// Devuelve -1 si está fuera del grid.
    /// </summary>
    public int WorldXToColumn(float worldX)
    {
        // Distancia horizontal desde el origen del grid
        float localX = worldX - gridRoot.position.x;

        // Redondea al múltiplo más cercano de cellSize
        int col = Mathf.RoundToInt(localX / cellSize);

        // Valida rango
        return (col >= 0 && col < columns) ? col : -1;
    }
#if UNITY_EDITOR       // solo se compila en el editor
    void OnDrawGizmos()
    {
        if (gridRoot == null) return;
        Gizmos.color = Color.white * 0.5f;              // gris clarito

        // Líneas verticales (columnas)
        for (int c = 0; c <= columns; c++)
        {
            Vector3 from = gridRoot.position + Vector3.right * c * cellSize;
            Vector3 to = from + Vector3.up * rows * cellSize;
            Gizmos.DrawLine(from, to);
        }

        // Líneas horizontales (filas)
        for (int r = 0; r <= rows; r++)
        {
            Vector3 from = gridRoot.position + Vector3.up * r * cellSize;
            Vector3 to = from + Vector3.right * columns * cellSize;
            Gizmos.DrawLine(from, to);
        }
    }
#endif


}
