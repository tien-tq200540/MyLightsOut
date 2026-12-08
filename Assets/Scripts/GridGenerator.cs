using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    [SerializeField] protected float cellHeight = 1f;
    [SerializeField] protected float cellWidth = 1f;
    [SerializeField] protected float spacing = 1.5f;
    [SerializeField] protected LightTrigger prefab;

    public virtual void GenerateGrid(int rows, int cols, LightTrigger[,] lightArrs, Transform holder)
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
            }
        }
    }
}
