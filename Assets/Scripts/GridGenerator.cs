using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class GridGenerator : MonoBehaviour
{
    public static GridGenerator Instance;

    [SerializeField] protected int rows = 3;
    [SerializeField] protected int cols = 5;
    [SerializeField] protected float cellHeight = 1f;
    [SerializeField] protected float cellWidth = 1f;
    [SerializeField] protected float spacing = 1.5f;
    [SerializeField] protected LightTrigger prefab;
    public static HashSet<(int, int)> traces = new();
    protected LightTrigger[,] lightArrs;
    protected int[,] lightStates;
    public Transform holder;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        lightArrs = new LightTrigger[rows, cols];
        lightStates = new int[rows, cols];
        GenerateGrid(rows, cols);
        traces.Clear();

        //random level
        int randRow, randCol;
        for (int i = 0; i < 3; i++)
        {
            randRow = Random.Range(0, rows);
            randCol = Random.Range(0, cols);
            Press(randRow, randCol);
        }
    }

    protected virtual void GenerateGrid(int rows, int cols)
    {
        Vector2 spawnPos;
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                spawnPos.y = (i - 1) * (cellHeight + spacing) / 2f;
                spawnPos.x = (j - 1) * (cellWidth + spacing) / 2f;
                lightArrs[i, j] = Instantiate(prefab, spawnPos, Quaternion.identity);
                lightArrs[i, j].transform.SetParent(holder);
                lightArrs[i, j].rowIndex = i;
                lightArrs[i, j].columnIndex = j;
                lightStates[i, j] = 1;
            }
        }
    }

    public virtual void Press(int rowIndex, int colIndex)
    {
        ChangeLightStateAt(rowIndex, colIndex);

        if (rowIndex - 1 >= 0) ChangeLightStateAt(rowIndex - 1, colIndex);
        if (rowIndex + 1 < rows) ChangeLightStateAt(rowIndex + 1, colIndex);
        if (colIndex - 1  >= 0) ChangeLightStateAt(rowIndex, colIndex - 1);
        if (colIndex + 1 < cols) ChangeLightStateAt(rowIndex, colIndex + 1);

        var newStep = (rowIndex, colIndex);
        if (traces.Count > 0)
        {
            if (!traces.Contains(newStep)) traces.Add(newStep);
            else traces.Remove(newStep);
        } else traces.Add(newStep);
    }

    protected virtual void ChangeLightStateAt(int rowIndex, int colIndex)
    {
        lightStates[rowIndex, colIndex] = 1 - lightStates[rowIndex, colIndex];
        lightArrs[rowIndex, colIndex].TriggerLight();
    }
}
