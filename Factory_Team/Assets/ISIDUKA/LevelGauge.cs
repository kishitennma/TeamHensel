using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LevelGauge : MonoBehaviour
{
    [SerializeField] private Base baseManager;

    [SerializeField] private Image gaugeImage;

    [SerializeField] private TextMeshProUGUI levelText;

    private void Update()
    {
        if (baseManager == null || gaugeImage == null)
            return;

        // ゲージの進行度を取得
        float progress = baseManager.GetLevelProgress();

        // 円形ゲージに反映
        gaugeImage.fillAmount = progress;

        // レベル表示
        if (levelText != null)
        {
            levelText.text = "Lv." + baseManager.GetLevel();
        }
    }
}