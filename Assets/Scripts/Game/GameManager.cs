using UnityEngine;
using UnityEngine.UI;

namespace FruitGame.Game
{
    /// <summary>
    /// 游戏管理器 - 负责分数管理、游戏状态控制
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private Text scoreText;
        [SerializeField] private Text gameOverText;
        [SerializeField] private Text restartText;

        [Header("Game Settings")]
        [SerializeField] private int scorePerSlice = 1;

        private int currentScore = 0;
        private bool isGameOver = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            currentScore = 0;
            isGameOver = false;
            UpdateScoreUI();

            if (gameOverText != null)
                gameOverText.gameObject.SetActive(false);
            if (restartText != null)
                restartText.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (isGameOver && Input.GetMouseButtonDown(0))
            {
                RestartGame();
            }
        }

        /// <summary>
        /// 增加分数
        /// </summary>
        public void AddScore()
        {
            if (isGameOver) return;

            currentScore += scorePerSlice;
            UpdateScoreUI();
        }

        /// <summary>
        /// 获取当前分数
        /// </summary>
        public int GetScore()
        {
            return currentScore;
        }

        /// <summary>
        /// 游戏结束
        /// </summary>
        public void GameOver()
        {
            if (isGameOver) return;

            isGameOver = true;

            if (gameOverText != null)
                gameOverText.gameObject.SetActive(true);
            if (restartText != null)
                restartText.gameObject.SetActive(true);
        }

        /// <summary>
        /// 重新开始游戏
        /// </summary>
        private void RestartGame()
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }

        /// <summary>
        /// 更新分数UI
        /// </summary>
        private void UpdateScoreUI()
        {
            if (scoreText != null)
            {
                scoreText.text = "Score: " + currentScore;
            }
        }
    }
}
