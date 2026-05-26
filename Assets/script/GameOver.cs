using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameOver : MonoBehaviour
{
    [Header("可选：建议在 Inspector 里手动拖拽，避免依赖对象名")]
    [SerializeField] private TMP_Text highScoreTMP;
    [SerializeField] private TMP_Text finalScoreTMP;
    [SerializeField] private Text highScoreLegacy;
    [SerializeField] private Text finalScoreLegacy;

    private const string HighScoreKey = "HighScore";
    private static TMP_FontAsset cachedChineseTMPFont;
    private static Font cachedChineseUIFont;
    private static readonly string[] ChineseFontCandidates =
    {
        "Microsoft YaHei",
        "SimHei",
        "SimSun",
        "Arial Unicode MS"
    };

    private void Start()
    {
        SfxManager.EnsureInstance().PlayGameOver();
        RefreshResultUI();
    }

    private void RefreshResultUI()
    {
        int savedHighScore = PlayerPrefs.GetInt(HighScoreKey, 0);
        int finalScore = Basket.finalScore;
        int displayHighScore = Mathf.Max(savedHighScore, finalScore);

        if (finalScore > savedHighScore)
        {
            PlayerPrefs.SetInt(HighScoreKey, finalScore);
            PlayerPrefs.Save();
        }

        // 若未手动绑定，则按现有场景对象名兜底查找
        if (highScoreTMP == null && highScoreLegacy == null)
        {
            BindByName("HighScore", out highScoreTMP, out highScoreLegacy);
        }

        if (finalScoreTMP == null && finalScoreLegacy == null)
        {
            BindByName("FinalScore", out finalScoreTMP, out finalScoreLegacy);
        }

        SetLabel(highScoreTMP, highScoreLegacy, $"最高分: {displayHighScore}");
        SetLabel(finalScoreTMP, finalScoreLegacy, $"本局得分: {finalScore}");
    }

    private static void BindByName(string objectName, out TMP_Text tmpText, out Text legacyText)
    {
        tmpText = null;
        legacyText = null;

        // 先找激活对象（最快），找不到再全量扫描所有层级（包含同名对象/子物体文本）
        GameObject target = GameObject.Find(objectName);
        if (target != null)
        {
            tmpText = target.GetComponentInChildren<TMP_Text>(true);
            legacyText = target.GetComponentInChildren<Text>(true);
            if (tmpText != null || legacyText != null)
            {
                return;
            }
        }

        Transform[] allTransforms = Resources.FindObjectsOfTypeAll<Transform>();
        for (int i = 0; i < allTransforms.Length; i++)
        {
            Transform tf = allTransforms[i];
            if (tf == null || tf.name != objectName) continue;

            if (!tf.gameObject.scene.IsValid()) continue;

            tmpText = tf.GetComponentInChildren<TMP_Text>(true);
            legacyText = tf.GetComponentInChildren<Text>(true);
            if (tmpText != null || legacyText != null)
            {
                return;
            }
        }

        if (target == null)
        {
            Debug.LogWarning($"GameOver: 未找到对象 {objectName}");
        }
    }

    private static void SetLabel(TMP_Text tmpText, Text legacyText, string content)
    {
        if (tmpText != null)
        {
            EnsureTMPChineseSupport(tmpText);
            tmpText.text = content;
        }

        if (legacyText != null)
        {
            EnsureLegacyChineseSupport(legacyText);
            legacyText.text = content;
        }
    }

    private static void EnsureTMPChineseSupport(TMP_Text target)
    {
        if (target == null) return;

        TMP_FontAsset fontAsset = GetOrCreateChineseTMPFont();
        if (fontAsset == null) return;

        if (target.font != fontAsset)
        {
            target.font = fontAsset;
        }
    }

    private static TMP_FontAsset GetOrCreateChineseTMPFont()
    {
        if (cachedChineseTMPFont != null) return cachedChineseTMPFont;

        Font osFont = GetOrCreateChineseUIFont();
        if (osFont == null)
        {
            Debug.LogWarning("GameOver: 未找到可用中文系统字体，TMP 中文可能仍无法显示。");
            return null;
        }

        cachedChineseTMPFont = TMP_FontAsset.CreateFontAsset(
            osFont,
            90,
            9,
            UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,
            1024,
            1024,
            AtlasPopulationMode.Dynamic,
            true
        );

        return cachedChineseTMPFont;
    }

    private static void EnsureLegacyChineseSupport(Text target)
    {
        if (target == null) return;

        Font osFont = GetOrCreateChineseUIFont();
        if (osFont == null) return;
        target.font = osFont;
    }

    private static Font GetOrCreateChineseUIFont()
    {
        if (cachedChineseUIFont != null) return cachedChineseUIFont;

        for (int i = 0; i < ChineseFontCandidates.Length; i++)
        {
            string fontName = ChineseFontCandidates[i];
            Font font = Font.CreateDynamicFontFromOSFont(fontName, 32);
            if (font != null)
            {
                cachedChineseUIFont = font;
                return cachedChineseUIFont;
            }
        }

        return null;
    }
}