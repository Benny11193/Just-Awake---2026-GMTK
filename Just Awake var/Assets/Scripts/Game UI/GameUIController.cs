using TMPro;
using UnityEngine;

public class GameUIController : MonoBehaviour
{
    [SerializeField] GameObject PausePanel;
    [SerializeField] GameObject HintPanel;
    [SerializeField] Animator HintPanelAnim;

    [Tooltip("Height Text")]
    public TextMeshProUGUI HeightText;
    public TextMeshProUGUI HeightTextShadow;
    [Tooltip("Score Text")]
    public TextMeshProUGUI ScoreText;
    public TextMeshProUGUI ScoreTextShadow;
    [Tooltip("ScorePlus Text")]
    public TextMeshProUGUI ScorePlusText;

    [Header("Animator Parameters")]
    public Animator ScoreAnim;
    public string ScoreChangeAnim;
    public Animator ScorePlusAnim;
    public string ScorePlusFadeOut;
    public Animator BloodyPanelAnim;
    public string BloodyPanelFadeOut;
    public string BloodyPanelFadeIn;
    public Animator DeployRemindAnim;
    public string DeployRemindFadeOut;
    public string CloseRemindFadeOut;

    public void PausePanelActive(bool active)
    {
        PausePanel.SetActive(active);
    }

    public void HintPanelActive(bool active)
    {
        HintPanel.SetActive(active);
    }

    public void PlayHintPanelAnimation(bool play)
    {
        if (play)
        {
            HintPanelAnim.Play("HintPanelPopIn");
        }
        else
        {
            HintPanelAnim.Play("HintPanelStaticState");
        }
    }

    public void ResetHintPanelTransform()
    {
        HintPanel.transform.eulerAngles = Vector3.zero;
        HintPanel.transform.localScale = new Vector3(0.7f, 0.7f, 1f);
    }

    public void PlayHintPanelAnimation()
    {
        HintPanelAnim.Play("HintPanelPopIn");
    }

    public void UpdateHeightText(int score)
    {
        HeightText.text = score.ToString();
		HeightTextShadow.text = score.ToString();
    }

    public void UpdateScoreText(int score)
    {
        string scoreText;
        if(score >= 1000000f)
        {
            scoreText = (score/1000000f).ToString("F1")+"M";
        }
        else if(score >= 1000f)
        {
            scoreText = (score/1000f).ToString("F1")+"k";
        }
        else
        {
            scoreText = score.ToString();
        }

        ScoreText.text = scoreText;
		ScoreTextShadow.text = scoreText;
    }

    public void UpdateScorePlusText(int score)
    {
        string scoreText = "+" + score.ToString("0");
        ScorePlusText.text = scoreText;
    }

    public void ResetScoreAnimation()
    {
        ScoreAnim.Play("New State");
    }

    public void PlayScoreChangeAnimation()
    {
        ScoreAnim.Play(ScoreChangeAnim);
    }

    public void PlayScorePlusAnimation()
    {
        ScorePlusAnim.Play(ScorePlusFadeOut);
    }

    public void PlayBloodyPanelFadeIn()
    {
        BloodyPanelAnim.Play(BloodyPanelFadeIn);
    }

    public void PlayBloodyPanelFadeOut()
    {
        BloodyPanelAnim.Play(BloodyPanelFadeOut);
    }

    public void ResetDeployRemindAnimation()
    {
        DeployRemindAnim.Play("New State");
    }

    public void PlayDeployRemindFadeOut()
    {
        DeployRemindAnim.Play(DeployRemindFadeOut);
    }

    public void PlayCloseRemindFadeOut()
    {
        DeployRemindAnim.Play(CloseRemindFadeOut);
    }
}
