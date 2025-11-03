using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using DG.Tweening;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("References")]
    public CubeMatrix playerCube;
    public IncomingCubeController incomingCube;

    [Header("Prefabs")]
    public GameObject incomingCubePrefab;
    public GameObject cubePrefab;
    public GameObject deleteParticlePrefab;

    [Header("Settings")]
    public float baseApproachDuration = 4f;
    public float distance = 18f;

    [Header("UI Elements (Assigned in Inspector)")]
    [SerializeField] private Button playButton;
    [SerializeField] private Button retryButton;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text highScoreText;
    [SerializeField] private TMP_Text gameOverText;

    [Header("Audio Settings")]
    [SerializeField] private AudioSource audioSource;      
    [SerializeField] private TMP_Text audioButtonText;     // Text inside the audio toggle button
    [SerializeField] private Button audioToggleButton;     // // The actual audio toggle button
    [SerializeField] private Image audioButtonImage;
    public Sprite audioOnIcon;
    public Sprite audioOffIcon;
    //private bool isAudioOn = true; 
    [SerializeField] private AudioClip buttonClickClip;
    [SerializeField] private AudioClip levelPassedClip;
    [SerializeField] private AudioClip levelFailedClip;
    [SerializeField] private AudioClip backgroundMusicClip;
    [SerializeField] private AudioClip deleteCubeClip;     

    private bool isAudioOn = true;

    private bool[,] incomingPattern;
    private int maxDeletions;
    private int currentDeletions;
    private bool levelActive = false;
    private int currentLevel = 1;
    private int score = 0;
    private int highScore = 0;

    // LIFECYCLE
    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        //  Use AudioSource on Main Camera 
        GameObject cam = Camera.main.gameObject;
        audioSource = cam.GetComponent<AudioSource>();
        if (audioSource == null)
            audioSource = cam.AddComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;

        if (backgroundMusicClip != null)
        {
            audioSource.clip = backgroundMusicClip;
            audioSource.loop = true;
            audioSource.Play();
        }
        UpdateAudioButtonIcon();
    }

    private void Start()
    {
        SetupUIButtons();
        LoadHighScore();
        highScore = PlayerPrefs.GetInt("Best Score", highScore);
        UpdateHighScore();
        ShowStartUI();
    }

    // UI 
    private void SetupUIButtons()
    {
        playButton.onClick.AddListener(() =>
        {
            PlaySound(buttonClickClip);
            StartGame();
        });

        retryButton.onClick.AddListener(() =>
        {
            PlaySound(buttonClickClip);
            RestartGame();
        });

        if (audioToggleButton != null)
            audioToggleButton.onClick.AddListener(ToggleAudio);
    }

    private void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("BestScore", 0);
        Debug.Log("📂 Loaded BestScore: " + highScore);
    }

    private void SaveHighScore()
    {
        PlayerPrefs.SetInt("BestScore", highScore);
        PlayerPrefs.Save();
        Debug.Log("💾 Saved BestScore: " + highScore);
    }

    private void UpdateHighScore()
    {
        if (highScoreText != null)
            highScoreText.text = $"Best Score: {highScore}";
    }

    private void ShowStartUI()
    {
        playButton.gameObject.SetActive(true);
        retryButton.gameObject.SetActive(false);
        titleText.gameObject.SetActive(true);
        scoreText.gameObject.SetActive(false);
        gameOverText.gameObject.SetActive(false);
        highScoreText.gameObject.SetActive(true);

        UpdateHighScore();
        //UpdateAudioButtonText();
    }

    private void ShowGameplayUI()
    {
        playButton.gameObject.SetActive(false);
        retryButton.gameObject.SetActive(false);
        titleText.gameObject.SetActive(false);
        scoreText.gameObject.SetActive(true);
        highScoreText.gameObject.SetActive(false);
        gameOverText.gameObject.SetActive(false);

        // RectTransform scoreRect = scoreText.GetComponent<RectTransform>();
        // scoreRect.anchoredPosition = new Vector2(-856f, 400f);
        // scoreRect.localScale = Vector3.one;
    }

    private void ShowRetryUI()
    {
        playButton.gameObject.SetActive(false);
        retryButton.gameObject.SetActive(true);
        titleText.gameObject.SetActive(false);
        scoreText.gameObject.SetActive(true);
        highScoreText.gameObject.SetActive(true);
        gameOverText.gameObject.SetActive(true);

        UpdateHighScore();
    }

    private void UpdateScore(int newScore)
    {
        scoreText.text = $"Score: {newScore}";
        if (newScore > highScore)
        {
            highScore = newScore;
            SaveHighScore();
            UpdateHighScore();
            Debug.Log($"🏆 New High Score: {highScore}!");
        }
    }

    // GAME FLOW 
    public void StartGame()
    {
        score = 0;
        currentLevel = 1;
        UpdateScore(score);
        ShowGameplayUI();
        StartLevel(currentLevel);
    }

    public void RestartGame()
    {
        score = 0;
        currentLevel = 1;
        UpdateScore(score);
        ShowGameplayUI();
        StartLevel(currentLevel);
        UpdateHighScore();
    }

    //  GAMEPLAY LOGIC 
    private void StartLevel(int level)
    {
        int gridSize;
        if (level <= 4) gridSize = 2;
        else if (level <= 12) gridSize = 3;
        else gridSize = Mathf.Clamp(3 + ((level - 12) / 3), 3, 4);

        float speed = Mathf.Min(baseApproachDuration + (level * 0.2f), 15f);
        Debug.Log($"Starting Level {level} — Grid {gridSize}x{gridSize}, Speed {speed}");

        playerCube.cubePrefab = cubePrefab;
        playerCube.BuildMatrix(gridSize);

        incomingCube.Setup(
            gridSize,
            incomingCubePrefab,
            start: new Vector3(0, 0, distance),
            end: new Vector3(0, 0, 0)
        );

        PreparePattern(gridSize);
        StartCoroutine(incomingCube.MoveTowardPlayer(speed));
        levelActive = true;
    }

    private void PreparePattern(int size)
    {
        incomingPattern = new bool[size, size];
        maxDeletions = 0;
        currentDeletions = 0;

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                bool incomingActive = incomingCube.cubeMatrix.GetCubeActive(x, y);
                incomingPattern[x, y] = incomingActive;
                if (incomingActive)
                    maxDeletions++;
            }
        }
        Debug.Log($"Player can delete up to {maxDeletions} cubes");
    }

    public void OnPlayerDelete(Vector3Int index)
    {
        if (!levelActive) return;
        if (currentDeletions >= maxDeletions)
        {
            Debug.Log(" Can't delete more cubes!");
            playerCube.cubes[index.x, index.y].SetState(true);
            return;
        }

        currentDeletions++;
        Debug.Log($" Deleted {currentDeletions}/{maxDeletions}");

        // Play delete sound
        PlaySound(deleteCubeClip);

        if (deleteParticlePrefab != null)
        {
            Vector3 cubePos = playerCube.cubes[index.x, index.y].transform.position;
            GameObject particle = Instantiate(deleteParticlePrefab, cubePos, Quaternion.identity);
            Destroy(particle, 1f);
        }
    }

    public void OnIncomingCollision()
    {
        if (!levelActive) return;
        levelActive = false;

        bool passed = CheckMatch();
        if (passed)
        {
            LevelPassed();
            MoveIncomingCubeBackwards();
        }
        else LevelFailed(" Pattern mismatch!");
    }

    private bool CheckMatch()
    {
        int size = playerCube.size;
        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                bool playerHas = playerCube.cubes[x, y].isActive;
                bool incomingHas = incomingCube.cubeMatrix.GetCubeActive(x, y);
                if (incomingHas == playerHas)
                    return false;
            }
        }
        return true;
    }
    private void MoveIncomingCubeBackwards()
    {
        
        float targetZPosition = incomingCube.transform.position.z - distance;
        incomingCube.transform.DOMoveZ(targetZPosition, 1f).SetEase(Ease.OutQuad);
    }


    private void ShakeAllCubes()
    {
        foreach (var cube in playerCube.cubes)
        {
            if (cube != null && cube.isActive)
                cube.transform.DOShakePosition(0.5f, 0.15f, 10, 90, false, true);
        }

        foreach (var cube in incomingCube.cubeMatrix.cubes)
        {
            if (cube != null && cube.isActive)
                cube.transform.DOShakePosition(0.5f, 0.15f, 10, 90, false, true);
        }
    }

    private void LevelPassed()
    {
        Debug.Log($" Level {currentLevel} Passed!");
        PlaySound(levelPassedClip);
        score += 10;
        UpdateScore(score);
        currentLevel++;
        StartCoroutine(StartNextLevel());

    }


    private void LevelFailed(string reason)
    {
        Debug.Log($" Level {currentLevel} Failed: {reason}");
        PlaySound(levelFailedClip);
        ShakeAllCubes();
        //ShowRetryUI();

        //RectTransform scoreRect = scoreText.GetComponent<RectTransform>();
        //scoreRect.DOKill();
        //scoreRect.DOAnchorPos(Vector2.zero, 0.8f).SetEase(Ease.OutBack);
        //scoreRect.DOScale(1.2f, 1f).SetLoops(2, LoopType.Yoyo);
        DOVirtual.DelayedCall(2f, () =>
        {
            DeleteCubesOnRetry();
            ShowRetryUI();
        });
    }
    private void DeleteCubesOnRetry()
    {
        // player cubes
        foreach (var cube in playerCube.cubes)
        {
            if (cube != null && cube.isActive)
                Destroy(cube.gameObject);
        }
        //incoming cubes
        foreach (var cube in incomingCube.cubeMatrix.cubes)
        {
            if (cube != null && cube.isActive)
                Destroy(cube.gameObject);
        }
    }
    private IEnumerator StartNextLevel()
    {
        yield return new WaitForSeconds(1f);
        StartLevel(currentLevel);
    }

    //  AUDIO LOGIC for icon change on togggle
    private void PlaySound(AudioClip clip)
    {
        if (isAudioOn && clip != null)
            audioSource.PlayOneShot(clip);
    }

    public void ToggleAudio()
    {
        isAudioOn = !isAudioOn;
        AudioListener.pause = !isAudioOn;
        UpdateAudioButtonIcon();
        if (isAudioOn)
            PlaySound(buttonClickClip);
    }

    private void UpdateAudioButtonIcon()
    {
        if (audioButtonImage != null)
            audioButtonImage.sprite = isAudioOn ? audioOnIcon : audioOffIcon;
    }
}

