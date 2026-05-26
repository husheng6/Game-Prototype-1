using UnityEngine;
using UnityEngine.SceneManagement;

public class RestartButton : MonoBehaviour
{
    [Header("场景名可按 Build Settings 调整")]
    [SerializeField] private string gameSceneName = "SampleScene";
    [SerializeField] private string homeSceneName = "StartScene";

    // 结束界面的“再来一次”
    public void OnRestartButtonClicked()
    {
        LoadSceneSafe(gameSceneName);
    }

    // 结束界面的“返回首页”
    public void OnBackHomeButtonClicked()
    {
        LoadSceneSafe(homeSceneName);
    }

    private static void LoadSceneSafe(string sceneName)
    {
        if (string.IsNullOrWhiteSpace(sceneName))
        {
            Debug.LogError("RestartButton: 场景名为空，无法加载。");
            return;
        }

        SceneManager.LoadScene(sceneName);
    }
}