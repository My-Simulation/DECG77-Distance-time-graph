using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using static QuizManager_AMD;

public class Menu_AMD : MonoBehaviour, IMenu
{

    [SerializeField] Sprite[] ButtonSprites;
    [SerializeField] Sprite[] MenuSprites;

    [SerializeField] Button _menuButton;
    [SerializeField] Button _introductionButton;
    [SerializeField] Button _labelButton;
    [SerializeField] Button _activityButton;
    [SerializeField] Button _quizButton;
    [SerializeField] Button _dragAndDrop;
    [SerializeField] Button _summaryButton  ;
    public Button MenuButton { get => _menuButton; set => _menuButton = value; }
    public Button IntroductionButton { get => _introductionButton; set => _introductionButton = value; }
    public Button LabelButton { get => _labelButton; set => _labelButton = value; }
    public Button ActivityButton { get => _activityButton; set => _activityButton = value; }
    public Button QuizButton { get => _quizButton; set => _quizButton = value; }
    public Button DragAndDropButton { get => _dragAndDrop; set => _dragAndDrop = value; }
    public Button SummaryButton { get => _summaryButton; set => _summaryButton = value; }

    public List<Button> AllButtons = new List<Button>();

    public GameObject[] gameObjOn;
    public GameObject[] gameObjOff;


    public GameObject MainModel_DT;
    public GameObject Quiz1;
    public GameObject Quiz2;
    public GameObject Car;
    public GameObject LabelsHolder1;


    public static Menu_AMD Instance;

    private void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        MenuButton.onClick.AddListener(OnClick_MenuButton);
        IntroductionButton.onClick.AddListener(OnClick_IntroductionButton);
        ActivityButton.onClick.AddListener(OnClick_ActivityButton);
        QuizButton.onClick.AddListener(OnClick_QuizButton);
        LabelButton.onClick.AddListener(OnClick_LabelButton);
        _audioButton.onClick.AddListener(OnClick_AudioButton);
        _dragAndDrop.onClick.AddListener(OnClick_DragAndDrop);
        _summaryButton.onClick.AddListener(OnClick_Summary);
        AllButtons.Add(IntroductionButton);
        AllButtons.Add(ActivityButton);
        AllButtons.Add(QuizButton);
        AllButtons.Add(LabelButton);
        AllButtons.Add(DragAndDropButton);
        AllButtons.Add(SummaryButton);
     
