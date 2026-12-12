/*
Joe Del Balzo
10/29/2026
1.0

handles overarching game mechanics : obstacles being added
*/

using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using Unity.Cinemachine;

public class TutorialGameManager : MonoBehaviour
{
    //singleton variable
    public static TutorialGameManager instance;

    //general game variables
    bool inGame = false;

    //music variables
    public AudioSource music; //core song that we are playing to
    private double songStartDsp;
    private double pauseStartDsp;
    private bool paused = false;
    //seconds since the song has started (stops when paused)
    public float songTime => !inGame ? 0f : Mathf.Max(0f, (float)((paused ? pauseStartDsp : AudioSettings.dspTime) - songStartDsp));

    //obstacle prefabs
    public GameObject jumpBoxPrefab;
    public GameObject slideBoxPrefab;
    public GameObject dodgeBoxPrefab;

    //shortcuts for a track position enum
    private trackPosition left = trackPosition.LEFT;
    private trackPosition middle = trackPosition.MIDDLE;
    private trackPosition right = trackPosition.RIGHT;

    //variables for the camera damage
    public Camera cam;
    private CinemachineImpulseSource impulseSource;
    private Volume volume;
    private Vignette vignette;
    public float vignetteSpeed = 2f;
    private float[] intensityValues = { 0.25f, 0.4f, 0.5f, 0.6f };
    private float targetIntensity;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();

        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(this.gameObject);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {

        if (inGame)
        {
            vignette.intensity.value = Mathf.Lerp(vignette.intensity.value, targetIntensity, vignetteSpeed * Time.deltaTime);
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.name == "TutorialLevel")
        {
            volume = GameObject.Find("Global Volume").GetComponent<Volume>();
            if (!volume.profile.TryGet(out vignette))
            {
                Debug.LogWarning("No Vignette override found on the volume profile");
            }

            GenerateObstacles();
            TutorialScroller.instance.SetUpStartingTiles();
            inGame = true;
            targetIntensity = intensityValues[0];
            vignette.intensity.value = intensityValues[0];

            //start the song
            songStartDsp = AudioSettings.dspTime + 0.5; //adds a small delay to make sure the audio is ready
            music.PlayScheduled(songStartDsp);
        }
    }

    //sets the target intensity value to change the vignette strength
    public void AdjustCamera(int dmg)
    {
        //quick check to make sure the dmg isn't out of bounds
        dmg = Mathf.Clamp(dmg, 0, intensityValues.Length - 1);
        targetIntensity = intensityValues[dmg];
    }

    //helper method to declog the scene loaded method
    //add obstacles to the map with the AddObstacle method from the scroller
    //the parameters should be in format: 
    //  AddObstacle(type of obstacle, second in appears, which track it appears on)
    private void GenerateObstacles()
    {
       // TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 9f, left);
       //TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 9f, right);

        //Tutorial Part

       TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 14f, middle);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 14f, right);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 22f, left);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 22f, right);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 28f, left);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 28f, right);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 28f, middle);
        TutorialScroller.instance.AddObstacle(slideBoxPrefab, 34f, middle);
        TutorialScroller.instance.AddObstacle(slideBoxPrefab, 34f, left);
        TutorialScroller.instance.AddObstacle(slideBoxPrefab, 34f, right);

        //Free Play
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 50f, middle);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 50f, left);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 53f, middle);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 53f, right);
        TutorialScroller.instance.AddObstacle(slideBoxPrefab, 58f, left);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 60f, left);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 60f, right);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 60f, middle);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 63f, middle);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 63f, left);
        TutorialScroller.instance.AddObstacle(slideBoxPrefab, 64f, right);
        TutorialScroller.instance.AddObstacle(slideBoxPrefab, 66f, right);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 70f, left);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 70f, right);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 70f, middle);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 73f, right);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 73f, middle);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 75f, middle);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 75f, left);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 75f, right);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 77f, right);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 80f, left);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 80f, middle);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 80f, left);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 82f, right);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 82f, middle);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 85f, left);
        TutorialScroller.instance.AddObstacle(dodgeBoxPrefab, 85f, right);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 85f, middle);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 87f, left);
        TutorialScroller.instance.AddObstacle(jumpBoxPrefab, 87f, right);

        //ADD IN LINE HERE THAT GOEST TO NEXT SCENE
    //    SceneManager.LoadScene("game");
    }

    
    public void ShakeCamera(float strength = 1f)
    {
        impulseSource.GenerateImpulse(strength);
    }

    //handles pausing the game and song
    public void PauseGame()
    {
        if (paused) return; //handles edge case
        paused = true;
        pauseStartDsp = AudioSettings.dspTime;
        music.Pause();
    }

    //handles unpausing the game and song
    public void ResumeGame()
    {
        if (!paused) return; //handles edge case
        //shifts the start time forward to be in track after pausing
        songStartDsp += AudioSettings.dspTime - pauseStartDsp;
        paused = false;
        music.UnPause();
    }

    //handles leaving the game scene when the player dies or beats the level
    public void EndGame()
    {
        paused = false;
        inGame = false;
        music.Stop();
    }

    //getters
    public bool GetInGame()
    {
        inGame = true; 
        return inGame;
    }

    //enable and disable methods for scene loading
    void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
}
