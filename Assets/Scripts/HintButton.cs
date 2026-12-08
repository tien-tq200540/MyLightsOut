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
                if (GridController.traces.Count == 0)
                {
                    Debug.Log("Empty traces");
                    return;
                }
                Debug.Log(GridController.traces.ElementAt(Random.Range(0, GridController.traces.Count)));
            });
        }
    }

    private void OnDisable()
    {
        if (button != null) button.onClick.RemoveAllListeners();
    }
}