        Mute();
    }

    public bool interactableModel;
    public GameObject summaryPanel  ;
    #region ResetRegion
    public void ResetOthers(Button btn)
    {
        // FindObjectOfType<Activity_AMD>().ClearAllPreviousLabelInfos();
        isDragButtonOn = false;
        if (GameManager_Microorganisms.instance != null)
        {
            GameManager_Microorganisms.instance.ClearAllPreviousLabelInfos();
        }
        QuizPanel.SetActive(false);
        DragAndDropPanel.SetActive(false);
        DragAndDropLabelsHolder.SetActive(false);
        CameraFocusManager.Instance.enabled = false;
        summaryPanel.SetActive(false);
        HeaderObservation.SetActive(false);
        StopAllCoroutines();
                       
        //CameraController_LOR.instance.enabled = false;
        Ykt_CameraMovement.Instance.enabled = true;
        foreach (var b in AllButtons)
        {
            if (b != btn)
            {
                UnBoldMe(b);
                if (b.GetComponent<Image>().sprite == ButtonSprites[1])
                {
                    //we need to reset this part and then move forward
                    if (b == IntroductionButton)
                    {
                        IntroductionPanel.SetActive(false);
                    }
                    else if (b == ActivityButton)
                    {
                        Activity.ResetActivity();
                    }
                    else if (b == QuizButton)
                    {
                        QuizPanel.SetActive(false);
                        Quiz1.SetActive(false);
                        Quiz2.SetActive(false);
                        MainModel_DT.SetActive(true);
                        Car.SetActive(true);
                        LabelsHolder1.SetActive(true);
                    }
                    else if (b == SummaryButton)
                    {
                        StopAllCoroutines();
                        summaryPanel.SetActive(false);
                       
                    }
                    else if (b == LabelButton)
                    {
                        LabelsHolder.SetActive(false);
                        Ykt_CameraMovement.Instance.ResetToDefault();
                        //CameraController_AMD.instance.ResetFocus();
                    }
                    else if (b == DragAndDropButton)
                    {
                        DragAndDropPanel.SetActive(false);
                        DragAndDropLabelsHolder.SetActive(false);
                        // CameraController_LOR.instance.ResetFocus();
                        Ykt_CameraMovement.Instance.ResetToDefault();
                        foreach (var v in sphere2)
                        {
                            // v.gameObject.SetActive(false);
                        }
                    }
                    StopAllCoroutines();
                    b.GetComponent<Image>().sprite = ButtonSprites[0];
                    b.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Normal;
                    //  CameraController_LOR.instance.ResetFocus();
                    Ykt_CameraMovement.Instance.ResetToDefault();
                }
            }
        }
    }
    public GameObject DragAndDropPanel;
    public GameObject HeaderObservation;
    //public GameObject calculationPanel;
    //public GameObject voltagePanel;
        
    public GameObject DragAndDropLabelsHolder;
    #endregion

    #region Button Clicks
    public IActivity Activity;
    public bool isInteractable;
    public bool isDragButtonOn;
    [Header("Activity----")]
    public YatOrbitAngleConfig activityConfig;
    public Transform target;
    public void OnClick_ActivityButton()
    {
        Activity = FindObjectOfType<Activity_MotionGraph>();
        OnClick_MenuButton();
        ResetOthers(ActivityButton);
        isInteractable = false;
        ActivityButton.GetComponent<Image>().sprite = ButtonSprites[1];
        Activity.ResetActivity();
        Activity.StartActivity();
       // AudioManager_AMD.instance.Play(6);
        BoldMe(ActivityButton);
        TipsManager.instance.ResetBool();

        foreach (var obj in gameObjOn)
        {
            obj.SetActive(false);
        }
        //Ykt_CameraMovement.Instance.ResetToDefault();
       // Ykt_CameraMovement.Instance.SetNewAngleAndTarget(activityConfig, target);
        Ykt_CameraMovement.Instance.ResetToDefault();
        Ykt_CameraMovement.Instance.isUIClicked = false;
        Ykt_CameraMovement.Instance.isfreezeCamera = false;
        Ykt_CameraMovement.Instance.stopOrbit = false;
        ResetAllButtonsVisual();
        UpdateButtonFonts(_activityButton);
    }

    public GameObject IntroductionPanel;
    private Activity_MotionGraph activity_Ohm;
    public void OnClick_IntroductionButton()
    {
        OnClick_MenuButton();
        ResetOthers(IntroductionButton);
        IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[1];
        IntroductionPanel.SetActive(true);
        isInteractable = true;
        AudioManager_AMD.instance.Play(1);
        TipsManager.instance.ResetBool();
        Ykt_CameraMovement.Instance.ResetToDefault();
        //activity_Ohm = FindObjectOfType<Activity_OhmsLaw>();
        Ykt_CameraMovement.Instance.isUIClicked = false;
        Ykt_CameraMovement.Instance.isfreezeCamera = false;
        Ykt_CameraMovement.Instance.stopOrbit = false;
        foreach (var obj in gameObjOn)
        {
            obj.SetActive(true);
        }
        // activity_AMD.CleanTable();

    }
    public void OnClickContinueIntro()
    {
        AudioManager_AMD.instance.StopAudioToBePlayedFromLanguageChange();
        IntroductionPanel.SetActive(false);
        IntroductionButton.GetComponent<Image>().sprite = ButtonSprites[0];
        UnBoldMe(IntroductionButton);
        ResetAllButtonsVisual();
      
    }
    public GameObject LabelsHolder;
    public void OnClick_LabelButton()
    {
        ResetOthers(LabelButton);
        OnClick_MenuButton();
        isInteractable = true;
        LabelButton.GetComponent<Image>().sprite = ButtonSprites[1];
        LabelsHolder.SetActive(true);
        AudioManager_AMD.instance.Play(3);
        BoldMe(LabelButton);
        TipsManager.instance.ResetAllLabels();
        TipsManager.instance.ResetBool();
        Ykt_CameraMovement.Instance.ResetToDefault();
        Ykt_CameraMovement.Instance.isUIClicked = false;
        Ykt_CameraMovement.Instance.isfreezeCamera = false;
        Ykt_CameraMovement.Instance.stopOrbit = false;
        foreach (var obj in gameObjOn)
        {
            obj.SetActive(true);
        }
        //activity_AMD = FindObjectOfType<Activity_AMD>();
        //activity_AMD.CleanTable();
        ResetAllButtonsVisual();
        UpdateButtonFonts(_labelButton);

    }

    [SerializeField] GameObject EssentialsPanel;
    public void OnClick_MenuButton()
    {
        if (MenuButton.GetComponent<Image>().sprite == MenuSprites[0])
        {
            MenuButton.GetComponent<Image>().sprite = MenuSprites[1];
            isInteractable = true;
            //Do the actual thing here
            EssentialsPanel.SetActive(true);
            if (STATIC.FindObjectByName("HeaderPopup").activeInHierarchy)
            {
               // STATIC.FindObjectByName("HeaderPopup").SetActive(false);
            }
        }
        else
        {
            MenuButton.GetComponent<Image>().sprite = MenuSprites[0];
            EssentialsPanel.SetActive(false);
            isInteractable = false;
        }
    }

    public List<Question> QuizQuestions;
    public GameObject QuizPanel;
    public void OnClick_QuizButton()
    {
        OnClick_MenuButton();
        ResetOthers(QuizButton);

        MainModel_DT.SetActive(false);
        isInteractable = true;
        Quiz1.SetActive(true);
        Quiz2.SetActive(false );
        Car.SetActive(false);
        LabelsHolder1.SetActive(false);
        QuizButton.GetComponent<Image>().sprite = ButtonSprites[1];
        QuizPanel.SetActive(true);
        QuizPanel.GetComponent<QuizManager_AMD>().Initialize(QuizQuestions, null);
        AudioManager_AMD.instance.Play(15);
        BoldMe(QuizButton);
        TipsManager.instance.ResetBool();
        //activity_AMD = FindObjectOfType<Activity_AMD>();
        //activity_AMD.CleanTable();
        if (SceneManager.GetActiveScene().name == "Simulation_AMD")
        {
            FindFirstObjectByType<Activity_AMD>().ObservationPanel.SetActive(false);
            UnBoldMe(FindFirstObjectByType<Activity_AMD>().ObservationButton.GetComponent<Button>());
            FindFirstObjectByType<Activity_AMD>().ObservationButton.GetComponent<Image>().sprite = ButtonSprites[0];
        }
        Ykt_CameraMovement.Instance.ResetToDefault();
        Ykt_CameraMovement.Instance.isUIClicked = false;
        Ykt_CameraMovement.Instance.isfreezeCamera = false;
        Ykt_CameraMovement.Instance.stopOrbit = false;
        foreach (var obj in gameObjOn)
        {
            obj.SetActive(true);
        }
        ResetAllButtonsVisual();
        UpdateButtonFonts(_quizButton);

    }
    public void OnClick_Summary()
    {
        OnClick_MenuButton();
        ResetOthers(SummaryButton);
isInteractable = true;
        // FindObjectOfType<Activity_OhmsLaw>().ResetObservationTable();
        SummaryButton.GetComponent<Image>().sprite = ButtonSprites[1];
        summaryPanel.SetActive(true);
       // HeaderObservation.SetActive(true);
        // QuizPanel.GetComponent<QuizManager_AMD>().Initialize(QuizQuestions, null);
        //  AudioManager_AMD.instance.Play(4);
        BoldMe(SummaryButton);
        TipsManager.instance.ResetBool();
        //activity_AMD = FindObjectOfType<Activity_AMD>();
        //activity_AMD.CleanTable();
        if (SceneManager.GetActiveScene().name == "Simulation_AMD")
        {
           // FindFirstObjectByType<Activity_AMD>().ObservationPanel.SetActive(false);
          //  UnBoldMe(FindFirstObjectByType<Activity_AMD>().ObservationButton.GetComponent<Button>());
         //   FindFirstObjectByType<Activity_AMD>().ObservationButton.GetComponent<Image>().sprite = ButtonSprites[0];
        }
       // AudioManager_AMD.instance.Play(13);
       cr1 = StartCoroutine(PlayAudioSequence());
        Ykt_CameraMovement.Instance.ResetToDefault();
        Ykt_CameraMovement.Instance.isUIClicked = false;
        Ykt_CameraMovement.Instance.isfreezeCamera = false;
        Ykt_CameraMovement.Instance.stopOrbit = false;
        foreach (var obj in gameObjOn)
        {
            obj.SetActive(true);
        }
        ResetAllButtonsVisual();
        UpdateButtonFonts(_summaryButton);

    }

     Coroutine cr1;
    private IEnumerator PlayAudioSequence()
    {
        // Play audio with index 2
        AudioManager_AMD.instance.Play(21);

        // Get the AudioSource for the audio at index 2
        AudioManager_AMD.Sound sound = AudioManager_AMD.instance.sounds[21];
        if (sound == null || sound.source == null)
        {
            Debug.LogWarning("Audio at index 2 not found or has no AudioSource!");
            yield break;
        }

        // Wait until the audio with index 2 finishes
        while (sound.source.isPlaying)
        {
            yield return null; // Wait for the next frame
        }

        // After audio 2 finishes, set and play audio with index 10
        // AudioManager.instance.audioIndex = 10;
        AudioManager_AMD.instance.Play(13);
    }

    private IEnumerator PlayAudioSequence1()
    {
        // Play audio with index 2
        AudioManager_AMD.instance.Play(16);

        // Get the AudioSource for the audio at index 2
        AudioManager_AMD.Sound sound = AudioManager_AMD.instance.sounds[16];
        if (sound == null || sound.source == null)
        {
            Debug.LogWarning("Audio at index 2 not found or has no AudioSource!");
            yield break;
        }

        // Wait until the audio with index 2 finishes
        while (sound.source.isPlaying)
        {
            yield return null; // Wait for the next frame
        }

        // After audio 2 finishes, set and play audio with index 10
        // AudioManager.instance.audioIndex = 10;
        AudioManager_AMD.instance.Play(22);
        HookPanelItext.SetActive(true);
    }

    public GameObject HookPanelItext;

    public void OnClick_DragAndDrop()
    {
        OnClick_MenuButton();
        isInteractable = true;
        ResetOthers(DragAndDropButton);
        if (DragAndDropButton.GetComponent<Image>().sprite == ButtonSprites[0])
        {
            DragAndDropButton.GetComponent<Image>().sprite = ButtonSprites[1];
            ResetActivity();
            CameraFocusManager.Instance.enabled = true;
            // CameraController_LOR.instance.enabled = false;
            Ykt_CameraMovement.Instance.enabled = false;
            if (FindObjectOfType<ActivityFocus>() != null)
            {
                FindObjectOfType<ActivityFocus>().goToFirst();
                FindObjectOfType<ActivityFocus>().ResetActivityFocus();
            }
            isDragButtonOn = true;
            //Do the actual thing here
            DragAndDropPanel.SetActive(true);
            DragAndDropLabelsHolder.SetActive(true);
           // AudioManager.instance.Play(9);
              AudioManager_AMD.instance.Play(5);
           // DragAndDropButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        else
        {
            ResetActivity();
            CameraFocusManager.Instance.enabled = true;
            //CameraController_LOR.instance.enabled = false;
            Ykt_CameraMovement.Instance.enabled = false;
            if (FindObjectOfType<ActivityFocus>() != null)
            {
                FindObjectOfType<ActivityFocus>().goToFirst();
                FindObjectOfType<ActivityFocus>().ResetActivityFocus();
            }
            isDragButtonOn = true;
            DragAndDropPanel.SetActive(true);
            DragAndDropLabelsHolder.SetActive(true);
               AudioManager_AMD.instance.Play(5);
            //  QuizButton.GetComponent<Image>().sprite = ButtonSprites[0];
            // QuizPanel.SetActive(true);
          //  AudioManager.instance.Play(9);
           // DragAndDropButton.transform.GetChild(0).gameObject.GetComponent<TMPro.TMP_Text>().fontStyle = TMPro.FontStyles.Bold;
        }
        foreach (var v in sphere2)
        {
            v.gameObject.SetActive(true);
        }
    }

    public GameObject[] sphere2;
    public Vector3 scaleInitial;
    public GameObject[] targetImageItem;
    private ActivityFocus activityFocus;
    public void ResetActivity()
    {
        if (FindObjectOfType<ActivityFocus>() != null)
        {
            foreach (var v in FindObjectOfType<ActivityFocus>().sphere)
            {
                v.SetActive(false);
            }
        }
        foreach (GameObject target in targetImageItem)
        {
            if (target.transform.childCount > 1)
            {
                // Get the second child (index 1) and destroy it
                Transform secondChild = target.transform.GetChild(1);
                Destroy(secondChild.gameObject);
            }
            target.transform.localScale = scaleInitial;
        }
        if (FindObjectOfType<ActivityFocus>() != null)
            FindObjectOfType<ActivityFocus>().ResetActivityFocus();

        if (FindObjectOfType<CameraFocusManager>() != null)
        {
            if (FindObjectOfType<CameraFocusManager>().focusCoroutine != null)
                StopCoroutine(FindObjectOfType<CameraFocusManager>().focusCoroutine);
        }
    }
    public void ResetAllMenuButtons()
    {
        //Not implemented
    }
    #endregion

    #region Camera Focuses
    public void CameraFocusForActivity()
    {

    }

    public void CameraFocusForIntroduction()
    {

    }

    public void CameraFocusForLabel()
    {

    }

    public void CameraFocusForMenu()
    {

    }

    public void CameraFocusForQuiz()
    {

    }
    #endregion

    #region Audio
    public Button NextClickButtonOnHook;
    private Coroutine myCoroutine;
    public void WelcomeAudio()
    {
        NextClickButtonOnHook.gameObject.SetActive(false);
        myCoroutine =StartCoroutine(PlayWelcomeHook());
    }

    public List<Question> HookQuestion_1;
    public GameObject DescriptionBox;
    public GameObject DescriptionBox_2;
    public TMP_Text DescriptionText;
    public TMP_Text DescriptionText_2;

    int count = 0;

    public bool isHookActivity = true;
    bool isClickaudio = false;
    public void HookActivity()
    {
        myCoroutine = StartCoroutine(PlayWelcomeAudio());
    }

    IEnumerator PlayWelcomeAudio()
    {
        //Let do the hook activity here.
        yield return new WaitForSeconds(0.5f);
        DescriptionBox.SetActive(true);
        //DescriptionBox.GetComponent<ContentSizeFitter>().enabled = false;
        //StartCoroutine(WaitAndRun(() =>
        //{
        //    DescriptionBox.GetComponent<ContentSizeFitter>().enabled = true;
        //}, Time.deltaTime));

        //yield return new WaitForSeconds(1);
        AudioManager_AMD.instance.Play(15);//V01 should be played
      //  float len = AudioManager_AMD.instance.sounds[AudioManager_AMD.instance.lastPlayedAudio].clip.length;
       // float len2 = AudioManager_AMD.instance.sounds[9].clip.length;
        if (isTesting && Application.platform == RuntimePlatform.OSXEditor)
        {
            Debug.Log("Yat --HooK--4");

            //EnableMenuButton();
        }
        else
        {
            // StartCoroutine(WaitAndRun(() =>
            // {
            //     //AudioManager_AMD.instance.Play(9);//V01 should be played
            //     Debug.Log("Yat --HooK--3");
            //     StartCoroutine(WaitAndRun( () =>
            //     {
            //         NextClickButtonOnHook.interactable = true;
            //         STATIC.ShowHeaderMessage("Click next to find out.");
            //     }, len2));
            // }, len));
        }
    }
    IEnumerator OnNext()
    {
        yield return new WaitForSeconds(3.5f);
        NextClickButtonOnHook.gameObject.SetActive(true);
        NextClickButtonOnHook.interactable = true;
    }

    IEnumerator PlayWelcomeHook()
    {

        DescriptionBox.SetActive(true);
        yield return new WaitForSeconds(1f);
        StartCoroutine(NextButtonOn1());
      //  AudioManager_AMD.instance.Play(16);
      StartCoroutine(PlayAudioSequence1());
         
        

        //if (isClickaudio)
        //    yield break;
    }
    public IEnumerator NextButtonOn1(){
        yield return new WaitForSeconds(2f);
         NextClickButtonOnHook.gameObject.SetActive(true);
         Debug.Log("Yat --HooK--1");
    }
    public bool isTesting;
    public Animator HookAnimator;
    public void PlayHookAnimation()
    {
        StopAllCoroutines();
       // isHookActivity = false;
       // STATIC.FindObjectByName("HeaderPopup").SetActive(false);
       // HookAnimator.enabled = true;
      // HookObservationBox.SetActive(true);
       
    }
    public GameObject HookObservationBox;
    public TMP_Text HookObservationText;
    public void ShowObservation()
    {
        HookObservationBox.SetActive(true);
        HookObservationText.text = "Objects float when the buoyant force is equal to or greater than their weight.";
    }
    public GameObject MainModel;
    public GameObject HookModel;
    public void EnableMenuButton()
    {
        HookModel.SetActive(false);
        MainModel.SetActive(true);
        STATIC.ShowHeaderMessage("Click on the bottom left corner of your screen");
        MenuButton.interactable = true;
        Ykt_CameraMovement.Instance.ResetToDefault();

    }
    IEnumerator WaitAndRun(System.Action action, float delay)
    {
        yield return new WaitForSeconds(delay);
        action();
    }
    #endregion

    #region AudioButton Handling
    public Sprite[] AudioSprites;
    public Button _audioButton;
    public Slider _audioSlider;
    bool isMute;
    public void OnClick_AudioButton()
    {
        if (isMute)
        {
            if (isHookActivity)
            {
                StopCoroutine(myCoroutine);
               // WelcomeAudio();
            }
            _audioButton.GetComponent<Image>().sprite = AudioSprites[0];
            AudioManager_AMD.instance.Unmute();
           // if(AudioManager_AMD.instance.lastPlayedAudio>=0 && !isHookActivity)
              AudioManager_AMD.instance.Play(AudioManager_AMD.instance.audioIndex);
            _audioSlider.interactable = true;
            isMute = false;
          //  _audioButton.GetComponent<Hover>().enabled = true;
        }
        else
        {
            Mute();
        }
    }

    private void Mute()
    {
        _audioButton.GetComponent<Image>().sprite = AudioSprites[1];
        _audioSlider.interactable = false;
        AudioManager_AMD.instance.Mute();
        isMute = true;
        _audioButton.GetComponent<Hover>().enabled = false;
    }
    #endregion

    public void BoldMe(Button b)
    {
       // b.transform.GetChild(0).GetComponent<TMP_Text>().fontStyle = FontStyles.Bold;
    }
    public void UnBoldMe(Button b)
    {
        b.transform.GetChild(0).GetComponent<TMP_Text>().fontStyle = FontStyles.Normal;
    }

    public GameObject LangDropdown;
    public GameObject LangPanel;
    public GameObject Arrow;
    public void OnClick_LangButton()
    {
        LangDropdown.SetActive(!LangDropdown.activeInHierarchy);
        LangPanel.SetActive(!LangPanel.activeInHierarchy);
        if (LangDropdown.activeInHierarchy)
        {
            Arrow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 0));
        }
        else
        {
            Arrow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, 180));
        }
    }
    [Header("English Fonts")]
    public TMP_FontAsset EnglishRegular;
    public TMP_FontAsset EnglishBold;

    [Header("Hindi/Marathi Fonts")]
    public TMP_FontAsset DevanagariRegular;
    public TMP_FontAsset DevanagariBold;

    [Header("Gujarati Fonts")]
    public TMP_FontAsset GujaratiRegular;
    public TMP_FontAsset GujaratiBold;

    [Header("Telugu Fonts")]
    public TMP_FontAsset TeluguRegular;
    public TMP_FontAsset TeluguBold;

    void GetFontsByLanguage(out TMP_FontAsset normalFont, out TMP_FontAsset boldFont)
    {
        string lang = LocalizationManager.instance.ActiveLanguage;

        switch (lang)
        {
            case "English":
                normalFont = EnglishRegular;
                boldFont = EnglishBold;
                break;

            case "Hindi":
            case "Marathi":
                normalFont = DevanagariRegular;
                boldFont = DevanagariBold;
                break;

            case "Gujarati":
                normalFont = GujaratiRegular;
                boldFont = GujaratiBold;
                break;

            case "Telugu":
                normalFont = TeluguRegular;
                boldFont = TeluguBold;
                break;

            default:
                normalFont = EnglishRegular;
                boldFont = EnglishBold;
                break;
        }
    }


    public UnityEvent<bool> OnClickLabel;
    // public Button _quizButton;
    public Button _practiceButton;

    private Button currentSelectedButton;
    void UpdateButtonFonts(Button clickedButton)
    {
        GetFontsByLanguage(out TMP_FontAsset normalFont, out TMP_FontAsset boldFont);

        // Introduction always normal
        _introductionButton.transform.GetChild(0)
            .GetComponent<TMP_Text>().font = normalFont;

        if (clickedButton == _introductionButton)
        {
            currentSelectedButton = null;
            ResetAllButtonsVisual();
            return;
        }

        currentSelectedButton = clickedButton;

        Button[] selectableButtons =
        {
        _quizButton,
        _labelButton,
        _practiceButton,
        _activityButton,
        //_dragAndDrop,
        //_observation,
        _summaryButton,
     _introductionButton,
    };

        // All normal first
        foreach (Button btn in selectableButtons)
        {
            btn.image.sprite = ButtonSprites[0];
            btn.transform.GetChild(0)
                .GetComponent<TMP_Text>().font = normalFont;
        }

        // Selected Bold
        if (currentSelectedButton != null)
        {
            currentSelectedButton.image.sprite = ButtonSprites[1];
            currentSelectedButton.transform.GetChild(0)
                .GetComponent<TMP_Text>().font = boldFont;
        }
    }


    void ResetAllButtonsVisual()
    {
        GetFontsByLanguage(out TMP_FontAsset normalFont, out _);

        Button[] allButtons =
        {
        _quizButton,
        _labelButton,
        _practiceButton,
        _activityButton,
      //  _dragAndDrop,
       // _observation,
       _summaryButton,
     _introductionButton,
    };

        foreach (Button btn in allButtons)
        {
            btn.image.sprite = ButtonSprites[0];
            btn.transform.GetChild(0)
                .GetComponent<TMP_Text>().font = normalFont;
        }
    }



    public void OnLanguageChanged()
    {
        UpdateButtonFonts(currentSelectedButton);
    }
}
