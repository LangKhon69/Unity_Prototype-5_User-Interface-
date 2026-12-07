using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagerX : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject titleScreen;
    public TextMeshProUGUI countDownText;
    public List<GameObject> targetPrefabs;
    public GameObject gameOverScreen;

    private float currCountdownValue;//Biến thời gian được theo dõi suốt quá trình cập nhật
    private int score;
    private float spawnRate = 1.5f;
    public bool isGameActive;

    
    // Start the game, remove title screen, reset score, and adjust spawnRate based on difficulty button clicked
    public void StartGame(int difficulty)
    {
        spawnRate /= difficulty;
        isGameActive = true;
        StartCoroutine(SpawnTarget());
        StartCoroutine(StartCountDown());
        score = 0;
        UpdateScore(0);
        titleScreen.SetActive(false);
    }

    // While game is active spawn a random target
    IEnumerator SpawnTarget()
    {
        while (isGameActive)
        {
            yield return new WaitForSeconds(spawnRate);
            int index = Random.Range(0, targetPrefabs.Count);

            if (isGameActive)
            {
                Instantiate(targetPrefabs[index]);
            }
            
        }
    }
    //gán tham số cho biến curr và kiểm tra nếu thời gian hiện tại > 0 thì cập nhật và đợi 1s -> -1 :
    IEnumerator StartCountDown(int countDownValue = 60)
    {
        currCountdownValue = countDownValue;
        while (currCountdownValue > 0)
        {
            countDownText.text = "Time : "+ currCountdownValue;
            yield return new WaitForSeconds(1.0f);
            currCountdownValue--;
        }
    }

    // Update score with value from target clicked
    public void UpdateScore(int scoreToAdd)
    {
        score += scoreToAdd;
        scoreText.text = "Score: "+score;
    }

    // Stop game, bring up game over text and restart button
    public void GameOver()
    {
        gameOverScreen.gameObject.SetActive(true);
        StopAllCoroutines();
        isGameActive = false;
    }

    // Restart game by reloading the scene
    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

}
