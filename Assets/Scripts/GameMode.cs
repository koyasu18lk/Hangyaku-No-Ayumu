using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameMode : MonoBehaviour
{
    Transform GameOverPanel;//游戏失败
    Transform StartPanel;//游戏开始
    Transform PausePanel;//游戏暂停
    public static GameMode Instance { get; private set; }   //创建公开单例
    public static bool replay = false;
    public int score = 0;
    public int highscore;

    private TMPro.TextMeshProUGUI Scores;
    private TMPro.TextMeshProUGUI HighScores;
    private TMPro.TextMeshProUGUI ScoresNow;

    //游戏开始时引用单例
    private void Awake()
    {
        Instance = this;    
    }
    // Start is called before the first frame update
    private void Start()
    {

        highscore = PlayerPrefs.GetInt("HighScore", 0);
        //找到 canvas
        GameObject canvas = GameObject.Find("Canvas");


        //------------------定义游戏开始界面-------------------------
        StartPanel = canvas.transform.Find("StartPanel");

        //检测是否为初次打开游戏
        if (replay == false)
        {
            Time.timeScale = 0f;
            StartPanel.gameObject.SetActive(true);//默认开启

        }
        else
        {
            //隐藏开始界面
            StartPanel.gameObject.SetActive(false);
        }

        //------------------定义游戏失败界面-------------------------
        GameOverPanel = canvas.transform.Find("GameOverPanel");        
        GameOverPanel.gameObject.SetActive(false);//默认关闭


        //---------------------定义暂停菜单-------------------------
        PausePanel = canvas.transform.Find("PausePanel");
        PausePanel.gameObject.SetActive(false);//默认关闭


        Transform ScoreText = GameOverPanel.Find("ScoreText");
        if(ScoreText != null)
        {
            Scores = ScoreText.GetComponent<TMPro.TextMeshProUGUI>();
        }

        Transform HighScoreText = GameOverPanel.Find("HighScoreText");
        if (HighScoreText != null)
        {
            HighScores = HighScoreText.GetComponent<TMPro.TextMeshProUGUI>();
        }

        Transform ScoreNowText = canvas.transform.Find("ScoreTextNow");
        if (ScoreNowText != null)
        {
            ScoresNow = ScoreNowText.GetComponent<TMPro.TextMeshProUGUI>();
        }


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //---------------------更新得分------------------------
    public void AddScore(int points)
    {
        score += points;
        if (highscore < score)
        {
            highscore = score;

            PlayerPrefs.SetInt("HighScore",highscore);
            PlayerPrefs.Save(); 
        }

        if (Scores != null)
            ScoresNow.text = "" + score;


    }

    //---------------------开始游戏-------------------------
    public void StartGame()
    {
        StartPanel.gameObject.SetActive(false);
        Time.timeScale = 1f;

    }

    //-------------------游戏失败-------------------------（理论上要再加入淡入，但我还没做好哈哈
    public void GameOver()
    {
        GameOverPanel.gameObject.SetActive(true);//显示失败界面
        Transform ksks = GameOverPanel.Find("ksks");
        ksks.gameObject.SetActive(false);
        Transform BOX = GameOverPanel.Find("BOX");
        BOX.gameObject.SetActive(false);
        Transform power = GameOverPanel.Find("power");
        power.gameObject.SetActive(false);
        Transform muteki = GameOverPanel.Find("muteki");
        muteki.gameObject.SetActive(false);
        Transform ohno = GameOverPanel.Find("ohno");
        ohno.gameObject.SetActive(false);
        Transform wow = GameOverPanel.Find("wow");
        wow.gameObject.SetActive(false);

        /*本局得分*/
        if (Scores != null)
            Scores.text = ""+score;
        
        /*最高分*/
        if (HighScores != null)
            HighScores.text = "" + highscore;

        if (score == highscore)
        {
            ksks.gameObject.SetActive(true);
            wow.gameObject.SetActive(true);
        }
        else
        {
            if (score < 100000)
            {
                ksks.gameObject.SetActive(true);
                ohno.gameObject.SetActive(true);
            }
            if (score < 300000 && score >= 100000)
            {
                int random = Random.Range(0, 2);
                if (random == 0)
                {
                    ksks.gameObject.SetActive(true);
                    BOX.gameObject.SetActive(true);
                }
                else
                    muteki.gameObject.SetActive(true);
            }
            if (score >= 300000)
            {
                int random = Random.Range(0, 5);
                if (random == 0)
                {
                    ksks.gameObject.SetActive(true);
                    BOX.gameObject.SetActive(true);
                }
                if (random == 1)
                    muteki.gameObject.SetActive(true);
                if (random >= 2)
                    power.gameObject.SetActive(true);
            }
        }

    }

    //------------------游戏暂停---------------------------
    public void PauseGame()
    {
        PausePanel.gameObject.SetActive(true);
        //Time.timeScale = 0f;
    }

    //------------------返回游戏--------------------------
    public void BackToPlay()
    {
        PausePanel.gameObject.SetActive(false);
        //Time.timeScale = 1f;
    }

    public void PageUp()
    {
        Transform page1 = PausePanel.Find("page1");
        page1.gameObject.SetActive(false);
 
    }
    public void PageDown()
    {
        Transform page1 = PausePanel.Find("page1");
        page1.gameObject.SetActive(true);

    }

    //-----------------重新游戏----------------------------
    public void Restart()
    { 
        score = 0;
        Time.timeScale = 1f;       
        replay = true;//判断为不显示开始界面       
        SceneManager.LoadScene("SampleScene");//重新加载场景

    }

    //----------------退出游戏------------------------------
    public void exit()
    {
        Application.Quit();
    }
}
