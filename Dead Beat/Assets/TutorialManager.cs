/* Juliet Kingsley
Date: 11/10/2026
*/

using UnityEngine;
using System.Collections;

using TMPro; 

public class TutorialManager : MonoBehaviour
{
    public Scroller scroller;

    public GameObject jumpBoxPrefab;
    public GameObject slideBoxPrefab;
    public GameObject tutorialBox;

    private trackPosition left = trackPosition.LEFT;
    private trackPosition middle = trackPosition.MIDDLE;
    private trackPosition right = trackPosition.RIGHT;
    [Header("Intro Story Panels")]
    public GameObject enemyPanel;
    public GameObject enemyPanel2;

    public GameObject herFacePanel;
    public GameObject herFacePanel2;

    public GameObject textTMP;
    public GameObject jumpText;
    public GameObject moveLeft;
    public GameObject moveRight;
    public GameObject slideText;
    public GameObject dontHitText;
    public GameObject runText;


    public TextMeshProUGUI tutorialText; 
    public GameObject blackBackground;

    [SerializeField] private GameObject tutorialTextCanvas;

    void Start()
    {
        StartCoroutine(PlayIntroSequence());
        StartCoroutine(RunTutorialSequence());
    }

    IEnumerator PlayIntroSequence()
    {

        blackBackground.SetActive(true);
        enemyPanel2.SetActive(false);
        enemyPanel.SetActive(true);
        herFacePanel.SetActive(false);

        herFacePanel2.SetActive(false);
        textTMP.SetActive(false);

        yield return new WaitForSeconds(.75f);
        enemyPanel2.SetActive(true);
        blackBackground.SetActive(true);
        enemyPanel.SetActive(false);
        herFacePanel.SetActive(false);

        herFacePanel2.SetActive(false);
        textTMP.SetActive(false);
        yield return new WaitForSeconds(.75f);

        enemyPanel2.SetActive(false);
        enemyPanel.SetActive(false);
        herFacePanel2.SetActive(true);
        textTMP.SetActive(true);
        textTMP.SetActive(false);

        yield return new WaitForSeconds(.75f);
        herFacePanel2.SetActive(false);
        herFacePanel.SetActive(true);
        textTMP.SetActive(true);

        yield return new WaitForSeconds(.75f);
        blackBackground.SetActive(false); 
        blackBackground.SetActive(false);
        herFacePanel.SetActive(false);
        textTMP.SetActive(false);

    }

    IEnumerator RunTutorialSequence()
    {
        yield return new WaitForSeconds(3f);
        tutorialText.SetText("Press A to move left");
        yield return new WaitForSeconds(4f);
        tutorialText.SetText("Press D to move right");
        yield return new WaitForSeconds(3f);
        tutorialText.SetText("Press W to Jump");
        yield return new WaitForSeconds(3f);
        tutorialText.SetText("Press S to Slide");
        yield return new WaitForSeconds(3f);
        tutorialText.SetText("Now... RUN!");
        yield return new WaitForSeconds(4f);
        tutorialText.SetText("");
        yield return new WaitForSeconds(17f);
        tutorialText.SetText("How long can you survive?");
        yield return new WaitForSeconds(4f);
        UnityEngine.SceneManagement.SceneManager.LoadScene("game");


        yield return new WaitForSeconds(10f);

    }
}
