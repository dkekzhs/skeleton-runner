using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    public GameObject exitPannel;
    public TextMeshProUGUI title;
    public Button rankingButton;



    void Start()
    {
        rankingButton.onClick.AddListener(LeaderBoardManager.instance.ShowSpecificLeaderboard);
        exitPannel.SetActive(false);
        title.text = "종료하시겠습니까?";
    }
    public void GameExit()
    {
        exitPannel.SetActive(true);
    }

    public void GameExitSumbit()
    {
        #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
        #else
                                    Application.Quit();
        #endif
    }

    public void GameExitCnacel()
    {
        exitPannel.SetActive(false);
    }

}
