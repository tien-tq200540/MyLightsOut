using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class HintButton : MonoBehaviour
{
    [SerializeField] protected Button button;

    private void OnEnable()
    {
        if (button != null)
        {
            button.onClick.AddListener(() =>
            {
                Debug.ClearDeveloperConsole();
                if (GridGenerator.traces.Count == 0)
                {
                    Debug.Log("Empty traces");
                    return;
                }
                Debug.Log(GridGenerator.traces.ElementAt(Random.Range(0, GridGenerator.traces.Count)));
            });
        }
    }

    private void OnDisable()
    {
        if (button != null) button.onClick.RemoveAllListeners();
    }
}
