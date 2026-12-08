using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
public class GameManager : MonoBehaviour
{
    public TextMeshProUGUI countDownText;
    public GameObject titleScreen;
    public GameObject gameOverScreen;
    public TextMeshProUGUI scoreText; //Khai báo biến tham chiếu đến G.O Text Mesh trong Scene View -> Điều chỉnh thuộc tính thông qua Scripts
    public List<GameObject> targets;

    private float spawnRate = 1.0f;
    private int score; //Biến lưu trữ điểm hiển thị thông qua Text Mesh pro
    public bool isGameActive; //Biến kiểm tra game Over hay chưa để tắt các hoạt động khác 

    private Coroutine spawnCoroutine;
    private float currCountDown;


    void Start()
    {

    }

    public IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(spawnRate);
            int index = Random.Range(0, targets.Count);

            if (isGameActive) 
            { 
                Instantiate(targets[index]); 
            }
            
        }

    }
    private IEnumerator StartCountDown(int countDownValue = 10)
    {
        currCountDown = countDownValue;
        while (currCountDown >= 0)
        {
            countDownText.text = "Time: " + currCountDown;
            if(currCountDown != 0) 
            {
                yield return new WaitForSeconds(1.0f);                
            }
            currCountDown--;
        }
        GameOver();
    }
    //Hàm tính toán diểm hiển thị trên giao diện : 
    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: " + score;
    }
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void StartGame(int difficulty)
    {
        spawnRate /= difficulty;
        isGameActive = true;
        score = 0;
        spawnCoroutine = StartCoroutine(SpawnTarget());
        StartCoroutine(StartCountDown());
        UpdateScore(0);
        titleScreen.gameObject.SetActive(false);
    }
    public void GameOver()
    {
        isGameActive = false;
        gameOverScreen.SetActive(true);
        StopAllCoroutines();
    }
}
