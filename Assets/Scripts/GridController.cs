using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

public class GridController : MonoBehaviour
{
    public static GridController Instance;

    [SerializeField] protected int rows = 3;
    [SerializeField] protected int cols = 5;
    public static HashSet<(int, int)> traces = new();
    protected LightTrigger[,] lightArrs;
    protected int[,] lightStates;
    public Transform holder;
    public GridGenerator gridGenerator;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        lightArrs = new LightTrigger[rows, cols];
        lightStates = new int[rows, cols];
        MemoryMarshal.CreateSpan(ref lightStates[0, 0], lightStates.Length).Fill(1);
        gridGenerator.GenerateGrid(rows, cols, lightArrs, holder);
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
