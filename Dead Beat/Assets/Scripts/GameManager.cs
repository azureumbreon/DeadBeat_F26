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

public class GameManager : MonoBehaviour
{
     //singleton variable
    public static GameManager instance;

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
    private float[] intensityValues = {0.25f, 0.4f, 0.5f, 0.6f};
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

            if (!music.isPlaying)
            {
                WonGame();
            }
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode){
        if(scene.name == "game"){
            volume = GameObject.Find("Global Volume").GetComponent<Volume>();
            if (!volume.profile.TryGet(out vignette))
            {
                Debug.LogWarning("No Vignette override found on the volume profile");
            }
            
            GenerateObstacles();
            Scroller.instance.SetUpStartingTiles();
            inGame = true;
            targetIntensity = intensityValues[0];
            vignette.intensity.value = intensityValues[0];

            //start the song
            songStartDsp = AudioSettings.dspTime + 0.5; //adds a small delay to make sure the audio is ready
            music.PlayScheduled(songStartDsp);
        }
    }

    //sets the target intensity value to change the vignette strength
    public void AdjustCamera(int dmg){
        //quick check to make sure the dmg isn't out of bounds
        dmg = Mathf.Clamp(dmg, 0, intensityValues.Length - 1);
        targetIntensity = intensityValues[dmg];
    }

    //helper method to declog the scene loaded method
    //add obstacles to the map with the AddObstacle method from the scroller
    //the parameters should be in format: 
    //  AddObstacle(type of obstacle, second in appears, which track it appears on)
    private void GenerateObstacles(){
        Scroller.instance.AddObstacle(jumpBoxPrefab, 9f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 9f, right);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 9f, middle);

        Scroller.instance.AddObstacle(jumpBoxPrefab, 17f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 17f, right);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 17f, middle);

        Scroller.instance.AddObstacle(jumpBoxPrefab, 25f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 25f, right);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 25f, middle);

        Scroller.instance.AddObstacle(dodgeBoxPrefab, 27f, middle);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 29f, left);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 29f, right);

        Scroller.instance.AddObstacle(jumpBoxPrefab, 31f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 31f, right);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 31f, middle);

        Scroller.instance.AddObstacle(dodgeBoxPrefab, 35f, middle);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 37f, left);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 37f, right);

        Scroller.instance.AddObstacle(jumpBoxPrefab, 39f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 39f, right);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 39f, middle);

        Scroller.instance.AddObstacle(dodgeBoxPrefab, 41f, middle);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 41f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 42.6666666666f, left);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 43.6666666666f, left);
        Scroller.instance.AddObstacle(slideBoxPrefab, 43.6666666666f, middle);

        Scroller.instance.AddObstacle(dodgeBoxPrefab, 49f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 50.6666666666f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 50.6666666666f, middle);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 52f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 53f, middle);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 53f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 53f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 54f, middle);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 55f, left);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 55f, right);

        Scroller.instance.AddObstacle(dodgeBoxPrefab, 57f, middle);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 57f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 58.6666666666f, left);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 59.6666666666f, left);
        Scroller.instance.AddObstacle(slideBoxPrefab, 59.6666666666f, middle);

        Scroller.instance.AddObstacle(dodgeBoxPrefab, 65f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 66.6666666666f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 66.6666666666f, middle);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 68f, left);

        Scroller.instance.AddObstacle(dodgeBoxPrefab, 70f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 70f, middle);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 71.3333333333f, middle);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 71.3333333333f, left);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 71.3333333333f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 71.6666666666f, left);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 72.6666666666f, middle);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 72.6666666666f, left);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 72.6666666666f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 73f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 73f, middle);

        Scroller.instance.AddObstacle(jumpBoxPrefab, 75f, middle);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 75f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 75f, right);

        Scroller.instance.AddObstacle(dodgeBoxPrefab, 77f, right);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 71.3333333333f, middle);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 71.3333333333f, left);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 71.3333333333f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 78.6666666666f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 78.6666666666f, middle);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 72.6666666666f, middle);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 72.6666666666f, left);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 72.6666666666f, right);
        Scroller.instance.AddObstacle(slideBoxPrefab, 80f, left);

        Scroller.instance.AddObstacle(jumpBoxPrefab, 83f, middle);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 83f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 83f, right);

        Scroller.instance.AddObstacle(dodgeBoxPrefab, 85f, middle);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 85f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 86.6666666666f, left);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 88f, left);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 88f, middle);

        Scroller.instance.AddObstacle(dodgeBoxPrefab, 92f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 93.6666666666f, middle);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 93.6666666666f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 95f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 96f, middle);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 96f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 96f, right);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 97f, middle);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 98f, left);
        Scroller.instance.AddObstacle(dodgeBoxPrefab, 98f, right);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 99f, middle);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 99f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 99f, right);

        Scroller.instance.AddObstacle(slideBoxPrefab, 104f, middle);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 104f, left);
        Scroller.instance.AddObstacle(jumpBoxPrefab, 104f, right);

        //Scroller.instance.AddObstacle(slideBoxPrefab, 12, middle);
        //Scroller.instance.AddObstacle(slideBoxPrefab, 16, right);
        //Scroller.instance.AddObstacle(jumpBoxPrefab, 20, left);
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

    public void WonGame()
    {
        SceneManager.LoadScene("WinScene");
    }

    public void LostGame()
    {
        SceneManager.LoadScene("LoseScene");
    }
    
    //getters
    public bool GetInGame(){
        return inGame;
    }

    //enable and disable methods for scene loading
    void OnEnable(){
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnDisable(){
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
}
