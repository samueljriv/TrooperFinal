using System.Collections; 
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    //  Variables
    public static GameManager instance;
    public GameObject Obstacle;
    public GameObject Chaser;
    public AudioSource Source;
    public TextMeshProUGUI PointsDisplay;
    public TextMeshProUGUI LivesDisplay;
    public AudioClip BreakClip;
    public GameObject mainMenu;
    public GameObject creditsMenu;
    public GameObject mainUI;
    public GameObject gameOverScreen;
    public GameObject VictoryScreen;
    public GameObject settingsMenu;
    public Button startButton;
    public Button restartButton;
    public Button mainMenuButton;
    public Button backButton;
    public Button exitButton;
    public Button otherExitButton;
    public Button creditsButton;
    public Button settingsButton;
    public Button otherBackButton;
    public Button VictoryQuit;
    public Button VictoryToMain;
    public Button VictoryReplay;

    public float ScreenWrapBoundX = 10.0f;
    public float ScreenWrapBoundY = 5.0f;
    public float UFOChance = 25.0f;
    public float SpawnInterval = 3f;
    public int ObstacleCount = 0;
    public int Points = 0;
    public int DefaultLives = 3;
    public int Lives = 3;
    public int PointsPerLivesThreshold = 15;


    // Variables accessible exclusively to our script.
    private GameObject Projectile;
    private Rigidbody2D Rigid;
    private GameObject Player;
    private Controller PlayerController;
    private Coroutine gameLoop;
    private bool DoingGame = false;

    // Upon it starting.
    private void Awake ()
    {
        // Make sure it is the singleton.

        // If we are the only one.
        if (instance == null) {
            // We are the one.
            instance = this;
            // Grab our player.
            Player = GameObject.Find("Player");
            PlayerController = Player.GetComponent<Controller>();
            // Ensure we don't get deleted.
            DontDestroyOnLoad(gameObject);
        }
        // If we aren't the only one.
        else {
            // Then we shouldn't exist.
            Destroy(gameObject);
        }
    }
    
    // Upon properly starting.
    void Start()
    {
        // Initialize our components
        Projectile = GameObject.Find("Bullet");
        Projectile.SetActive(false);
        Obstacle = GameObject.Find("Obstacle");
        Obstacle.SetActive(false);
        Chaser = GameObject.Find("Chaser");
        Chaser.SetActive(false);
        // Set the menu to title screen.
        ToMainMenu();
        
        // Make our buttons work.
        startButton.onClick.AddListener(StartGame);
        mainMenuButton.onClick.AddListener(ToMainMenu);
        restartButton.onClick.AddListener(StartGame);
        backButton.onClick.AddListener(ToMainMenu);
        creditsButton.onClick.AddListener(ToCreditsMenu);
        otherBackButton.onClick.AddListener(ToMainMenu);
        settingsButton.onClick.AddListener(ToSettings);
        VictoryReplay.onClick.AddListener(StartGame);
        VictoryToMain.onClick.AddListener(ToMainMenu);

        exitButton.onClick.AddListener(ExitGame);
        otherExitButton.onClick.AddListener(ExitGame);
        VictoryQuit.onClick.AddListener(ExitGame);
    }

    // Every frame.
    void Update()
    {
        // Check if we should still be doing our game logic.
        // If our game has no more obstacles.
        if (ObstacleCount < 1 && DoingGame)
        {
            // Then we win.
            WinGame();
            
        }
        // If our player doesn't exist.
        if ((!Player.gameObject.activeSelf) && DoingGame)
        {
            // Then we lose.
            LoseGame();
        }

        
    }

    // Handle our shot function.
    public virtual IEnumerator Shoot(Vector3 Direction, Vector3 Position)
    {
        // Sanity check.
        if ( Projectile == null) { Debug.Log("No projectile.");}
        // Clone the projectile.
        GameObject NewProjectile = Instantiate(Projectile, Position, Quaternion.identity);
        // Make sure we can use it.
        NewProjectile.SetActive(true);

        // Get our rigidbody.
        Rigid = NewProjectile.GetComponent<Rigidbody2D>();
        // If we have a proper direction to use.
        if (Direction.magnitude != 0)
        {
            // Use it and multiply its force by 500.
            Rigid.AddRelativeForce(Direction * 500.0f);
        }
        else
        {
            // Make one and multiply its force by 500.
            Rigid.AddRelativeForce(new Vector3(1.0f, 0.0f, 0.0f) * 500.0f);
        }

        // Wait 1 second, formerly 5.
        yield return new WaitForSeconds(1.0f);
        
        // Remove our instance from existence.
        Destroy(NewProjectile);
    }

    // Loop to spawn things during gameplay.
    IEnumerator SpawnLoop()
    {
        // Only spawn things while the game is running.
        while (DoingGame)
        {
            // Run the spawning function.
            CloneAndMoveRandomly();
            // Wait 1 second.
            yield return new WaitForSeconds(SpawnInterval);
        } // Repeat
        yield break;
    }

    // Plays our breaking sound.
    public virtual void PlayBreak(Vector3 Position)
    {
        // Move our dedicated audio source to the explosion location
        Source.transform.position = Position;

        // Use our source and play the breaking sound at that position without interrupting other sounds.
        Source.PlayOneShot(BreakClip);
    }


    // Adds a point.
    public virtual void AddPoints()
    {
        // Increments the point count by 1.
        Points += 1;
        // Updates the score text.
        PointsDisplay.text = "SCORE: " + Points.ToString();
        
        // If the points are perfectly divisible by our threshold.
        if (Points % PointsPerLivesThreshold == 0)
        {
            // Add a life.
            AddLife();
        }
    }

    // Removes a life from the player.
    public virtual void RemoveLife()
    {
        // Removes a life from the counter.
        Lives -= 1;
        // Updates the display.
        LivesDisplay.text = "LIVES: " + Lives.ToString();
    }

    // Adds a life to the player.
    public virtual void AddLife()
    {
        // Increments the counter.
        Lives += 1;
        // Updates the display.
        LivesDisplay.text = "LIVES: " + Lives.ToString();
    }

    // Spawns an obstacle.
    void CloneAndMoveRandomly()
    {
        // Sanity check.
        if (Obstacle == null) return; 
        
        // Get random axises.
        float randomX = Random.Range(-7f, 7f);
        float randomY = Random.Range(-4f, 4f); 
        
        // Make a position using those random axises.
        Vector3 randomPosition = new Vector3(randomX, randomY, 0f);

        if (Random.Range(0.0f, 100.0f) > UFOChance)
        {
            // Clone the obstacle object.
            GameObject clonedObject = Instantiate(Obstacle, randomPosition, Quaternion.identity);
            // Set its name appropiately.
            clonedObject.name = "GameObstacle";
            // Make sure it is active.
            clonedObject.SetActive(true); 
            // Get its RigidBody and then give it a push in a random direction.
            Rigid = clonedObject.GetComponent<Rigidbody2D>();
            Vector2 RandomDir = Random.onUnitCircle; 
            Rigid.AddRelativeForce(RandomDir * Random.Range(5f, 20f));

        }
        else
        {
            // Clone the obstacle object.
            GameObject clonedObject = Instantiate(Chaser, randomPosition, Quaternion.identity);
            // Set its name appropiately.
            clonedObject.name = "ChaserEnemy";          
            // Make sure it is active.
            clonedObject.SetActive(true); 
        }
        // Increment the obstacle counter by 1.
        ObstacleCount += 1;
    }

    // Function to run when the game has reached its victory condition.
    void WinGame()
    {
        // Log to the console.
        Debug.Log("YOU WIN!");
        // Do the game over screen.
        ToVictory();
    }

    // Function to run when the game has reached its loss condition.
    void LoseGame()
    {
        // Log to the console.
        Debug.Log("YOU LOSE!");
        // Do the game over screen.
        ToGameOver();
    }

    void StartGame()
    {
        // Ensure movement state is set to neutral on everything to avoid any weird lingering bugs.
        PlayerController.DropAllInput();
        
        // Set our defaults.
        Lives = DefaultLives;
        Points = 0;
        ObstacleCount = 0;

        // Run 5 times
        for (int i = 0; i < 5; i++)
        {
            // Spawn random things.
            CloneAndMoveRandomly();
        }

        // Do menu things.
        mainMenu.SetActive(false);
        creditsMenu.SetActive(false);
        mainUI.SetActive(true);
        gameOverScreen.SetActive(false);


        // Set up our player.
        Player.SetActive(true);
        Player.GetComponent<Transform>().position = new Vector3(0f,0f,0f);
        Player.GetComponent<Health>().InflictHeal(100f);

        // Updates the displays.
        LivesDisplay.text = "LIVES: " + Lives.ToString();
        PointsDisplay.text = "SCORE: " + Points.ToString();


        // Set our game to running.
        DoingGame = true;
        // Continue spawning things.
        gameLoop = StartCoroutine(SpawnLoop());
    }

    // Destroy all objects that are listed.
    public void DestroyMultipleObjectsByNames(List<string> namesToDestroy)
    {
        // Convert to HashSet for instant O(1) name lookups
        HashSet<string> targetNames = new HashSet<string>(namesToDestroy);
        
        // Get everything.
        GameObject[] allObjects = Object.FindObjectsByType<GameObject>(FindObjectsSortMode.None);

        // Iterate through that everything/
        foreach (GameObject obj in allObjects)
        {
            // Check if it is a name we listed off.
            if (targetNames.Contains(obj.name))
            {
                // If so, then we destroy it.
                Destroy(obj);
            }
        }
    }

    // To avoid repetition, we define this in a function. This just stops the game effectively.
    void StopRoutine()
    {
        DestroyMultipleObjectsByNames(new List<string> { "Bullet(Clone)", "ChaserEnemy", "GameObstacle" });
        if (gameLoop != null)
        {
            StopCoroutine(gameLoop);
            gameLoop = null;
        }

        // Stop the game from running.
        DoingGame = false;
    }

    void ToMainMenu()
    {
        // Stop the game running.
        StopRoutine();

        // Do menu things.
        mainMenu.SetActive(true);
        creditsMenu.SetActive(false);
        mainUI.SetActive(false);
        gameOverScreen.SetActive(false);
        settingsMenu.SetActive(false);
        VictoryScreen.SetActive(false);

        // Set up our player.
        Player.SetActive(false);

    }

    void ToCreditsMenu()
    {
        // Stop the game running.
        StopRoutine();

        // Do menu things.
        mainMenu.SetActive(false);
        creditsMenu.SetActive(true);
        mainUI.SetActive(false);
        gameOverScreen.SetActive(false);
        settingsMenu.SetActive(false);
        VictoryScreen.SetActive(false);

        // Set up our player.
        Player.SetActive(false);
    }

    void ToGameOver()
    {
        // Stop the game running.
        StopRoutine();

        // Do menu things.
        mainMenu.SetActive(false);
        creditsMenu.SetActive(false);
        mainUI.SetActive(false);
        gameOverScreen.SetActive(true);
        settingsMenu.SetActive(false);
        VictoryScreen.SetActive(false);

        // Set up our player.
        Player.SetActive(false);
    }

    void ToSettings()
    {
        // Stop the game running.
        StopRoutine();

        // Do menu things.
        mainMenu.SetActive(false);
        creditsMenu.SetActive(false);
        mainUI.SetActive(false);
        gameOverScreen.SetActive(false);
        settingsMenu.SetActive(true);
        VictoryScreen.SetActive(false);

        // Set up our player.
        Player.SetActive(false);
    }

    void ToVictory()
    {
        // Stop the game running.
        StopRoutine();

        // Do menu things.
        mainMenu.SetActive(false);
        creditsMenu.SetActive(false);
        mainUI.SetActive(false);
        gameOverScreen.SetActive(false);
        settingsMenu.SetActive(false);
        VictoryScreen.SetActive(true);

        // Set up our player.
        Player.SetActive(false);
    }

    public virtual void ExitGame()
    {
        // Stop the game running.
        StopRoutine();

        // Closes the game if running as a built standalone app (.exe, .app)
        Application.Quit();

        // Stops the game if running inside the Unity Editor window.
        #if UNITY_EDITOR // Signals for our code runtime, not our actual program.
        UnityEditor.EditorApplication.isPlaying = false; 
        #endif
    }
}