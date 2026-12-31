using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Text.RegularExpressions;
using System.Windows.Forms.VisualStyles;
using TMPro;
using UnityEngine;
using UnityEngine.Android;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PrisonSelect : MonoBehaviour
{
    public MouseCollisionOnButtons mouseCollisionScript;
    //public List<Sprite> prisonSprites = new List<Sprite>();
    public TextMeshProUGUI prisonText;
    public TextMeshProUGUI difficultyText;
    public GameObject CurrentPrisonObject;
    public GameObject CurrentDifficultyObject;
    public GameObject LeftArrow;
    public GameObject RightArrow;
    public int whichPrison;
    public GameObject TitlePanel;
    public GameObject PrisonSelectPanel;
    public Sprite ButtonNormalSprite;
    public Sprite ButtonPressedSprite;
    public OnMainButtonPress titlePanelScript;
    public Canvas MainMenuCanvas;
    public List<string> mainPrisonPaths = new List<string>();
    public List<string> bonusPrisonPaths = new List<string>();
    public List<string> customPrisonPaths = new List<string>();
    public int currentPrisonInmateNum;
    public int currentPrisonGuardNum;
    public string currentPrisonNPCOutfit;
    public string currentPrisonNPCBody;
    public string currentPrisonPlayerOutfit;
    public string currentPrisonPlayerBody;
    public string currentPrisonPath;
    public List<Sprite> mainPrisonIcons = new List<Sprite>();
    private List<int> mainPrisonInmateNums = new List<int>();
    private List<int> mainPrisonGuardNums = new List<int>();
    private List<string> mainPrisonNPCOutfits = new List<string>();
    private List<string> mainPrisonNPCBodies = new List<string>();
    private List<string> mainPrisonPlayerOutfits = new List<string>();
    private List<string> mainPrisonPlayerBodies = new List<string>();
    public List<string> mainPrisonNames = new List<string>();
    public List<Sprite> bonusPrisonIcons = new List<Sprite>();
    private List<int> bonusPrisonInmateNums = new List<int>();
    private List<int> bonusPrisonGuardNums = new List<int>();
    private List<string> bonusPrisonNPCOutfits = new List<string>();
    private List<string> bonusPrisonNPCBodies = new List<string>();
    private List<string> bonusPrisonPlayerOutfits = new List<string>();
    private List<string> bonusPrisonPlayerBodies = new List<string>();
    public List<string> bonusPrisonNames = new List<string>();
    private List<Sprite> customPrisonIcons = new List<Sprite>();
    private List<int> customPrisonInmateNums = new List<int>();
    private List<int> customPrisonGuardNums = new List<int>();
    private List<string> customPrisonNPCOutfits = new List<string>();
    private List<string> customPrisonNPCBodies = new List<string>();
    private List<string> customPrisonPlayerOutfits = new List<string>();
    private List<string> customPrisonPlayerBodies = new List<string>();
    public List<string> customPrisonNames = new List<string>();
    public List<string> mainPrisonNamesNormal = new List<string>();
    public List<string> bonusPrisonNamesNormal = new List<string>();
    public List<string> customPrisonNamesNormal = new List<string>();
    public List<string> currentPrisonNamesNormal = new List<string>();
    public int amountOfMainPrisons;
    public int amountOfBonusPrisons;
    public int amountOfCustomPrisons;
    public int whichTab; //0 = main, 1 = bonus, 2 = custom
    public bool doneWithInitialLoad = false;
    public Sprite mainPrisonsButtonNormal;
    public Sprite mainPrisonsButtonPressed;
    public Sprite bonusPrisonsButtonNormal;
    public Sprite bonusPrisonsButtonPressed;
    public Sprite customPrisonsButtonNormal;
    public Sprite customPrisonsButtonPressed;
    private List<Sprite> currentPrisonIcons = new List<Sprite>();
    private List<int> currentPrisonInmateNums = new List<int>();
    private List<int> currentPrisonGuardNums = new List<int>();
    private List<string> currentPrisonNPCOutfits = new List<string>();
    private List<string> currentPrisonNPCBodies = new List<string>();
    private List<string> currentPrisonPlayerOutfits = new List<string>();
    private List<string> currentPrisonPlayerBodies = new List<string>();
    public List<string> currentPrisonNames = new List<string>();
    public List<string> currentPrisonPaths = new List<string>();
    public int amountOfCurrentPrisons;
    public Sprite clearSprite;
    public Sprite continueButtonMad;
    public Sprite continueButtonGood;
    public bool showGrid;
    private bool ready = false;
    public NPCRename npcRenameScript;
    private TextMeshProUGUI saveTMP;
    public bool onTutorial;
    private Dictionary<int, string> bodyDict = new Dictionary<int, string> //these dictionaries correlate to the NPCPanel pickers in the map editor scene
    {
        { 0, "Normal" }, { 1, "SS" }, { 2, "ET" }, { 3, "DTAF" }
    };
    private Dictionary<int, string> outfitDict = new Dictionary<int, string>
    {
        { 0, "Inmate" }, { 1, "POW" }, { 2, "Elf" }, { 3, "Prisoner" }, { 4, "Tux" }
    };
    private void Start()
    {
        DataSender ds = DataSender.instance;
        mainPrisonIcons.Add(ds.UIImages[518]);
        mainPrisonIcons.Add(ds.UIImages[519]);
        mainPrisonIcons.Add(ds.UIImages[520]);
        mainPrisonIcons.Add(ds.UIImages[521]);
        mainPrisonIcons.Add(ds.UIImages[522]);
        mainPrisonIcons.Add(ds.UIImages[523]);
        mainPrisonIcons.Add(ds.UIImages[524]);
        bonusPrisonIcons.Add(ds.UIImages[585]);
        bonusPrisonIcons.Add(ds.UIImages[574]);
        bonusPrisonIcons.Add(ds.UIImages[573]);
        bonusPrisonIcons.Add(ds.UIImages[564]);
        bonusPrisonIcons.Add(ds.UIImages[536]);
        bonusPrisonIcons.Add(ds.UIImages[532]);
        bonusPrisonIcons.Add(ds.UIImages[513]);
        bonusPrisonIcons.Add(ds.UIImages[516]);
        bonusPrisonIcons.Add(ds.UIImages[517]);
        bonusPrisonIcons.Add(ds.UIImages[514]);
        bonusPrisonIcons.Add(ds.UIImages[515]);
        saveTMP = transform.Find("SaveText").GetComponent<TextMeshProUGUI>();
    }
    public void Update()
    {
        onTutorial = whichTab == 0 && whichPrison == 0;

        if(npcRenameScript.currentSave != -1)
        {
            saveTMP.text = "Save " + (npcRenameScript.currentSave + 1).ToString() + " Selected";
        }
        else
        {
            saveTMP.text = "No Save Selected";
        }
        
        switch (whichTab)
        {
            case 0:
                amountOfCurrentPrisons = amountOfMainPrisons;
                transform.Find("ReloadPrisonsButton").gameObject.SetActive(false);
                transform.Find("FileButton").gameObject.SetActive(false);
                break;
            case 1:
                amountOfCurrentPrisons = amountOfBonusPrisons;
                transform.Find("ReloadPrisonsButton").gameObject.SetActive(false);
                transform.Find("FileButton").gameObject.SetActive(false);
                break;
            case 2:
                amountOfCurrentPrisons = amountOfCustomPrisons;
                transform.Find("ReloadPrisonsButton").gameObject.SetActive(true);
                transform.Find("FileButton").gameObject.SetActive(true);
                break;
        }

        if (!showGrid)
        {
            if (whichPrison == 0)
            {
                LeftArrow.GetComponent<Image>().enabled = false;
                LeftArrow.GetComponent<Button>().enabled = false;
            }
            else
            {
                LeftArrow.GetComponent<Image>().enabled = true;
                LeftArrow.GetComponent<Button>().enabled = true;
            }

            if (whichPrison + 1 == amountOfCurrentPrisons)
            {
                RightArrow.GetComponent<Image>().enabled = false;
                RightArrow.GetComponent<Button>().enabled = false;
            }
            else
            {
                RightArrow.GetComponent<Image>().enabled = true;
                RightArrow.GetComponent<Button>().enabled = true;
            }
        }

        if (showGrid)
        {
            bool shouldSelect = true;
            foreach(Transform prison in transform.Find("PrisonGridScrollview").Find("Viewport").Find("Content"))
            {
                if (prison.GetComponent<Animator>().enabled)
                {
                    shouldSelect = false;
                    break;
                }
            }
            if (shouldSelect)
            {
                int i = -1;
                foreach (Transform prison in transform.Find("PrisonGridScrollview").Find("Viewport").Find("Content"))
                {
                    if (i == whichPrison)
                    {
                        SelectGridPrison(prison.gameObject);
                        break;
                    }

                    i++;
                }
            }
        }

        switch (whichTab)
        {
            case 0:
                transform.Find("MainPrisonsButton").GetComponent<Image>().sprite = mainPrisonsButtonPressed;
                transform.Find("BonusPrisonsButton").GetComponent<Image>().sprite = bonusPrisonsButtonNormal;
                transform.Find("CustomPrisonsButton").GetComponent<Image>().sprite = customPrisonsButtonNormal;

                currentPrisonIcons = mainPrisonIcons;
                currentPrisonNames = mainPrisonNames;
                currentPrisonInmateNums = mainPrisonInmateNums;
                currentPrisonNamesNormal = mainPrisonNamesNormal;
                currentPrisonGuardNums = mainPrisonGuardNums;
                currentPrisonNPCBodies = mainPrisonNPCBodies;
                currentPrisonNPCOutfits = mainPrisonNPCOutfits;
                currentPrisonPlayerBodies = mainPrisonPlayerBodies;
                currentPrisonPlayerOutfits = mainPrisonPlayerOutfits;
                currentPrisonPaths = mainPrisonPaths;
                break;
            case 1:
                transform.Find("MainPrisonsButton").GetComponent<Image>().sprite = mainPrisonsButtonNormal;
                transform.Find("BonusPrisonsButton").GetComponent<Image>().sprite = bonusPrisonsButtonPressed;
                transform.Find("CustomPrisonsButton").GetComponent<Image>().sprite = customPrisonsButtonNormal;

                currentPrisonIcons = bonusPrisonIcons;
                currentPrisonNames = bonusPrisonNames;
                currentPrisonNamesNormal = bonusPrisonNamesNormal;
                currentPrisonInmateNums = bonusPrisonInmateNums;
                currentPrisonGuardNums = bonusPrisonGuardNums;
                currentPrisonNPCBodies = bonusPrisonNPCBodies;
                currentPrisonNPCOutfits = bonusPrisonNPCOutfits;
                currentPrisonPlayerBodies = bonusPrisonPlayerBodies;
                currentPrisonPlayerOutfits = bonusPrisonPlayerOutfits;
                currentPrisonPaths = bonusPrisonPaths;
                break;
            case 2:
                transform.Find("MainPrisonsButton").GetComponent<Image>().sprite = mainPrisonsButtonNormal;
                transform.Find("BonusPrisonsButton").GetComponent<Image>().sprite = bonusPrisonsButtonNormal;
                transform.Find("CustomPrisonsButton").GetComponent<Image>().sprite = customPrisonsButtonPressed;

                currentPrisonIcons = customPrisonIcons;
                currentPrisonNames = customPrisonNames;
                currentPrisonNamesNormal = customPrisonNamesNormal;
                currentPrisonInmateNums = customPrisonInmateNums;
                currentPrisonGuardNums = customPrisonGuardNums;
                currentPrisonNPCBodies = customPrisonNPCBodies;
                currentPrisonNPCOutfits = customPrisonNPCOutfits;
                currentPrisonPlayerBodies = customPrisonPlayerBodies;
                currentPrisonPlayerOutfits = customPrisonPlayerOutfits;
                currentPrisonPaths = customPrisonPaths;
                break;
        }

        if (amountOfCurrentPrisons == 0)
        {
            prisonText.text = "";
            CurrentPrisonObject.GetComponent<Image>().sprite = clearSprite;
            currentPrisonGuardNum = 0;
            currentPrisonInmateNum = 0;
            currentPrisonPath = null;

            transform.Find("ContinueButton").GetComponent<Image>().sprite = continueButtonMad;
            transform.Find("ContinueButton").GetComponent<Button>().enabled = false;
            transform.Find("ContinueButton").GetComponent<EventTrigger>().enabled = false;

            if (!showGrid)
            {
                LeftArrow.SetActive(false);
                RightArrow.SetActive(false);
            }
        }
        else
        {
            prisonText.text = currentPrisonNames[whichPrison];
            CurrentPrisonObject.GetComponent<Image>().sprite = currentPrisonIcons[whichPrison];
            currentPrisonGuardNum = currentPrisonGuardNums[whichPrison];
            currentPrisonInmateNum = currentPrisonInmateNums[whichPrison];
            currentPrisonNPCBody = currentPrisonNPCBodies[whichPrison];
            currentPrisonNPCOutfit = currentPrisonNPCOutfits[whichPrison];
            currentPrisonPlayerBody = currentPrisonPlayerBodies[whichPrison];
            currentPrisonPlayerOutfit = currentPrisonPlayerOutfits[whichPrison];
            currentPrisonPath = currentPrisonPaths[whichPrison];

            transform.Find("ContinueButton").GetComponent<Image>().sprite = ButtonNormalSprite;
            transform.Find("ContinueButton").GetComponent<Button>().enabled = true;
            transform.Find("ContinueButton").GetComponent<EventTrigger>().enabled = true;

            if (!showGrid)
            {
                LeftArrow.SetActive(true);
                RightArrow.SetActive(true);
            }
        }
    }
    public void SelectGridPrison(GameObject touchedButton)
    {
        int i = -1;
        int index = 0;
        foreach (Transform prison in transform.Find("PrisonGridScrollview").Find("Viewport").Find("Content"))
        {
            prison.GetComponent<Animator>().enabled = false;
            prison.GetComponent<Animator>().ResetControllerState();
            prison.GetComponent<Image>().color = new Color(0, 1, 0, 0);
            if (prison.gameObject == touchedButton)
            {
                index = i;
            }
            i++;
        }
        whichPrison = index;
        touchedButton.GetComponent<Image>().color = new Color(0, 1, 0, 45f/255f);
        touchedButton.GetComponent<Animator>().enabled = true;
    }
    public IEnumerator ShowGrid()
    {
        showGrid = true;
        yield return new WaitForEndOfFrame();
        StartCoroutine(ReloadGrid());

        transform.Find("PrisonGridBackdrop").gameObject.SetActive(true);
        transform.Find("PrisonGridScrollview").gameObject.SetActive(true);
        transform.Find("LeftArrow").gameObject.SetActive(false);
        transform.Find("RightArrow").gameObject.SetActive(false);

        transform.Find("SingleViewButton").GetComponent<Image>().sprite = Resources.Load<Sprite>("Main Menu Resources/UI Stuff/BigViewButton");
        transform.Find("SingleViewButton").GetComponent<EventTrigger>().enabled = true;
        transform.Find("SingleViewButton").GetComponent<Button>().enabled = true;
        transform.Find("MultiViewButton").GetComponent<Image>().sprite = Resources.Load<Sprite>("Main Menu Resources/UI Stuff/SmallViewButtonSad");
        transform.Find("MultiViewButton").GetComponent<EventTrigger>().enabled = false;
        transform.Find("MultiViewButton").GetComponent<Button>().enabled = false;
    }
    public IEnumerator HideGrid()
    {
        showGrid = false;
        yield return new WaitForEndOfFrame();
        transform.Find("PrisonGridBackdrop").gameObject.SetActive(false);
        transform.Find("PrisonGridScrollview").gameObject.SetActive(false);
        transform.Find("LeftArrow").gameObject.SetActive(true);
        transform.Find("RightArrow").gameObject.SetActive(true);

        transform.Find("SingleViewButton").GetComponent<Image>().sprite = Resources.Load<Sprite>("Main Menu Resources/UI Stuff/BigViewButtonSad");
        transform.Find("SingleViewButton").GetComponent<EventTrigger>().enabled = false;
        transform.Find("SingleViewButton").GetComponent<Button>().enabled = false;
        transform.Find("MultiViewButton").GetComponent<Image>().sprite = Resources.Load<Sprite>("Main Menu Resources/UI Stuff/SmallViewButton");
        transform.Find("MultiViewButton").GetComponent<EventTrigger>().enabled = true;
        transform.Find("MultiViewButton").GetComponent<Button>().enabled = true;
    }
    public IEnumerator ReloadGrid()
    {
        yield return new WaitForEndOfFrame(); //waiting for the tab to switch

        foreach(Transform prison in transform.Find("PrisonGridScrollview").Find("Viewport").Find("Content"))
        {
            if(prison.name != "PlaceholderPrison")
            {
                Destroy(prison.gameObject);
            }
        }
        GameObject prisonObj = transform.Find("PrisonGridScrollview").Find("Viewport").Find("Content").Find("PlaceholderPrison").gameObject;
        foreach(string prisonName in currentPrisonNamesNormal)
        {
            GameObject aPrisonObj = Instantiate(prisonObj);
            aPrisonObj.name = prisonName;
            aPrisonObj.transform.Find("PrisonText").GetComponent<TextMeshProUGUI>().text = prisonName;
            aPrisonObj.transform.parent = transform.Find("PrisonGridScrollview").Find("Viewport").Find("Content");
            aPrisonObj.GetComponent<RectTransform>().localScale = Vector3.one;
            aPrisonObj.SetActive(true);
        }

        int i = -1;
        foreach (Transform prison in transform.Find("PrisonGridScrollview").Find("Viewport").Find("Content"))
        {
            if (i == whichPrison)
            {
                SelectGridPrison(prison.gameObject);
                break;
            }

            i++;
        }
    }
    public void ReloadPrisons(bool onlyCustom)
    {
        string aPath = Path.Combine(Application.streamingAssetsPath, "Prisons", "CustomPrisons") + Path.DirectorySeparatorChar;
        string tempPath = Path.Combine(Application.streamingAssetsPath, "temp") + Path.DirectorySeparatorChar;
        if (File.Exists(aPath + "Tiles.png"))
        {
            File.Delete(aPath + "Tiles.png");
        }
        if (File.Exists(aPath + "Ground.png"))
        {
            File.Delete(aPath + "Ground.png");
        }
        if (File.Exists(aPath + "Icon.png"))
        {
            File.Delete(aPath + "Icon.png");
        }
        if (File.Exists(aPath + "Music.zip"))
        {
            File.Delete(aPath + "Music.zip");
        }
        if (File.Exists(aPath + "Items.ini"))
        {
            File.Delete(aPath + "Items.ini");
        }
        if (File.Exists(aPath + "Speech.ini"))
        {
            File.Delete(aPath + "Speech.ini");
        }
        if (File.Exists(tempPath + "Tiles.png"))
        {
            File.Delete(tempPath + "Tiles.png");
        }
        if (File.Exists(tempPath + "Ground.png"))
        {
            File.Delete(tempPath + "Ground.png");
        }
        if (File.Exists(tempPath + "Icon.png"))
        {
            File.Delete(tempPath + "Icon.png");
        }
        if (File.Exists(tempPath + "Music.zip"))
        {
            File.Delete(tempPath + "Music.zip");
        }
        if (File.Exists(tempPath + "Items.ini"))
        {
            File.Delete(tempPath + "Items.ini");
        }
        if (File.Exists(tempPath + "Speech.ini"))
        {
            File.Delete(tempPath + "Speech.ini");
        }
        if (Directory.Exists(tempPath + "Items"))
        {
            Directory.Delete(tempPath + "Items");
        }
        if(File.Exists(aPath + "Data.ini"))
        {
            File.Delete(aPath + "Data.ini");
        }

        whichPrison = 0;
        ResetLists(onlyCustom);

        if (!onlyCustom)
        {
            foreach (string path in Directory.GetFiles(Path.Combine(Application.streamingAssetsPath, "Prisons", "MainPrisons")))
            {
                if (Path.GetExtension(path) == ".zmap")
                {
                    mainPrisonPaths.Add(path);
                }
            }
            foreach (string path in Directory.GetFiles(Path.Combine(Application.streamingAssetsPath, "Prisons", "BonusPrisons")))
            {
                if (Path.GetExtension(path) == ".zmap")
                {
                    bonusPrisonPaths.Add(path);
                }
            }
        }
        foreach (string path in Directory.GetFiles(Path.Combine(Application.streamingAssetsPath, "Prisons", "CustomPrisons")))
        {
            if (Path.GetExtension(path) == ".zmap")
            {
                customPrisonPaths.Add(path);
            }
        }

        if (!onlyCustom)
        {
            for (int i = 0; i < mainPrisonPaths.Count; i++)
            {
                string extractPath = Path.Combine(Application.streamingAssetsPath, "Prisons", "MainPrisons") + Path.DirectorySeparatorChar;
                ZipFile.ExtractToDirectory(mainPrisonPaths[i], extractPath);
                string[] data = File.ReadAllLines(Path.Combine(extractPath, "Data.ini"));
                File.Delete(Path.Combine(extractPath, "Data.ini"));
                if (File.Exists(Path.Combine(extractPath, "Icon.png")))
                {
                    File.Delete(Path.Combine(extractPath, "Icon.png"));
                }
                if (File.Exists(Path.Combine(extractPath, "Tiles.png")))
                {
                    File.Delete(Path.Combine(extractPath, "Tiles.png"));
                }
                if (File.Exists(Path.Combine(extractPath, "Ground.png")))
                {
                    File.Delete(Path.Combine(extractPath, "Ground.png"));
                }
                if(File.Exists(Path.Combine(extractPath, "Items.ini")))
                {
                    File.Delete(Path.Combine(extractPath, "Items.ini"));
                }
                if (File.Exists(Path.Combine(extractPath, "Speech.ini")))
                {
                    File.Delete(Path.Combine(extractPath, "Speech.ini"));
                }
                mainPrisonNPCBodies.Add(bodyDict[Convert.ToInt32(GetINIVarForPicker("Properties", "NPCCharacter", data))]);
                mainPrisonNPCOutfits.Add(outfitDict[Convert.ToInt32(GetINIVarForPicker("Properties", "NPCOutfit", data))]);
                mainPrisonPlayerBodies.Add(bodyDict[Convert.ToInt32(GetINIVarForPicker("Properties", "PlayerCharacter", data))]);
                mainPrisonPlayerOutfits.Add(outfitDict[Convert.ToInt32(GetINIVarForPicker("Properties", "PlayerOutfit", data))]);
                //if (GetINIVar("Properties", "POWOutfits", data) == "True")
                //{
                //    mainPrisonHasPOWBools.Add(true);
                //}
                //else
                //{
                //    mainPrisonHasPOWBools.Add(false);
                //}

                for (int j = 0; j < data.Length; j++)
                {
                    data[j] = data[j].Replace("\n", "");
                    data[j] = data[j].Replace("\r", "");
                    data[j] = data[j].Replace("\u200B", "");
                }
                mainPrisonInmateNums.Add(Convert.ToInt32(GetINIVar("Properties", "Inmates", data)));
                mainPrisonGuardNums.Add(Convert.ToInt32(GetINIVar("Properties", "Guards", data)));
                mainPrisonNames.Add(GetINIVar("Properties", "MapName", data).ToUpper());
                mainPrisonNamesNormal.Add(GetINIVar("Properties", "MapName", data));
            }
            for (int i = 0; i < bonusPrisonPaths.Count; i++)
            {
                Debug.Log("here");
                string extractPath = Path.Combine(Application.streamingAssetsPath, "Prisons", "BonusPrisons") + Path.DirectorySeparatorChar;
                ZipFile.ExtractToDirectory(bonusPrisonPaths[i], extractPath);
                string[] data = File.ReadAllLines(Path.Combine(extractPath, "Data.ini"));
                File.Delete(Path.Combine(extractPath, "Data.ini"));
                if (File.Exists(Path.Combine(extractPath, "Icon.png")))
                {
                    File.Delete(Path.Combine(extractPath, "Icon.png"));
                }
                if (File.Exists(Path.Combine(extractPath, "Tiles.png")))
                {
                    File.Delete(Path.Combine(extractPath, "Tiles.png"));
                }
                if (File.Exists(Path.Combine(extractPath, "Ground.png")))
                {
                    File.Delete(Path.Combine(extractPath, "Ground.png"));
                }
                if (File.Exists(Path.Combine(extractPath, "Items.ini")))
                {
                    File.Delete(Path.Combine(extractPath, "Items.ini"));
                }
                if (File.Exists(Path.Combine(extractPath, "Speech.ini")))
                {
                    File.Delete(Path.Combine(extractPath, "Speech.ini"));
                }
                bonusPrisonNPCBodies.Add(bodyDict[Convert.ToInt32(GetINIVarForPicker("Properties", "NPCCharacter", data))]);
                bonusPrisonNPCOutfits.Add(outfitDict[Convert.ToInt32(GetINIVarForPicker("Properties", "NPCOutfit", data))]);
                bonusPrisonPlayerBodies.Add(bodyDict[Convert.ToInt32(GetINIVarForPicker("Properties", "PlayerCharacter", data))]);
                bonusPrisonPlayerOutfits.Add(outfitDict[Convert.ToInt32(GetINIVarForPicker("Properties", "PlayerOutfit", data))]);
                //if (GetINIVar("Properties", "POWOutfits", data) == "True")
                //{
                //    bonusPrisonHasPOWBools.Add(true);
                //}
                //else
                //{
                //    bonusPrisonHasPOWBools.Add(false);
                //}

                for (int j = 0; j < data.Length; j++)
                {
                    data[j] = data[j].Replace("\n", "");
                    data[j] = data[j].Replace("\r", "");
                    data[j] = data[j].Replace("\u200B", "");
                }
                bonusPrisonInmateNums.Add(Convert.ToInt32(GetINIVar("Properties", "Inmates", data)));
                bonusPrisonGuardNums.Add(Convert.ToInt32(GetINIVar("Properties", "Guards", data)));
                bonusPrisonNames.Add(GetINIVar("Properties", "MapName", data).ToUpper());
                bonusPrisonNamesNormal.Add(GetINIVar("Properties", "MapName", data));
            }

        }
        for (int i = 0; i < customPrisonPaths.Count; i++)
        {
            string extractPath = Path.Combine(Application.streamingAssetsPath, "Prisons", "CustomPrisons") + Path.DirectorySeparatorChar;
            ZipFile.ExtractToDirectory(customPrisonPaths[i], extractPath);
            string[] data = File.ReadAllLines(Path.Combine(extractPath, "Data.ini"));
            File.Delete(Path.Combine(extractPath, "Data.ini"));
            if (File.Exists(Path.Combine(extractPath, "Icon.png")))
            {
                customPrisonIcons.Add(ConvertPNGToSprite(Path.Combine(extractPath, "Icon.png")));
                File.Delete(Path.Combine(extractPath, "Icon.png"));
            }
            else
            {
                customPrisonIcons.Add(Resources.Load<Sprite>("Main Menu Resources/UI Stuff/noicon"));
            }
            if (File.Exists(Path.Combine(extractPath, "Tiles.png")))
            {
                File.Delete(Path.Combine(extractPath, "Tiles.png"));
            }
            if (File.Exists(Path.Combine(extractPath, "Ground.png")))
            {
                File.Delete(Path.Combine(extractPath, "Ground.png"));
            }
            if (File.Exists(Path.Combine(extractPath, "Music.mp3")))
            {
                File.Delete(Path.Combine(extractPath, "Music.mp3"));
            }
            if (File.Exists(Path.Combine(extractPath, "Tooltips.ini")))
            {
                File.Delete(Path.Combine(extractPath, "Tooltips.ini"));
            }
            if (File.Exists(Path.Combine(extractPath, "Speech.ini")))
            {
                File.Delete(Path.Combine(extractPath, "Speech.ini"));
            }
            if (Directory.Exists(Path.Combine(extractPath, "Items")))
            {
                Directory.Delete(Path.Combine(extractPath, "Items"), true);
            }
            if(File.Exists(Path.Combine(extractPath, "Items.ini")))
            {
                File.Delete(Path.Combine(extractPath, "Items.ini"));
            }
            customPrisonNPCBodies.Add(bodyDict[Convert.ToInt32(GetINIVarForPicker("Properties", "NPCCharacter", data))]);
            customPrisonNPCOutfits.Add(outfitDict[Convert.ToInt32(GetINIVarForPicker("Properties", "NPCOutfit", data))]);
            customPrisonPlayerBodies.Add(bodyDict[Convert.ToInt32(GetINIVarForPicker("Properties", "PlayerCharacter", data))]);
            customPrisonPlayerOutfits.Add(outfitDict[Convert.ToInt32(GetINIVarForPicker("Properties", "PlayerOutfit", data))]);
            //if (GetINIVar("Properties", "POWOutfits", data) == "True")
            //{
            //    customPrisonHasPOWBools.Add(true);
            //}
            //else
            //{
            //    customPrisonHasPOWBools.Add(false);
            //}

            for (int j = 0; j < data.Length; j++)
            {
                data[j] = data[j].Replace("\n", "");
                data[j] = data[j].Replace("\r", "");
                data[j] = data[j].Replace("\u200B", "");
            }
            customPrisonInmateNums.Add(Convert.ToInt32(GetINIVar("Properties", "Inmates", data)));
            customPrisonGuardNums.Add(Convert.ToInt32(GetINIVar("Properties", "Guards", data)));
            customPrisonNames.Add(GetINIVar("Properties", "MapName", data).ToUpper());
            customPrisonNamesNormal.Add(GetINIVar("Properties", "MapName", data));
        }

        if (!onlyCustom)
        {
            amountOfMainPrisons = mainPrisonPaths.Count;
            amountOfBonusPrisons = bonusPrisonPaths.Count;
        }
        amountOfCustomPrisons = customPrisonPaths.Count;
        if(File.Exists(Path.Combine(Application.streamingAssetsPath, "Prisons", "CustomPrisons", "README.txt")))
        {
            amountOfCustomPrisons--;
        }

        if (!doneWithInitialLoad)
        {
            doneWithInitialLoad = true;
        }

        if (onlyCustom)
        {
            StartCoroutine(ReloadGrid());
        }
    }

    private void ResetLists(bool onlyCustom)
    {
        if (!onlyCustom)
        {
            mainPrisonPaths.Clear();
            mainPrisonIcons.Clear();
            mainPrisonInmateNums.Clear();
            mainPrisonGuardNums.Clear();
            mainPrisonNPCBodies.Clear();
            mainPrisonNPCOutfits.Clear();
            mainPrisonPlayerBodies.Clear();
            mainPrisonPlayerOutfits.Clear();
            //mainPrisonHasPOWBools.Clear();
            mainPrisonNames.Clear();
            amountOfMainPrisons = 0;
            bonusPrisonPaths.Clear();
            bonusPrisonIcons.Clear();
            bonusPrisonInmateNums.Clear();
            bonusPrisonGuardNums.Clear();
            bonusPrisonNPCBodies.Clear();
            bonusPrisonNPCOutfits.Clear();
            bonusPrisonPlayerBodies.Clear();
            bonusPrisonPlayerOutfits.Clear();
            //bonusPrisonHasPOWBools.Clear();
            bonusPrisonNames.Clear();
            amountOfBonusPrisons = 0;
            mainPrisonNamesNormal.Clear();
            bonusPrisonNamesNormal.Clear();
        }
        customPrisonPaths.Clear();
        customPrisonIcons.Clear();
        customPrisonInmateNums.Clear();
        customPrisonGuardNums.Clear();
        customPrisonNPCBodies.Clear();
        customPrisonNPCOutfits.Clear();
        customPrisonPlayerBodies.Clear();
        customPrisonPlayerOutfits.Clear();
        //customPrisonHasPOWBools.Clear();
        customPrisonNames.Clear();
        amountOfCustomPrisons = 0;
        customPrisonNamesNormal.Clear();
    }
    public string GetINIVar(string header, string varName, string[] file)
    {
        string line = null;

        for (int i = 0; i < file.Length; i++)
        {
            if (file[i].Contains(header) && file[i].Contains('[') && file[i].Contains(']'))
            {
                for (int j = i; j < file.Length - i; j++)
                {
                    if (file[j].Contains(varName))
                    {
                        line = file[j];
                        break;
                    }
                }
                break;
            }
        }

        if (line == null)
        {
            return null;
        }

        string[] parts = line.Split('=');

        return parts[1];
    }
    public string GetINIVarForPicker(string header, string varName, string[] file)
    {
        string line = null;

        for (int i = 0; i < file.Length; i++)
        {
            if (file[i].Contains(header) && file[i].Contains('[') && file[i].Contains(']'))
            {
                for (int j = i; j < file.Length; j++)
                {
                    if (file[j].Split('=')[0] == varName)
                    {
                        line = file[j];
                        break;
                    }
                }
                break;
            }
        }

        if (line == null)
        {
            return "0"; //this is the only change between this and the GetINIVar() method
        }

        string[] parts = line.Split('=');
        return parts[1];
    }
    private Sprite ConvertPNGToSprite(string path)
    {
        byte[] pngBytes = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(pngBytes);

        texture.filterMode = FilterMode.Point;

        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100.0f);
    }
    public List<string> GetINISet(string header, string[] file)
    {
        int startLine = -1;
        int endLine = file.Length;

        // Find the header line
        for (int i = 0; i < file.Length; i++)
        {
            if (file[i].Contains($"[{header}]"))
            {
                startLine = i + 1; // Start after the header
                break;
            }
        }

        if (startLine == -1)
            return new List<string>(); // Header not found

        // Find the next header or end of file
        for (int i = startLine; i < file.Length; i++)
        {
            if (file[i].StartsWith("[") && file[i].EndsWith("]"))
            {
                endLine = i;
                break;
            }
        }

        List<string> setList = new List<string>();
        for (int i = startLine; i < endLine; i++)
        {
            if (file[i].Contains('='))
            {
                setList.Add(file[i]);
            }
        }

        return setList;
    }
}
