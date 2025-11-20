using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject[] Tetrominos;
    public float movementFrequency = 0.8f;
    public GameObject gameOverPanel; 
    public TMP_Text timerText;
    
    private float passedTime = 0;
    private float gameTime = 0;
    private GameObject currentTetromino;
    private bool isGamePaused = true;
    private bool isGameOver = false;

    void Start()
    {
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
        
        UpdateTimerDisplay();
    }

    void Update()
    {
        if (isGamePaused || isGameOver) return;

        gameTime += Time.deltaTime;
        UpdateTimerDisplay();

        passedTime += Time.deltaTime;
        if (passedTime >= movementFrequency)
        {
            passedTime -= movementFrequency;
            MoveTetromino(Vector3.down);
        }
        UserInput();
    }

    void UpdateTimerDisplay()
    {
        if (timerText != null)
        {
            int minutes = Mathf.FloorToInt(gameTime / 60f);
            int seconds = Mathf.FloorToInt(gameTime % 60f);
            timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
        }
    }

    public void PauseGame()
    {
        isGamePaused = true;
    }

    public void StartGame()
    {
        isGamePaused = false;
        isGameOver = false;
        gameTime = 0;
        UpdateTimerDisplay();
        SpawnTetromino();
    }

    public void RestartGame()
    {
        GridScript gridScript = GetComponent<GridScript>();
        for (int y = 0; y < gridScript.height; y++)
        {
            for (int x = 0; x < gridScript.width; x++)
            {
                if (gridScript.grid[x, y] != null)
                {
                    Destroy(gridScript.grid[x, y].gameObject);
                    gridScript.grid[x, y] = null;
                }
            }
        }

        if (currentTetromino != null)
        {
            Destroy(currentTetromino);
        }

        isGameOver = false;
        isGamePaused = false;
        passedTime = 0;
        gameTime = 0;
        UpdateTimerDisplay();

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }

        SpawnTetromino();
    }

    void UserInput()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            MoveTetromino(Vector3.left);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            MoveTetromino(Vector3.right);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            currentTetromino.transform.Rotate(0, 0, 90);
            if (!IsValidPosition())
            {
                currentTetromino.transform.Rotate(0, 0, -90);
            }
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            movementFrequency = 0.2f;
        }
        else
        {
            movementFrequency = 0.8f;
        }
    }

    void SpawnTetromino()
    {
        int index = Random.Range(0, Tetrominos.Length);
        currentTetromino = Instantiate(Tetrominos[index], new Vector3(5, 18, 0), Quaternion.identity);
        
        if (!IsValidPosition())
        {
            GameOver();
        }
    }

    void MoveTetromino(Vector3 direction)
    {
        currentTetromino.transform.position += direction;
        if (!IsValidPosition())
        {
            currentTetromino.transform.position -= direction;
            if (direction == Vector3.down)
            {
                GetComponent<GridScript>().UpdateGrid(currentTetromino.transform);
                CheckForLines();
                SpawnTetromino();
            }
        }
    }

    bool IsValidPosition()
    {
        return GetComponent<GridScript>().IsValidPosition(currentTetromino.transform);
    }

    void CheckForLines()
    {
        GetComponent<GridScript>().CheckForLines();
    }

    void GameOver()
    {
        isGameOver = true;
        Debug.Log("Game Over! Time: " + timerText.text); 
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);
            Debug.Log("Game Over Panel activated");
        }
        else
        {
            Debug.LogError("Game Over Panel is NULL! Please assign it in Inspector");
        }
    }
}