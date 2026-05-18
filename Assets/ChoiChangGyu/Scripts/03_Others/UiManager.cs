using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{
    private static UiManager instance;
    public static UiManager Instance
        { get { return instance; } }

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);

        Time.timeScale = 1.0f;
    }

    [SerializeField]
    private GameObject gamoverPannel;

    [SerializeField]
    private TextMeshProUGUI timeResult;
    [SerializeField]
    private GameObject clearPannel;
    [SerializeField]
    private TextMeshProUGUI countResult;





    [SerializeField]
    private TextMeshProUGUI timeText;
    
    public TextMeshProUGUI curActiveCharacter;
    private float currentTime=60f;
    public float CurTime
    { get { return  currentTime; } }


    

    public void curActiveCountUpdate(int _count)
    {
        if(_count<0)
            _count = 0;
        curActiveCharacter.text = "CurCount:"+ _count.ToString()+" (Max:100)";
    }
    private void Update()
    {
        currentTime-=Time.deltaTime;

        int ceilSeconds = Mathf.CeilToInt(currentTime);

        timeText.text = "Time:"+ceilSeconds.ToString();

        if(ceilSeconds<=0)
        {
            GameClear();
        }
    }

    public void ShowResult()
    {
        gamoverPannel.SetActive(true);
        int ceilSeconds = Mathf.CeilToInt(currentTime);
        timeResult.text = "Remain time:" + ceilSeconds.ToString();
    }

    public void Restart()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        
    }

    public void ToMainMenu()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("MainMenu");
    }

    private void GameClear()
    {
        Time.timeScale = 0f;
        clearPannel.SetActive(true);
        countResult.text = "Your swarm numbers:"+Players.Instance.ActiveCharacterCount.ToString();

    }

}
