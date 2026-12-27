using NUnit.Framework.Internal;
using Ookii.Dialogs;
using SFB;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MEButtonController : MonoBehaviour
{
    public Transform uic;
    public Transform tiles;
    public Transform camera;
    private PropertiesController pc;
    private SubMenuController smc;
    private PanelSelect panelSelectScript;
    private LayerController layerControllerScript;
    public RuntimeGrid gridScript;
    public string speechPath; //for the other paths to the other custom assets, see SubMenuController.cs
    public string tooltipsPath; //unused
    public string musicPath;
    public string itemsPath;
    public Transform canvases;
    public MESoundController sc;
    public Transform blocker;
    private bool menuIsCollapsed;
    private ObjectPlacer objectPlacerScript;
    //private Dictionary<string, int> tilesetDict = new Dictionary<string, int>()
    //{
    //    { "alca", 0 }, { "BC", 1 }, { "campepsilon", 2 }, { "CCL", 3 },
    //    { "DTAF", 4 }, { "EA", 5 }, { "escapeteam", 6 }, { "fortbamford", 7 },
    //    { "irongate", 12 }, { "jungle", 13 }, { "pcpen", 8 }, { "perks", 14 },
    //    { "sanpancho", 15 }, { "shanktonstatepen", 16 }, { "SS", 9 }, { "stalagflucht", 17 },
    //    { "TOL", 10 }, { "tutorial", 11 }
    //};
    private Dictionary<string, int> groundDict = new Dictionary<string, int>() //also for tilesets
    {
        { "alca", 14 }, { "BC", 8 }, { "campepsilon", 16 }, { "CCL", 7 },
        { "DTAF", 12 }, { "EA", 15 }, { "escapeteam", 13 }, { "fortbamford", 17 },
        { "irongate", 6 }, { "jungle", 4 }, { "pcpen", 10 }, { "perks", 1 },
        { "sanpancho", 5 }, { "shanktonstatepen", 3 }, { "SS", 11 }, { "stalagflucht", 2 },
        { "TOL", 9 }, { "tutorial", 0 }
    };
    private Dictionary<string, string> prisonDict = new Dictionary<string, string>() //this is for converting the result text to the real prison names
    {
        { "perks", "perks" }, { "stalag", "stalagflucht" }, { "shankton", "shanktonstatepen" },
        { "jungle", "jungle" }, { "sanpancho", "sanpancho" }, { "irongate", "irongate" },
        { "JC", "CCL" }, { "BC", "BC" }, { "london", "TOL" }, { "PCP", "pcpen" }, { "SS", "SS" },
        { "DTAF", "DTAF" }, { "ET", "escapeteam" }, { "alca", "alca" }, { "fhurst", "EA" },
        { "epsilon", "campepsilon" }, { "bamford", "fortbamford" }, { "tutorial", "tutorial" }
    };
    private List<string> validJobs = new List<string>
    {
        "None", "Janitor", "Woodshop", "Gardening", "Metalshop", "Laundry", "Deliveries",
        "Kitchen", "Mailman", "Tailor", "Library", "Manure Control", "Taskmaster", "Toymaker", "Letter Organization"
    };
    private void Start()
    {
        pc = GetComponent<PropertiesController>();
        smc = GetComponent<SubMenuController>();
        panelSelectScript = GetComponent<PanelSelect>();
        layerControllerScript = GetComponent<LayerController>();
        objectPlacerScript = GetComponent<ObjectPlacer>();
    }
    public void FileLoad()
    {
        sc.PlaySound("plip");
        GetComponent<LoadMap>().StartLoad(false);
    }
    public void FileExport()
    {
        sc.PlaySound("plip");
        GetComponent<ExportMap>().Export();
    }
    public void FileNew()
    {
        sc.PlaySound("plip");
        GetComponent<LoadMap>().StartLoad(true);
    }
    public void FileConvert()
    {
        sc.PlaySound("plip");
        GetComponent<CmapConvert>().ConvertCmap();
    }
    public void PlaceZone(BaseEventData data)
    {
        var pd = data as PointerEventData;
        if(pd == null)
        {
            return;
        }

        var clicked = pd.pointerPress ?? pd.pointerCurrentRaycast.gameObject ?? gameObject;
        string name = clicked.name;

        GetComponent<ZonePlacer>().PlaceZone(name);
        sc.PlaySound("plip");
    }
    public void PropertiesTileset()
    {
        pc.buttonType = "tileset";
        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("PrisonSelectMenu").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void PropertiesGround()
    {
        pc.buttonType = "ground";
        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("PrisonSelectMenu").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void PropertiesMusic()
    {
        pc.buttonType = "music";
        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("PrisonSelectMenu").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void PropertiesGrounds()
    {
        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("GroundsSelectMenu").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void PropertiesNote()
    {
        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("NotePanel").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void PropertiesRoutine()
    {
        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("RoutinePanel").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void PropertiesHint()
    {
        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("HintPanel").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void PropertiesJob()
    {
        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("JobPanel").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void PropertiesNPC()
    {
        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("NPCPanel").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void PropertiesExtras()
    {
        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("ExtrasPanel").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void PropertiesSize()
    {
        Transform sizePanel = uic.Find("SizePanel");

        pc.DeactivateButtons();
        uic.Find("Black").gameObject.SetActive(true);
        sizePanel.gameObject.SetActive(true);

        string currentResultText = uic.Find("PropertiesPanel").Find("SizeResultText").GetComponent<TextMeshProUGUI>().text;
        string[] parts = currentResultText.Split('x');

        int currentX = int.Parse(parts[0]);
        int currentY = int.Parse(parts[1]);

        sizePanel.Find("SizeX").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text = currentX.ToString();
        sizePanel.Find("SizeY").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text = currentY.ToString();
        sc.PlaySound("open");
    }
    public void PropertiesIcon()
    {
        ExtensionFilter[] extensions = new ExtensionFilter[]
        {
            new ExtensionFilter("Image Files", "png")
        };
        try
        {
            smc.iconPath = StandaloneFileBrowser.OpenFilePanel("Select a custom icon.", "", extensions, false)[0];
        }
        catch
        {
            smc.iconPath = null;
        }

        uic.Find("PropertiesPanel").Find("IconResultText").GetComponent<TextMeshProUGUI>().text = "Custom";
        if(smc.iconPath == null)
        {
            uic.Find("PropertiesPanel").Find("IconResultText").GetComponent<TextMeshProUGUI>().text = "None";
        }
        sc.PlaySound("plip");
    }
    public void PropertiesIconCancel()
    {
        smc.iconPath = null;
        uic.Find("PropertiesPanel").Find("IconResultText").GetComponent<TextMeshProUGUI>().text = "None";
        sc.PlaySound("plip");

    }
    public void NoteContinue()
    {
        uic.Find("NotePanel").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(false);
        smc.ReactivateButtons();
        sc.PlaySound("close");
    }
    public void NoteAlca()
    {
        uic.Find("NotePanel").Find("AlcaNote").gameObject.SetActive(true);
        uic.Find("NotePanel").Find("Black").gameObject.SetActive(true);
        uic.Find("Black").gameObject.SetActive(false);
        sc.PlaySound("open");
    }
    public void NoteAlcaContinue()
    {
        uic.Find("NotePanel").Find("AlcaNote").gameObject.SetActive(false);
        uic.Find("NotePanel").Find("Black").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(true);
        sc.PlaySound("close");
    }
    public void RoutineClose()
    {
        uic.Find("RoutinePanel").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(false);
        smc.ReactivateButtons();
        sc.PlaySound("close");
    }
    public void HintClose()
    {
        uic.Find("HintPanel").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(false);
        smc.ReactivateButtons();
        sc.PlaySound("close");
    }
    public void NPCClose()
    {
        uic.Find("NPCPanel").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(false);
        smc.ReactivateButtons();
        sc.PlaySound("close");
    }
    public void Checkbox(BaseEventData data)
    {
        var pd = data as PointerEventData;
        if (pd == null)
        {
            return;
        }

        var clicked = pd.pointerPress ?? pd.pointerCurrentRaycast.gameObject ?? gameObject;

        if(clicked.GetComponent<Image>().sprite == smc.checkedBoxSprite)
        {
            clicked.GetComponent<Image>().sprite = smc.uncheckedBoxSprite;

            switch (clicked.name)
            {
                case "JanitorCheckbox":
                    smc.janitor = false;
                    break;
                case "GardeningCheckbox":
                    smc.gardening = false;
                    break;
                case "LaundryCheckbox":
                    smc.laundry = false;
                    break;
                case "KitchenCheckbox":
                    smc.kitchen = false;
                    break;
                case "TailorCheckbox":
                    smc.tailor = false;
                    break;
                case "WoodshopCheckbox":
                    smc.woodshop = false;
                    break;
                case "MetalshopCheckbox":
                    smc.metalshop = false;
                    break;
                case "DeliveriesCheckbox":
                    smc.deliveries = false;
                    break;
                case "MailmanCheckbox":
                    smc.mailman = false;
                    break;
                case "LibraryCheckbox":
                    smc.library = false;
                    break;
                case "ManureControlCheckbox":
                    smc.manure = false;
                    break;
                case "TaskmasterCheckbox":
                    smc.taskmaster = false;
                    break;
                case "LetterOrganizationCheckbox":
                    smc.letter = false;
                    break;
                case "ToymakerCheckbox":
                    smc.toymaker = false;
                    break;
                case "SnowingCheckbox":
                    smc.snowing = false;
                    break;
                case "SSVisitorsCheckbox":
                    smc.ssVisitors = false;
                    break;
                case "StunRodCheckbox":
                    smc.stunRods = false;
                    break;
                case "PerksMessagesCheckbox":
                    smc.perksMsgs = false;
                    break;
                case "TutorialCheckbox":
                    smc.tutorial = false;
                    break;
                case "SeparateNamesCheckbox":
                    smc.diffWardenName = false;
                    uic.Find("NotePanel").Find("OptionsPanel").Find("WardenInputField").gameObject.SetActive(false);
                    uic.Find("NotePanel").Find("OptionsPanel").Find("WardenText").gameObject.SetActive(false);
                    break;
                case "AlcaCheckbox":
                    smc.alcaNote = false;
                    uic.Find("NotePanel").Find("OptionsPanel").Find("EditAlcaButton").gameObject.SetActive(false);
                    break;
            }
        }
        else if(clicked.GetComponent<Image>().sprite == smc.uncheckedBoxSprite)
        {
            clicked.GetComponent<Image>().sprite = smc.checkedBoxSprite;

            switch (clicked.name)
            {
                case "JanitorCheckbox":
                    smc.janitor = true;
                    break;
                case "GardeningCheckbox":
                    smc.gardening = true;
                    break;
                case "LaundryCheckbox":
                    smc.laundry = true;
                    break;
                case "KitchenCheckbox":
                    smc.kitchen = true;
                    break;
                case "TailorCheckbox":
                    smc.tailor = true;
                    break;
                case "WoodshopCheckbox":
                    smc.woodshop = true;
                    break;
                case "MetalshopCheckbox":
                    smc.metalshop = true;
                    break;
                case "DeliveriesCheckbox":
                    smc.deliveries = true;
                    break;
                case "MailmanCheckbox":
                    smc.mailman = true;
                    break;
                case "LibraryCheckbox":
                    smc.library = true;
                    break;
                case "ManureControlCheckbox":
                    smc.manure = true;
                    break;
                case "TaskmasterCheckbox":
                    smc.taskmaster = true;
                    break;
                case "LetterOrganizationCheckbox":
                    smc.letter = true;
                    break;
                case "ToymakerCheckbox":
                    smc.toymaker = true;
                    break;
                case "SnowingCheckbox":
                    smc.snowing = true;
                    break;
                case "SSVisitorsCheckbox":
                    smc.ssVisitors = true;
                    break;
                case "StunRodCheckbox":
                    smc.stunRods = true;
                    break;
                case "PerksMessagesCheckbox":
                    smc.perksMsgs = true;
                    break;
                case "TutorialCheckbox":
                    smc.tutorial = true;
                    break;
                case "SeparateNamesCheckbox":
                    smc.diffWardenName = true;
                    uic.Find("NotePanel").Find("OptionsPanel").Find("WardenInputField").gameObject.SetActive(true);
                    uic.Find("NotePanel").Find("OptionsPanel").Find("WardenText").gameObject.SetActive(true);
                    break;
                case "AlcaCheckbox":
                    smc.alcaNote = true;
                    uic.Find("NotePanel").Find("OptionsPanel").Find("EditAlcaButton").gameObject.SetActive(true);
                    break;
            }
        }

        if(clicked.name == "CustomCheckbox" && smc.customTileAttributes)
        {
            clicked.GetComponent<Image>().sprite = RemoveBottomTwoRows(smc.uncheckedBoxSprite);
            smc.customTileAttributes = false;
            uic.Find("TilesPanel").Find("EditButton").gameObject.SetActive(false);
        }
        else if(clicked.name == "CustomCheckbox" && !smc.customTileAttributes)
        {
            clicked.GetComponent<Image>().sprite = RemoveBottomTwoRows(smc.checkedBoxSprite);
            smc.customTileAttributes = true;
            uic.Find("TilesPanel").Find("EditButton").gameObject.SetActive(true);
        }

        if (clicked.name == "FunctionlessCheckbox" && objectPlacerScript.placeFunctionless)
        {
            clicked.GetComponent<Image>().sprite = MakeColorTransparent(smc.uncheckedBoxSprite, new Color(51f / 255f, 51f / 255f, 51f / 255f));
            objectPlacerScript.placeFunctionless = false;
        }
        else if(clicked.name == "FunctionlessCheckbox" && !objectPlacerScript.placeFunctionless)
        {
            clicked.GetComponent<Image>().sprite = MakeColorTransparent(smc.checkedBoxSprite, new Color(51f / 255f, 51f / 255f, 51f / 255f));
            objectPlacerScript.placeFunctionless = true;
        }

        sc.PlaySound("plip");
    }
    public void JobClose()
    {
        uic.Find("JobPanel").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(false);
        smc.ReactivateButtons();
        sc.PlaySound("close");
    }
    public void ExtrasClose()
    {
        uic.Find("ExtrasPanel").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(false);
        smc.ReactivateButtons();
        sc.PlaySound("close");
    }
    public void PrisonSelect(BaseEventData data)
    {
        var pd = data as PointerEventData;
        if (pd == null)
        {
            return;
        }

        var clicked = pd.pointerPress ?? pd.pointerCurrentRaycast.gameObject ?? gameObject;

        if (clicked.name != "CustomButton") //actual prison
        {
            string whatPrison = "";

            foreach(Transform text in clicked.transform) //get prison name. doing this way because idk the name of the child
            {
                whatPrison = text.GetComponent<TextMeshProUGUI>().text;
                break;
            }

            switch (GetComponent<PropertiesController>().buttonType) //make changes to result texts and close menu
            {
                case "tileset":
                    uic.Find("PropertiesPanel").Find("TilesetResultText").GetComponent<TextMeshProUGUI>().text = smc.prisonDict[whatPrison];
                    smc.tilesPath = null;

                    Texture2D tileset;
                    string prison = prisonDict[smc.prisonDict[whatPrison]];
                    GetGivenData getGivenDataScript = GetGivenData.instance;
                    tileset = getGivenDataScript.tileTextureList[groundDict[prison]];

                    GetComponent<TileSpriteSetter>().SetSprites(tileset);
                    break;
                case "ground":
                    uic.Find("PropertiesPanel").Find("GroundResultText").GetComponent<TextMeshProUGUI>().text = smc.prisonDict[whatPrison];
                    smc.groundPath = null;

                    Sprite groundSprite;
                    string aPrison = prisonDict[smc.prisonDict[whatPrison]];
                    GetGivenData aGetGivenDataScript = GetGivenData.instance;
                    groundSprite = TextureToSprite(textureCornerGet(aGetGivenDataScript.groundTextureList[groundDict[aPrison]], 16, 16));

                    bool isTiled = true;
                    if(aPrison == "DTAF" || aPrison == "BC" || aPrison == "CCL")
                    {
                        isTiled = false;
                    }

                    if (isTiled)
                    {
                        groundSprite = TextureToSprite(textureCornerGet(aGetGivenDataScript.groundTextureList[groundDict[aPrison]], 16, 16));
                    }
                    else
                    {
                        groundSprite = TextureToSprite(aGetGivenDataScript.groundTextureList[groundDict[aPrison]]);
                    }

                        GetComponent<GroundSpriteSetter>().SetGround(groundSprite, isTiled);
                    break;
            }

            uic.Find("PrisonSelectMenu").gameObject.SetActive(false);
            uic.Find("Black").gameObject.SetActive(false);
            smc.ReactivateButtons();
        }
        else if (clicked.name == "CustomButton") //custom stuff
        {
            ExtensionFilter[] extensions = null;
            string title = "";
            string resultTextField = "";

            bool choseValid = true;

            switch (GetComponent<PropertiesController>().buttonType) //open file dialog to select the custom file
            {
                case "tileset":
                    extensions = new[]
                    {
                        new ExtensionFilter("Image Files", "png")
                    };
                    title = "Select a custom tileset.";
                    resultTextField = "TilesetResultText";

                    try
                    {
                        smc.tilesPath = StandaloneFileBrowser.OpenFilePanel(title, "", extensions, false)[0];
                    }
                    catch
                    {
                        smc.tilesPath = null;
                        choseValid = false;
                        break;
                    }

                    Texture2D tileset = ConvertPNGToSprite(smc.tilesPath).texture;
                    GetComponent<TileSpriteSetter>().SetSprites(tileset);
                    break;
                case "ground":
                    extensions = new[]
                    {
                        new ExtensionFilter("Image Files", "png")
                    };
                    title = "Select a custom ground.";
                    resultTextField = "GroundResultText";

                    try
                    {
                        smc.groundPath = StandaloneFileBrowser.OpenFilePanel(title, "", extensions, false)[0];
                    }
                    catch
                    {
                        smc.groundPath = null;
                        choseValid = false;
                        break;
                    }

                    Sprite ground = ConvertPNGToSprite(smc.groundPath);
                    GetComponent<GroundSpriteSetter>().SetGround(ground, false);
                    break;
            }
            if (choseValid)
            {
                uic.Find("PropertiesPanel").Find(resultTextField).GetComponent<TextMeshProUGUI>().text = "Custom";
                uic.Find("PrisonSelectMenu").gameObject.SetActive(false);
                uic.Find("Black").gameObject.SetActive(false);
                smc.ReactivateButtons();
            }
        }
        sc.PlaySound("plip");
    }
    public void GroundsSelect(BaseEventData data)
    {
        var pd = data as PointerEventData;
        if (pd == null)
        {
            return;
        }

        var clicked = pd.pointerPress ?? pd.pointerCurrentRaycast.gameObject ?? gameObject;

        switch (clicked.name)
        {
            case "InsideButton":
                uic.Find("PropertiesPanel").Find("GroundsResultText").GetComponent<TextMeshProUGUI>().text = "Inside";
                break;
            case "InsideOutsideButton":
                uic.Find("PropertiesPanel").Find("GroundsResultText").GetComponent<TextMeshProUGUI>().text = "In/Out";
                break;
            case "OutsideButton":
                uic.Find("PropertiesPanel").Find("GroundsResultText").GetComponent<TextMeshProUGUI>().text = "Outside";
                break;
        }
        uic.Find("GroundsSelectMenu").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(false);
        smc.ReactivateButtons();
        sc.PlaySound("plip");
    }
    public void SizeSet()
    {
        Transform sizePanel = uic.Find("SizePanel");
        string rawX = sizePanel.Find("SizeX").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text;
        string rawY = sizePanel.Find("SizeY").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text;

        rawX = Regex.Replace(rawX, @"[^\d]", "");
        rawY = Regex.Replace(rawY, @"[^\d]", "");

        int x = Convert.ToInt32(rawX);
        int y = Convert.ToInt32(rawY);

        smc.gridScript.DrawGrid(x, y);
        smc.groundSizeSetScript.SetSize();
        uic.Find("PropertiesPanel").Find("SizeResultText").GetComponent<TextMeshProUGUI>().text = x + "x" + y;
        uic.Find("Black").gameObject.SetActive(false);
        uic.Find("SizePanel").gameObject.SetActive(false);
        smc.ReactivateButtons();
        sc.PlaySound("plip");
    }
    public void SizeCancel()
    {
        uic.Find("Black").gameObject.SetActive(false);
        uic.Find("SizePanel").gameObject.SetActive(false);
        smc.ReactivateButtons();
        sc.PlaySound("close");
    }
    public void PanelFile()
    {
        uic.Find("TilesPanel").gameObject.SetActive(false);
        uic.Find("PropertiesPanel").gameObject.SetActive(false);
        uic.Find("ZonesPanel").gameObject.SetActive(false);
        uic.Find("FilePanel").gameObject.SetActive(true);
        uic.Find("AdvancedPanel").gameObject.SetActive(false);

        uic.Find("FunctionlessCheckbox").gameObject.SetActive(false);
        uic.Find("FunctionlessText").gameObject.SetActive(false);

        GetComponent<ObjectsPanelController>().canBeShown = false;

        panelSelectScript.currentPanel = "FilePanel";
        sc.PlaySound("plip");
    }
    public void PanelTiles()
    {
        uic.Find("TilesPanel").gameObject.SetActive(true);
        uic.Find("PropertiesPanel").gameObject.SetActive(false);
        uic.Find("ZonesPanel").gameObject.SetActive(false);
        uic.Find("FilePanel").gameObject.SetActive(false);
        uic.Find("AdvancedPanel").gameObject.SetActive(false);

        uic.Find("FunctionlessCheckbox").gameObject.SetActive(false);
        uic.Find("FunctionlessText").gameObject.SetActive(false);

        GetComponent<ObjectsPanelController>().canBeShown = false;

        panelSelectScript.currentPanel = "TilesPanel";
        sc.PlaySound("plip");
    }
    public void PanelObjects()
    {
        uic.Find("TilesPanel").gameObject.SetActive(false);
        uic.Find("PropertiesPanel").gameObject.SetActive(false);
        uic.Find("ZonesPanel").gameObject.SetActive(false);
        uic.Find("FilePanel").gameObject.SetActive(false);
        uic.Find("AdvancedPanel").gameObject.SetActive(false);

        uic.Find("FunctionlessCheckbox").gameObject.SetActive(true);
        uic.Find("FunctionlessText").gameObject.SetActive(true);

        GetComponent<ObjectsPanelController>().canBeShown = true;

        panelSelectScript.currentPanel = "ObjectsPanel";
        sc.PlaySound("plip");
    }
    public void PanelZoneObjects()
    {
        uic.Find("TilesPanel").gameObject.SetActive(false);
        uic.Find("PropertiesPanel").gameObject.SetActive(false);
        uic.Find("ZonesPanel").gameObject.SetActive(true);
        uic.Find("FilePanel").gameObject.SetActive(false);
        uic.Find("AdvancedPanel").gameObject.SetActive(false);

        uic.Find("FunctionlessCheckbox").gameObject.SetActive(false);
        uic.Find("FunctionlessText").gameObject.SetActive(false);

        GetComponent<ObjectsPanelController>().canBeShown = false;

        panelSelectScript.currentPanel = "ZonesPanel";
        sc.PlaySound("plip");
    }
    public void PanelProperties()
    {
        uic.Find("TilesPanel").gameObject.SetActive(false);
        uic.Find("PropertiesPanel").gameObject.SetActive(true);
        uic.Find("ZonesPanel").gameObject.SetActive(false);
        uic.Find("FilePanel").gameObject.SetActive(false);
        uic.Find("AdvancedPanel").gameObject.SetActive(false);

        uic.Find("FunctionlessCheckbox").gameObject.SetActive(false);
        uic.Find("FunctionlessText").gameObject.SetActive(false);

        GetComponent<ObjectsPanelController>().canBeShown = false;

        panelSelectScript.currentPanel = "PropertiesPanel";
        sc.PlaySound("plip");
    }
    public void PanelAdvanced()
    {
        uic.Find("TilesPanel").gameObject.SetActive(false);
        uic.Find("PropertiesPanel").gameObject.SetActive(false);
        uic.Find("ZonesPanel").gameObject.SetActive(false);
        uic.Find("FilePanel").gameObject.SetActive(false);
        uic.Find("AdvancedPanel").gameObject.SetActive(true);

        uic.Find("FunctionlessCheckbox").gameObject.SetActive(false);
        uic.Find("FunctionlessText").gameObject.SetActive(false);

        GetComponent<ObjectsPanelController>().canBeShown = false;

        panelSelectScript.currentPanel = "AdvancedPanel";
        sc.PlaySound("plip");
    }
    public void LayerGround()
    {
        layerControllerScript.currentLayer = 1;
        sc.PlaySound("plip");
    }
    public void LayerUnderground()
    {
        layerControllerScript.currentLayer = 0;
        sc.PlaySound("plip");
    }
    public void LayerVents()
    {
        layerControllerScript.currentLayer = 2;
        sc.PlaySound("plip");
    }
    public void LayerRoof()
    {
        layerControllerScript.currentLayer = 3;
        sc.PlaySound("plip");
    }
    public void LayerZones()
    {
        layerControllerScript.currentLayer = 4;
        sc.PlaySound("plip");
    }
    public void ObjectsLeft()
    {
        GetComponent<ObjectsPanelController>().objectPanelNum--;
        if(GetComponent<ObjectsPanelController>().objectPanelNum < 0)
        {
            GetComponent<ObjectsPanelController>().objectPanelNum = 15;
        }
        sc.PlaySound("plip");
    }
    public void ObjectsRight()
    {
        GetComponent<ObjectsPanelController>().objectPanelNum++;
        if(GetComponent<ObjectsPanelController>().objectPanelNum > 15)
        {
            GetComponent<ObjectsPanelController>().objectPanelNum = 0;
        }
        sc.PlaySound("plip");
    }
    public void AdvancedHelp()
    {
        DeactivateAdvancedButtons();
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("AdvancedHelpPanel").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void AdvancedButton(BaseEventData data)
    {
        var pd = data as PointerEventData;
        if (pd == null)
        {
            return;
        }

        var clicked = pd.pointerPress ?? pd.pointerCurrentRaycast.gameObject ?? gameObject;

        sc.PlaySound("plip");

        string msg = "";
        switch (clicked.name)
        {
            case "SpeechButton":
                msg = "Select a custom speech file.";
                break;
            case "TooltipsButton":
                msg = "Select a custom tooltips file.";
                break;
            case "ItemsButton":
                msg = "Select a custom items file.";
                break;
        }

        ExtensionFilter[] extensions = new ExtensionFilter[]
        {
            new ExtensionFilter("Text Files", "ini")
        };

        switch (clicked.name)
        {
            case "SpeechButton":
                try
                {
                    speechPath = StandaloneFileBrowser.OpenFilePanel(msg, "", extensions, false)[0];
                }
                catch
                {
                    speechPath = null;
                }
                if (!string.IsNullOrEmpty(speechPath))
                {
                    uic.Find("AdvancedPanel").Find("SpeechResultText").GetComponent<TextMeshProUGUI>().text = "Custom";
                }
                else
                {
                    uic.Find("AdvancedPanel").Find("SpeechResultText").GetComponent<TextMeshProUGUI>().text = "Normal";
                }
                break;
            case "TooltipsButton": //unused
                try
                {
                    tooltipsPath = StandaloneFileBrowser.OpenFilePanel(msg, "", extensions, false)[0];
                }
                catch
                {
                    tooltipsPath = null;
                }
                if (!string.IsNullOrEmpty(tooltipsPath))
                {
                    uic.Find("AdvancedPanel").Find("TooltipsResultText").GetComponent<TextMeshProUGUI>().text = "Custom";
                }
                else
                {
                    uic.Find("AdvancedPanel").Find("TooltipsResultText").GetComponent<TextMeshProUGUI>().text = "Normal";
                }
                break;
            case "ItemsButton":
                try
                {
                    itemsPath = StandaloneFileBrowser.OpenFilePanel(msg, "", extensions, false)[0];
                }
                catch
                {
                    itemsPath = null;
                }
                if (!string.IsNullOrEmpty(itemsPath))
                {
                    uic.Find("AdvancedPanel").Find("ItemsResultText").GetComponent<TextMeshProUGUI>().text = "Custom";
                }
                else
                {
                    uic.Find("AdvancedPanel").Find("ItemsResultText").GetComponent<TextMeshProUGUI>().text = "Normal";
                }
                break;
        }
    }
    public void AdvancedCancel(BaseEventData data)
    {
        var pd = data as PointerEventData;
        if (pd == null)
        {
            return;
        }

        var clicked = pd.pointerPress ?? pd.pointerCurrentRaycast.gameObject ?? gameObject;

        switch (clicked.name)
        {
            case "SpeechCancel":
                uic.Find("AdvancedPanel").Find("SpeechResultText").GetComponent<TextMeshProUGUI>().text = "Normal";
                break;
            case "TooltipsCancel":
                uic.Find("AdvancedPanel").Find("TooltipsResultText").GetComponent<TextMeshProUGUI>().text = "Normal";
                break;
            case "ItemsCancel":
                uic.Find("AdvancedPanel").Find("ItemsResultText").GetComponent<TextMeshProUGUI>().text = "Normal";
                break;
        }
        sc.PlaySound("plip");
    }
    public void AdvancedAdd(BaseEventData data)
    {
        var pd = data as PointerEventData;
        if (pd == null)
        {
            return;
        }

        var clicked = pd.pointerPress ?? pd.pointerCurrentRaycast.gameObject ?? gameObject;

        sc.PlaySound("plip");

        switch (clicked.name)
        {
            case "SpeechAdd":
                string content = Resources.Load<TextAsset>("Speech").text;

                var extensions = new ExtensionFilter[]
                {
                    new ExtensionFilter("Text Files", "ini"),
                    new ExtensionFilter("All Files", "*")
                };

                string path = StandaloneFileBrowser.SaveFilePanel(
                    "Download Speech File",
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "Speech",
                    extensions
                );

                if (!string.IsNullOrEmpty(path))
                {
                    File.WriteAllText(path, content, Encoding.UTF8);
                }
                break;
            case "TooltipsAdd": //unused
                string content1 = Resources.Load<TextAsset>("Tooltips").text;

                var extensions1 = new ExtensionFilter[]
                {
                    new ExtensionFilter("Text Files", "ini"),
                    new ExtensionFilter("All Files", "*")
                };

                string path1 = StandaloneFileBrowser.SaveFilePanel(
                    "Download Tooltips File",
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "Tooltips",
                    extensions1
                );

                if (!string.IsNullOrEmpty(path1))
                {
                    File.WriteAllText(path1, content1, Encoding.UTF8);
                }
                break;
            case "ItemsAdd":
                string content2 = Resources.Load<TextAsset>("Items").text;

                var extensions2 = new ExtensionFilter[]
                {
                    new ExtensionFilter("Text Files", "ini"),
                    new ExtensionFilter("All Files", "*")
                };

                string path2 = StandaloneFileBrowser.SaveFilePanel(
                    "Download Items File",
                    Environment.GetFolderPath(Environment.SpecialFolder.Desktop),
                    "Items",
                    extensions2
                );

                if (!string.IsNullOrEmpty(path2))
                {
                    File.WriteAllText(path2, content2, Encoding.UTF8);
                }
                break;
        }
    }
    public void AdvancedMusic()
    {
        uic.Find("MusicSelectMenu").gameObject.SetActive(true);
        DeactivateAdvancedButtons();
        uic.Find("Black").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void MusicSelect(BaseEventData data)
    {
        var pd = data as PointerEventData;
        if (pd == null)
        {
            return;
        }

        bool choseValid = true;
        var clicked = pd.pointerPress ?? pd.pointerCurrentRaycast.gameObject ?? gameObject;

        sc.PlaySound("plip");
        if (clicked.name != "CustomButton")
        {
            string whatPrison = "";
            foreach (Transform child in clicked.transform)
            {
                whatPrison = child.GetComponent<TextMeshProUGUI>().text;
                break;
            }

            uic.Find("AdvancedPanel").Find("MusicResultText").GetComponent<TextMeshProUGUI>().text = smc.prisonDict[whatPrison];
        }
        else
        {
            ExtensionFilter[] extensions = new ExtensionFilter[]
            {
                new ExtensionFilter("Zip Files", "zip")
            };

            try
            {
                musicPath = StandaloneFileBrowser.OpenFilePanel("Select a music pack.", "", extensions, false)[0];
            }
            catch 
            {
                choseValid = false;
                musicPath = null; 
            }

            if (!string.IsNullOrEmpty(musicPath))
            {
                uic.Find("AdvancedPanel").Find("MusicResultText").GetComponent<TextMeshProUGUI>().text = "Custom";
            }
        }

        if (choseValid)
        {
            uic.Find("Black").gameObject.SetActive(false);
            uic.Find("MusicSelectMenu").gameObject.SetActive(false);
            ReactivateAdvancedButtons();
        }
    }
    public void HelpClose()
    {
        ReactivateAdvancedButtons();
        uic.Find("Black").gameObject.SetActive(false);
        uic.Find("AdvancedHelpPanel").gameObject.SetActive(false);
        sc.PlaySound("close");
    }
    public void TilesetClose()
    {
        StartCoroutine(TilesetCloseWait());
    }
    private IEnumerator TilesetCloseWait()
    {
        yield return new WaitForEndOfFrame();
        uic.Find("Black").gameObject.SetActive(false);
        uic.Find("TilesetPanel").gameObject.SetActive(false);
        sc.PlaySound("close");
    }
    public void TilesetHelp()
    {
        //hi
    }
    public void TilesetAddPreset()
    {
        //hi
    }
    public void TilesEdit()
    {
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("TilesetPanel").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void Origin()
    {
        camera.position = new Vector3(((gridScript.sizeX * 1.6f) / 2f) - .8f, ((gridScript.sizeY * 1.6f) / 2f) - .8f, -1);
        sc.PlaySound("plip");
    }
    public void Quit()
    {
        uic.Find("Black").gameObject.SetActive(true);
        uic.Find("ExitPanel").gameObject.SetActive(true);
        sc.PlaySound("open");
    }
    public void CollapseMenu()
    {
        List<string> thingsToCollapse = new List<string>
        {
            "TilesPanel", "PropertiesPanel", "ZonesPanel",
            "FilePanel", "AdvancedPanel", "WaypointsPanel",
            "CellsPanel", "SecurityPanel", "JobsPanel", "SSJobsPanel",
            "GymPanel", "MiscPanel", "DoorsPanel",
            "ZiplinePanel", "SpecialPanel", "ETPanel",
            "DTAF1Panel", "DTAF2Panel", "Christmas1Panel",
            "Christmas2Panel", "ItemsPanel", "ObjectsArrowsPanel",
            "CollapseButton", "FunctionlessCheckbox", "FunctionlessText",
            "GroundButton", "UndergroundButton", "VentsButton",
            "RoofButton", "ZonesButton", "MenuPanel"
        };
        //-582.5

        if (!menuIsCollapsed)
        {
            foreach(Transform thing in uic)
            {
                if (thingsToCollapse.Contains(thing.name))
                {
                    thing.localPosition += new Vector3(-535f, 0, 0);
                }
            }
            SpriteState spriteState = uic.Find("CollapseButton").GetComponent<Button>().spriteState;
            spriteState.highlightedSprite = Resources.Load<Sprite>("Map Editor Resources/UI/menurightpressed");
            uic.Find("CollapseButton").GetComponent<Button>().spriteState = spriteState;
            uic.Find("CollapseButton").GetComponent<Image>().sprite = Resources.Load<Sprite>("Map Editor Resources/UI/menuright");
            sc.PlaySound("close");
            menuIsCollapsed = true;
        }
        else
        {
            foreach (Transform thing in uic)
            {
                if (thingsToCollapse.Contains(thing.name))
                {
                    thing.localPosition += new Vector3(535f, 0, 0);
                }
            }
            SpriteState spriteState = uic.Find("CollapseButton").GetComponent<Button>().spriteState;
            spriteState.highlightedSprite = Resources.Load<Sprite>("Map Editor Resources/UI/menuleftpressed");
            uic.Find("CollapseButton").GetComponent<Button>().spriteState = spriteState;
            uic.Find("CollapseButton").GetComponent<Image>().sprite = Resources.Load<Sprite>("Map Editor Resources/UI/menuleft");
            sc.PlaySound("open");
            menuIsCollapsed = false;
        }
    }
    public void ExitYes()
    {
        sc.PlaySound("rumble");
        StartCoroutine(ExitYesWait());
    }
    private IEnumerator ExitYesWait()
    {
        blocker.GetComponent<Animator>().enabled = true;
        yield return new WaitForSeconds(.6f);
        blocker.GetComponent<Animator>().enabled = false;
        Addressables.LoadSceneAsync("Main Menu");
        GetGivenData.instance.GetComponent<DumperStartStop>().isGoingToMainMenu = true;
    }
    public void ExitNo()
    {
        uic.Find("Black").gameObject.SetActive(false);
        uic.Find("ExitPanel").gameObject.SetActive(false);
        sc.PlaySound("close");
    }
    public void SpecialObject(BaseEventData data)
    {
        StartCoroutine(SpecialObjectWait(data));
    }
    private IEnumerator SpecialObjectWait(BaseEventData data)
    {
        yield return new WaitForEndOfFrame();
        
        var pd = data as PointerEventData;
        if (pd == null)
        {
            yield break; ;
        }

        var clicked = pd.pointerPress ?? pd.pointerCurrentRaycast.gameObject ?? gameObject;

        string type = clicked.GetComponent<SpecialButtonTypeContainer>().type; //desk, blueSign, whiteSign, item

        Transform currentObject = null;
        Transform currentCanvas = clicked.transform.parent;

        string layer = "";
        switch (layerControllerScript.currentLayer)
        {
            case 0:
                layer = "Underground";
                break;
            case 1:
                layer = "Ground";
                break;
            case 2:
                layer = "Vent";
                break;
            case 3:
                layer = "Roof";
                break;
        }

        foreach (Transform obj in tiles.Find(layer + "Objects"))
        {
            float distance = Vector2.Distance(obj.position, currentCanvas.position);
            if (distance <= .01f)
            {
                currentObject = obj;
                break;
            }
        }

        switch (type)
        {
            case "item":
                GetComponent<MEItemController>().currentItem = currentObject;
                uic.Find("ItemSpecialPanel").gameObject.SetActive(true);
                break;
            case "desk":
                GetComponent<MEDeskController>().currentDesk = currentObject;
                GetComponent<MEDeskController>().SetIDs();
                uic.Find("DeskPanel").gameObject.SetActive(true);
                break;
            case "blueSign":
                GetComponent<MESignController>().currentSign = currentObject;
                uic.Find("BlueSignPanel").gameObject.SetActive(true);
                break;
            case "whiteSign":
                GetComponent<MESignController>().currentSign = currentObject;
                uic.Find("WhiteSignPanel").gameObject.SetActive(true);
                break;
            case "workDoor":
                GetComponent<MEJobController>().currentDoor = currentObject;
                Picker picker = uic.Find("WorkDoorPanel").Find("JobPicker").GetComponent<Picker>();
                if (!validJobs.Contains(currentObject.GetComponent<MEJobContainer>().job))
                {
                    currentObject.GetComponent<MEJobContainer>().job = "None";
                }
                picker.currentIndex = validJobs.IndexOf(currentObject.GetComponent<MEJobContainer>().job);
                uic.Find("WorkDoorPanel").gameObject.SetActive(true);
                break;
            case "setWaypoint":
                GetComponent<MESetWaypointController>().currentWaypoint = currentObject;
                GetComponent<MESetWaypointController>().SetNums();
                uic.Find("SetWaypointPanel").gameObject.SetActive(true);
                break;
        }
        uic.Find("Black").gameObject.SetActive(true);
        DeactivateButtonsForSpecialObjects();
        sc.PlaySound("open");
    }
    public void ItemSpecialChange()
    {
        GetComponent<MEItemController>().currentItem.GetComponent<MEItemIDContainer>().id = Convert.ToInt32(uic.Find("ItemSpecialPanel").Find("IDInput").GetComponent<TMP_InputField>().text);
        ItemSpecialCancel();
        sc.PlaySound("plip");
    }
    public void ItemSpecialCancel()
    {
        uic.Find("ItemSpecialPanel").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(false);
        ActivateButtonsForSpecialObjects();
        sc.PlaySound("close");
    }
    public void DeskSlot(BaseEventData data)
    {
        var pd = data as PointerEventData;
        if (pd == null)
        {
            return;
        }

        var clicked = pd.pointerPress ?? pd.pointerCurrentRaycast.gameObject ?? gameObject;

        int slotNum = Convert.ToInt32(clicked.name);
        GetComponent<MEDeskController>().SelectSlot(slotNum);
        sc.PlaySound("plip");
    }
    public void WorkDoorClose()
    {
        GetComponent<MEJobController>().currentDoor.GetComponent<MEJobContainer>().job = validJobs[uic.Find("WorkDoorPanel").Find("JobPicker").GetComponent<Picker>().currentIndex];
        Debug.Log("setting job to " + GetComponent<MEJobController>().currentDoor.GetComponent<MEJobContainer>().job);
        uic.Find("WorkDoorPanel").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(false);
        ActivateButtonsForSpecialObjects();
        sc.PlaySound("close");
    }
    public void SetWaypointClose()
    {
        GetComponent<MESetWaypointController>().currentWaypoint.GetComponent<MESetWaypointContainer>().id = Convert.ToInt32(uic.Find("SetWaypointPanel").Find("IDNum").GetComponent<TMP_InputField>().text);
        GetComponent<MESetWaypointController>().currentWaypoint.GetComponent<MESetWaypointContainer>().order = Convert.ToInt32(uic.Find("SetWaypointPanel").Find("OrderNum").GetComponent<TMP_InputField>().text);
        uic.Find("SetWaypointPanel").gameObject.SetActive(false);
        uic.Find("Black").gameObject.SetActive(false);
        ActivateButtonsForSpecialObjects();
        sc.PlaySound("close");
    }

    private Sprite ConvertPNGToSprite(string path)
    {
        byte[] pngBytes = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(pngBytes);

        texture.filterMode = FilterMode.Point;

        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100.0f);
    }
    private Sprite TextureToSprite(Texture2D texture)
    {
        return Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f), // pivot in the center
            100f,                     // pixels per unit
            0,
            SpriteMeshType.FullRect
        );
    }
    private Texture2D textureCornerGet(Texture2D source, int sizeX, int sizeY)
    {
        Color[] pixels = source.GetPixels(0, 0, sizeX, sizeY);

        Texture2D cornerTex = new Texture2D(sizeX, sizeY, source.format, false);
        cornerTex.SetPixels(pixels);
        cornerTex.Apply();
        cornerTex.filterMode = FilterMode.Point;

        return cornerTex;
    }
    private void DeactivateAdvancedButtons()
    {
        Transform advanced = uic.Find("AdvancedPanel");

        advanced.Find("SpeechButton").GetComponent<Button>().enabled = false;
        advanced.Find("SpeechCancel").GetComponent<Button>().enabled = false;
        advanced.Find("SpeechAdd").GetComponent<Button>().enabled = false;
        advanced.Find("MusicButton").GetComponent<Button>().enabled = false;
        advanced.Find("ItemsButton").GetComponent<Button>().enabled = false;
        advanced.Find("ItemsCancel").GetComponent<Button>().enabled = false;
        advanced.Find("ItemsAdd").GetComponent<Button>().enabled = false;
        advanced.Find("HelpButton").GetComponent<Button>().enabled = false;
        advanced.Find("SpeechButton").GetComponent<EventTrigger>().enabled = false;
        advanced.Find("SpeechCancel").GetComponent<EventTrigger>().enabled = false;
        advanced.Find("SpeechAdd").GetComponent<EventTrigger>().enabled = false;
        advanced.Find("MusicButton").GetComponent<EventTrigger>().enabled = false;
        advanced.Find("ItemsButton").GetComponent<EventTrigger>().enabled = false;
        advanced.Find("ItemsCancel").GetComponent<EventTrigger>().enabled = false;
        advanced.Find("ItemsAdd").GetComponent<EventTrigger>().enabled = false;
        advanced.Find("HelpButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("FileButton").GetComponent<Button>().enabled = false;
        uic.Find("FileButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("TilesButton").GetComponent<Button>().enabled = false;
        uic.Find("TilesButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("ObjectsButton").GetComponent<Button>().enabled = false;
        uic.Find("ObjectsButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("PropertiesButton").GetComponent<Button>().enabled = false;
        uic.Find("PropertiesButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("GroundButton").GetComponent<Button>().enabled = false;
        uic.Find("GroundButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("UndergroundButton").GetComponent<Button>().enabled = false;
        uic.Find("UndergroundButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("VentsButton").GetComponent<Button>().enabled = false;
        uic.Find("VentsButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("RoofButton").GetComponent<Button>().enabled = false;
        uic.Find("RoofButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("ZoneObjectsButton").GetComponent<Button>().enabled = false;
        uic.Find("ZoneObjectsButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("AdvancedButton").GetComponent<Button>().enabled = false;
        uic.Find("AdvancedButton").GetComponent<EventTrigger>().enabled = false;
        canvases.gameObject.SetActive(false);
    }
    private void ReactivateAdvancedButtons()
    {
        Transform advanced = uic.Find("AdvancedPanel");

        advanced.Find("SpeechButton").GetComponent<Button>().enabled = true;
        advanced.Find("SpeechCancel").GetComponent<Button>().enabled = true;
        advanced.Find("SpeechAdd").GetComponent<Button>().enabled = true;
        advanced.Find("MusicButton").GetComponent<Button>().enabled = true;
        advanced.Find("ItemsButton").GetComponent<Button>().enabled = true;
        advanced.Find("ItemsCancel").GetComponent<Button>().enabled = true;
        advanced.Find("ItemsAdd").GetComponent<Button>().enabled = true;
        advanced.Find("HelpButton").GetComponent<Button>().enabled = true;
        advanced.Find("SpeechButton").GetComponent<EventTrigger>().enabled = true;
        advanced.Find("SpeechCancel").GetComponent<EventTrigger>().enabled = true;
        advanced.Find("SpeechAdd").GetComponent<EventTrigger>().enabled = true;
        advanced.Find("MusicButton").GetComponent<EventTrigger>().enabled = true;
        advanced.Find("ItemsButton").GetComponent<EventTrigger>().enabled = true;
        advanced.Find("ItemsCancel").GetComponent<EventTrigger>().enabled = true;
        advanced.Find("ItemsAdd").GetComponent<EventTrigger>().enabled = true;
        advanced.Find("HelpButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("FileButton").GetComponent<Button>().enabled = true;
        uic.Find("FileButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("TilesButton").GetComponent<Button>().enabled = true;
        uic.Find("TilesButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("ObjectsButton").GetComponent<Button>().enabled = true;
        uic.Find("ObjectsButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("PropertiesButton").GetComponent<Button>().enabled = true;
        uic.Find("PropertiesButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("GroundButton").GetComponent<Button>().enabled = true;
        uic.Find("GroundButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("UndergroundButton").GetComponent<Button>().enabled = true;
        uic.Find("UndergroundButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("VentsButton").GetComponent<Button>().enabled = true;
        uic.Find("VentsButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("RoofButton").GetComponent<Button>().enabled = true;
        uic.Find("RoofButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("ZoneObjectsButton").GetComponent<Button>().enabled = true;
        uic.Find("ZoneObjectsButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("AdvancedButton").GetComponent<Button>().enabled = true;
        uic.Find("AdvancedButton").GetComponent<EventTrigger>().enabled = true;
        canvases.gameObject.SetActive(true);
    }
    private void DeactivateButtonsForSpecialObjects()
    {
        uic.Find("FileButton").GetComponent<Button>().enabled = false;
        uic.Find("FileButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("TilesButton").GetComponent<Button>().enabled = false;
        uic.Find("TilesButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("ObjectsButton").GetComponent<Button>().enabled = false;
        uic.Find("ObjectsButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("PropertiesButton").GetComponent<Button>().enabled = false;
        uic.Find("PropertiesButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("GroundButton").GetComponent<Button>().enabled = false;
        uic.Find("GroundButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("UndergroundButton").GetComponent<Button>().enabled = false;
        uic.Find("UndergroundButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("VentsButton").GetComponent<Button>().enabled = false;
        uic.Find("VentsButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("RoofButton").GetComponent<Button>().enabled = false;
        uic.Find("RoofButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("ZoneObjectsButton").GetComponent<Button>().enabled = false;
        uic.Find("ZoneObjectsButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("AdvancedButton").GetComponent<Button>().enabled = false;
        uic.Find("AdvancedButton").GetComponent<EventTrigger>().enabled = false;
        uic.Find("CollapseButton").GetComponent<Button>().enabled = false;
        uic.Find("CollapseButton").GetComponent<EventTrigger>().enabled = false;
        try
        {
            uic.Find(panelSelectScript.currentPanel).gameObject.SetActive(false);
        }
        catch { }
        if(panelSelectScript.currentPanel == "ObjectsPanel")
        {
            GetComponent<ObjectsPanelController>().canBeShown = false;
        }
        canvases.gameObject.SetActive(false);
    }
    private void ActivateButtonsForSpecialObjects()
    {
        uic.Find("FileButton").GetComponent<Button>().enabled = true;
        uic.Find("FileButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("TilesButton").GetComponent<Button>().enabled = true;
        uic.Find("TilesButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("ObjectsButton").GetComponent<Button>().enabled = true;
        uic.Find("ObjectsButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("PropertiesButton").GetComponent<Button>().enabled = true;
        uic.Find("PropertiesButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("GroundButton").GetComponent<Button>().enabled = true;
        uic.Find("GroundButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("UndergroundButton").GetComponent<Button>().enabled = true;
        uic.Find("UndergroundButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("VentsButton").GetComponent<Button>().enabled = true;
        uic.Find("VentsButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("RoofButton").GetComponent<Button>().enabled = true;
        uic.Find("RoofButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("ZoneObjectsButton").GetComponent<Button>().enabled = true;
        uic.Find("ZoneObjectsButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("AdvancedButton").GetComponent<Button>().enabled = true;
        uic.Find("AdvancedButton").GetComponent<EventTrigger>().enabled = true;
        uic.Find("CollapseButton").GetComponent<Button>().enabled = true;
        uic.Find("CollapseButton").GetComponent<EventTrigger>().enabled = true;
        try
        {
            uic.Find(panelSelectScript.currentPanel).gameObject.SetActive(true);
        }
        catch { }
        if (panelSelectScript.currentPanel == "ObjectsPanel")
        {
            GetComponent<ObjectsPanelController>().canBeShown = true;
        }
        canvases.gameObject.SetActive(true);
    }
    private Sprite MakeColorTransparent(Sprite source, Color color) //ts ai sorry
    {
        Texture2D sourceTexture = source.texture;

        Rect rect = source.rect;
        Color[] pixels = sourceTexture.GetPixels(
            (int)rect.x,
            (int)rect.y,
            (int)rect.width,
            (int)rect.height
        );

        for (int i = 0; i < pixels.Length; i++)
        {
            if (pixels[i] == color)
            {
                pixels[i].a = 0f;
            }
        }

        Texture2D newTexture = new Texture2D(
            (int)rect.width,
            (int)rect.height,
            TextureFormat.RGBA32,
            false
        );

        newTexture.SetPixels(pixels);
        newTexture.filterMode = FilterMode.Point;
        newTexture.Apply();

        return Sprite.Create(
            newTexture,
            new Rect(0, 0, newTexture.width, newTexture.height),
            new Vector2(
                source.pivot.x / source.rect.width,
                source.pivot.y / source.rect.height
            ),
            source.pixelsPerUnit
        );
    }
    private Sprite RemoveBottomTwoRows(Sprite original) //ts ai
    {
        Texture2D texture = original.texture;

        // Get the sprite's pixels (accounting for its position in the texture atlas)
        Rect rect = original.textureRect;
        Color[] pixels = texture.GetPixels(
            (int)rect.x,
            (int)rect.y,
            (int)rect.width,
            (int)rect.height
        );

        int width = (int)rect.width;
        int height = (int)rect.height;

        // Make the bottom two rows transparent
        for (int y = 0; y < 2 && y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                pixels[y * width + x].a = 0f;
            }
        }

        // Create a new texture and sprite
        Texture2D newTexture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        newTexture.filterMode = FilterMode.Point;
        newTexture.SetPixels(pixels);
        newTexture.Apply();

        return Sprite.Create(
            newTexture,
            new Rect(0, 0, width, height),
            original.pivot / new Vector2(width, height),
            original.pixelsPerUnit
        );
    }
}
