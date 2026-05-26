using UnityEngine;
using UnityEngine.SceneManagement;

public class StartButton : MonoBehaviour
{
    [SerializeField] private string gameSceneName = "SampleScene";

    public void OnStartButtonClicked()
    {
        if (string.IsNullOrWhiteSpace(gameSceneName))
        {
            Debug.LogError("StartButton: 场景名为空，无法加载。");
            return;
        }

        SceneManager.LoadScene(gameSceneName);
    }
}