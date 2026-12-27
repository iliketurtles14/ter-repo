using UnityEngine;
using System.IO;
using System.IO.Compression;
using TMPro;
using System.Text.RegularExpressions;
using NUnit.Framework;
using System.Collections.Generic;
using System;
using UnityEngine.Rendering.UI;
using System.Collections;

public class ExportMap : MonoBehaviour
{
    public Transform tiles;
    private string text;
    public Transform uic;

    private Vector2 mapSize;
    private Dictionary<int, string> jobDict = new Dictionary<int, string>
    {
        { 0, "" }, { 1, "Janitor" }, { 2, "Woodshop" }, { 3, "Gardening" }, { 4, "Metalshop" },
        { 5, "Laundry" }, { 6, "Deliveries" }, { 7, "Kitchen" }, { 8, "Mailman" }, { 9, "Tailor" },
        { 10, "Library" }, { 11, "Manure Control" }, { 12, "Taskmaster" }, { 13, "Toymaker" },
        { 14, "Letter Organization" }
    };
    private bool hasCustomTiles;
    private bool hasCustomGround;
    private bool hasCustomMusic;
    private bool hasCustomIcon;
    private bool hasCustomItems;
    private bool hasCustomSpeech;
    public void Export()
    {
        SubMenuController smc = GetComponent<SubMenuController>();
        text = "";
        SetProperties();
        if (smc.customTileAttributes)
        {
            SetCustomTileAttributes();
        }
        SetRoutine();
        SetJobs();
        SetTiles();
        SetZones();
        SetObjectProperties();
        ZipFiles();
    }
    private void SetProperties()
    {
        Transform properties = uic.Find("PropertiesPanel");
        Transform advanced = uic.Find("AdvancedPanel");
        Transform npc = uic.Find("NPCPanel");
        SubMenuController subMenuControllerScript = GetComponent<SubMenuController>();

        text += "[Properties]\n";
        text += "Version=" + Application.version + "\n";
        text += "MapName=" + properties.Find("NameInputField").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text + "\n";
        List<Transform> notePanels = new List<Transform>
        {
            uic.Find("NotePanel").Find("NormalNote"), uic.Find("NotePanel").Find("NoSigNote"),
            uic.Find("NotePanel").Find("DTAFNote"), uic.Find("NotePanel").Find("ETNote")
        };
        int noteType = uic.Find("NotePanel").Find("OptionsPanel").Find("NotePicker").GetComponent<Picker>().currentIndex;
        text += "Note=" + Regex.Escape(notePanels[noteType].Find("NoteInputField").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text) + "\n";
        text += "NoteType=" + noteType.ToString() + "\n";
        if(noteType == 0)
        {
            text += "Warden=" + notePanels[noteType].Find("WardenInputField").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text + "\n";
        }
        else
        {
            text += "Warden=\n";
        }
        text += "UseDiffWardenName=" + subMenuControllerScript.diffWardenName + "\n";
        text += "DiffWardenName=" + uic.Find("NotePanel").Find("OptionsPanel").Find("WardenInputField").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "UseAlcaNote=" + subMenuControllerScript.alcaNote + "\n";
        text += "AlcaNote=" + Regex.Escape(uic.Find("NotePanel").Find("AlcaNote").Find("NoteInputField").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text) + "\n";
        text += "Guards=" + properties.Find("GuardsNum").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "Inmates=" + properties.Find("InmatesNum").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "Tileset=" + properties.Find("TilesetResultText").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "Ground=" + properties.Find("GroundResultText").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "Music=" + advanced.Find("MusicResultText").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "Speech=" + advanced.Find("SpeechResultText").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "Items=" + advanced.Find("ItemsResultText").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "Icon=" + properties.Find("IconResultText").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "NPCLevel=" + properties.Find("NPCLevelNum").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "Grounds=" + properties.Find("GroundsResultText").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "Size=" + properties.Find("SizeResultText").GetComponent<TextMeshProUGUI>().text + "\n";
        text += "Hint1=" + Regex.Escape(uic.Find("HintPanel").Find("Hint1Input").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text) + "\n";
        text += "Hint2=" + Regex.Escape(uic.Find("HintPanel").Find("Hint2Input").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text) + "\n";
        text += "Hint3=" + Regex.Escape(uic.Find("HintPanel").Find("Hint3Input").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text) + "\n";
        text += "Snowing=" + subMenuControllerScript.snowing + "\n";
        text += "StunRods=" + subMenuControllerScript.stunRods + "\n";
        text += "SSVisitors=" + subMenuControllerScript.ssVisitors + "\n";
        text += "PerksMsgs=" + subMenuControllerScript.perksMsgs + "\n";
        text += "Tutorial=" + subMenuControllerScript.tutorial + "\n";
        text += "WardenCharacter=" + npc.Find("WardenPicker").GetComponent<Picker>().currentIndex.ToString() + "\n";
        text += "NPCCharacter=" + npc.Find("NPCBodyPicker").GetComponent<Picker>().currentIndex.ToString() + "\n";
        text += "NPCOutfit=" + npc.Find("NPCOutfitPicker").GetComponent<Picker>().currentIndex.ToString() + "\n";
        text += "PlayerCharacter=" + npc.Find("PlayerBodyPicker").GetComponent<Picker>().currentIndex.ToString() + "\n";
        text += "PlayerOutfit=" + npc.Find("PlayerOutfitPicker").GetComponent<Picker>().currentIndex.ToString() + "\n";
        text += "CustomTileAttributes=" + subMenuControllerScript.customTileAttributes + "\n";

        //set the mapSize variable for empty tile placing
        string sizeStr = properties.Find("SizeResultText").GetComponent<TextMeshProUGUI>().text;
        string[] sizeParts = sizeStr.Split('x');
        int sizeX = Convert.ToInt32(sizeParts[0]);
        int sizeY = Convert.ToInt32(sizeParts[1]);
        mapSize = new Vector2(sizeX, sizeY);

        //for zipping files later
        hasCustomTiles = properties.Find("TilesetResultText").GetComponent<TextMeshProUGUI>().text == "Custom";
        hasCustomGround = properties.Find("GroundResultText").GetComponent<TextMeshProUGUI>().text == "Custom";
        hasCustomMusic = advanced.Find("MusicResultText").GetComponent<TextMeshProUGUI>().text == "Custom";
        hasCustomSpeech = advanced.Find("SpeechResultText").GetComponent<TextMeshProUGUI>().text == "Custom";
        hasCustomItems = advanced.Find("ItemsResultText").GetComponent<TextMeshProUGUI>().text == "Custom";
        hasCustomIcon = properties.Find("IconResultText").GetComponent<TextMeshProUGUI>().text == "Custom";
    }
    private void SetCustomTileAttributes()
    {
        text += "\n";
        text += "[TileAttributes]\n";
        METilesetMenu tm = uic.Find("TilesetPanel").GetComponent<METilesetMenu>();
        for(int i = 0; i < 100; i++)
        {
            Tile tile = tm.tileList[i];
            text += "tile" + i.ToString() + "=" + tile.type.ToString() + ";" + tile.roofLedgeType.ToString() + ";" + tile.roofFloorHeight.ToString() + ";" + tile.drawsShads + ";" + tile.drawAbovePlayer + ";" + tile.canPath + ";" + tile.belowShads + ";" + tile.seeThrough + ";" + tile.isBroken + "\n";
        }
    }
    private void SetRoutine()
    {
        Transform routinePanel = uic.Find("RoutinePanel");
        Transform routineGrid1 = routinePanel.Find("RoutineInputGrid1");
        Transform routineGrid2 = routinePanel.Find("RoutineInputGrid2");

        text += "\n";
        text += "[Routine]\n";
        for(int i = 0; i < 24; i++)
        {
            string str = i.ToString();
            if(str.Length < 2)
            {
                str = "0" + str;
            }
            if(i < 12)
            {
                text += str + "=" + routineGrid1.Find(str + ":00Input").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text + "\n";
            }
            else
            {
                text += str + "=" + routineGrid2.Find(str + ":00Input").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text + "\n";
            }

        }
    }
    private void SetJobs()
    {
        Transform jobPanel = uic.Find("JobPanel");
        SubMenuController subMenuControllerScript = GetComponent<SubMenuController>();

        text += "\n";
        text += "[Jobs] \n";
        text += "StartingJob=" + jobDict[jobPanel.Find("StartingJobPicker").GetComponent<Picker>().currentIndex] + "\n";
        text += "Janitor=" + subMenuControllerScript.janitor + "\n";
        text += "Gardening=" + subMenuControllerScript.gardening + "\n";
        text += "Laundry=" + subMenuControllerScript.laundry + "\n";
        text += "Kitchen=" + subMenuControllerScript.kitchen + "\n";
        text += "Tailor=" + subMenuControllerScript.tailor + "\n";
        text += "Woodshop=" + subMenuControllerScript.woodshop + "\n";
        text += "Metalshop=" + subMenuControllerScript.metalshop + "\n";
        text += "Deliveries=" + subMenuControllerScript.deliveries + "\n";
        text += "Mailman=" + subMenuControllerScript.mailman + "\n";
        text += "Library=" + subMenuControllerScript.library + "\n";
        text += "ManureControl=" + subMenuControllerScript.manure + "\n";
        text += "Taskmaster=" + subMenuControllerScript.taskmaster + "\n";
        text += "Toymaker=" + subMenuControllerScript.toymaker + "\n";
        text += "LetterOrganization=" + subMenuControllerScript.letter + "\n";
    }
    private void SetTiles()
    {

        text += "\n";
        
        text += "[GroundTiles]\n";
        foreach (Transform tile in tiles.Find("Ground"))
        {
            if(tile.name != "empty")
            {
                text += tile.name + "=" + Math.Round((tile.position.x + 1.6f) / 1.6f, 1) + "," + Math.Round((tile.position.y + 1.6f) / 1.6f, 1) + "\n";
            }
        }

        //set the empty tiles

        List<Vector2> posList = new List<Vector2>();

        foreach (Transform tile in tiles.Find("Ground"))
        {
            posList.Add(new Vector2(
                (float)Math.Round((tile.position.x + 1.6f) / 1.6f, 1),
                (float)Math.Round((tile.position.y + 1.6f) / 1.6f, 1)
            ));
        }

        Vector2 currentPos;
        for (int x = 0; x < mapSize.x; x++)
        {
            for (int y = 0; y < mapSize.y; y++)
            {
                currentPos = new Vector2(x, y);
                if (!posList.Contains(currentPos))
                {
                    text += "tile100=" + currentPos.x + "," + currentPos.y + "\n";
                }
            }
        }

        text += "\n";
        text += "[VentTiles]\n";
        foreach (Transform tile in tiles.Find("Vent"))
        {
            if (tile.name != "empty")
            {
                text += tile.name + "=" + Math.Round((tile.position.x + 1.6f) / 1.6f, 1) + "," + Math.Round((tile.position.y + 1.6f) / 1.6f, 1) + "\n";
            }
        }
        text += "\n";
        text += "[RoofTiles]\n";
        foreach (Transform tile in tiles.Find("Roof"))
        {
            if(tile.name != "empty")
            {
                text += tile.name + "=" + Math.Round((tile.position.x + 1.6f) / 1.6f, 1) + "," + Math.Round((tile.position.y + 1.6f) / 1.6f, 1) + "\n";
            }
        }
        text += "\n";
        text += "[UndergroundTiles]\n";
        foreach (Transform tile in tiles.Find("Underground"))
        {
            if(tile.name != "empty")
            {
                text += tile.name + "=" + Math.Round((tile.position.x + 1.6f) / 1.6f, 1) + "," + Math.Round((tile.position.y + 1.6f) / 1.6f, 1) + "\n";
            }
        }
        text += "\n";
        text += "[GroundObjects]\n";
        foreach (Transform tile in tiles.Find("GroundObjects"))
        {
            if(tile.name != "empty")
            {
                text += tile.name + "=" + ((tile.position.x + 1.6f) / 1.6f) + "," + ((tile.position.y + 1.6f) / 1.6f) + "\n";
            }
        }
        text += "\n";
        text += "[VentObjects]\n";
        foreach (Transform tile in tiles.Find("VentObjects"))
        {
            if(tile.name != "empty")
            {
                text += tile.name + "=" + ((tile.position.x + 1.6f) / 1.6f) + "," + ((tile.position.y + 1.6f) / 1.6f) + "\n";
            }
        }
        text += "\n";
        text += "[RoofObjects]\n";
        foreach (Transform tile in tiles.Find("RoofObjects"))
        {
            if(tile.name != "empty")
            {
                text += tile.name + "=" + ((tile.position.x + 1.6f) / 1.6f) + "," + ((tile.position.y + 1.6f) / 1.6f) + "\n";
            }
        }
        text += "\n";
        text += "[UndergroundObjects]\n";
        foreach (Transform tile in tiles.Find("UndergroundObjects"))
        {
            if(tile.name != "empty")
            {
                text += tile.name + "=" + ((tile.position.x + 1.6f) / 1.6f) + "," + ((tile.position.y + 1.6f) / 1.6f) + "\n";
            }
        }

    }
    private void SetZones()
    {
        text += "\n";
        text += "[Zones]\n";

        Transform zonesLayer = tiles.Find("Zones");
        foreach(Transform zone in zonesLayer)
        {
            if(zone.name != "empty")
            {
                float posX = Convert.ToSingle(Math.Round((zone.position.x + 1.6f) / 1.6f, 1));
                float posY = Convert.ToSingle(Math.Round((zone.position.y + 1.6f) / 1.6f, 1));
                float sizeX = Convert.ToSingle(Math.Round(zone.GetComponent<SpriteRenderer>().size.x / .16f, 1));
                float sizeY = Convert.ToSingle(Math.Round(zone.GetComponent<SpriteRenderer>().size.y / .16f, 1));
                
                text += zone.name + "=" + posX + "," + posY + ";" + sizeX + "x" + sizeY + "\n";
            }
        }
    }
    private void SetObjectProperties()
    {
        text += "\n";
        text += "[GroundObjectProperties]\n";
        foreach (Transform obj in tiles.Find("GroundObjects"))
        {
            float posX = (obj.position.x + 1.6f) / 1.6f;
            float posY = (obj.position.y + 1.6f) / 1.6f;
            switch (obj.name)
            {
                case "Item":
                    int id = obj.GetComponent<MEItemIDContainer>().id;
                    text += "Item=" + posX + "," + posY + ";" + id + "\n";
                    break;
                case "Item-":
                    id = obj.GetComponent<MEItemIDContainer>().id;
                    text += "Item-=" + posX + "," + posY + ";" + id + "\n";
                    break;
                case "ChristmasDesk":
                case "DTAFSpecialDesk":
                case "ETSpecialDesk":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    foreach (int num in obj.GetComponent<MEDeskListContainer>().ids)
                    {
                        text += num + ",";
                    }
                    text = text.Substring(0, text.Length - 1); //remove last comma
                    text += "\n";
                    break;
                case "DTAFSign":
                case "SSSign":
                case "DTAFPlaque":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    string header = obj.GetComponent<MESignTextContainer>().header;
                    string body = obj.GetComponent<MESignTextContainer>().body;
                    text += "{HEADER}:" + Regex.Escape(header) + "{BODY}:" + Regex.Escape(body) + "\n";
                    break;
                case "WorkDoor":
                    string job = obj.GetComponent<MEJobContainer>().job;
                    text += obj.name + "=" + posX + "," + posY + ";" + job + "\n";
                    break;
                case "InmateSet":
                case "GuardSet":
                case "DTAFShark":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    string wpID = obj.GetComponent<MESetWaypointContainer>().id.ToString();
                    string wpOrder = obj.GetComponent<MESetWaypointContainer>().order.ToString();
                    text += wpID + "," + wpOrder + "\n";
                    break;
            }
        }
        text += "\n";
        text += "[UndergroundObjectProperties]\n";
        foreach (Transform obj in tiles.Find("UndergroundObjects"))
        {
            float posX = (obj.position.x + 1.6f) / 1.6f;
            float posY = (obj.position.y + 1.6f) / 1.6f;
            switch (obj.name)
            {
                case "Item":
                    int id = obj.GetComponent<MEItemIDContainer>().id;
                    text += "Item=" + posX + "," + posY + ";" + id + "\n";
                    break;
                case "Item-":
                    id = obj.GetComponent<MEItemIDContainer>().id;
                    text += "Item-=" + posX + "," + posY + ";" + id + "\n";
                    break;
                case "ChristmasDesk":
                case "DTAFSpecialDesk":
                case "ETSpecialDesk":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    foreach (int num in obj.GetComponent<MEDeskListContainer>().ids)
                    {
                        text += num + ",";
                    }
                    text = text.Substring(0, text.Length - 1); //remove last comma
                    text += "\n";
                    break;
                case "DTAFSign":
                case "SSSign":
                case "DTAFPlaque":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    string header = obj.GetComponent<MESignTextContainer>().header;
                    string body = obj.GetComponent<MESignTextContainer>().body;
                    text += "{HEADER}:" + Regex.Escape(header) + "{BODY}:" + Regex.Escape(body) + "\n";
                    break;
                case "WorkDoor":
                    string job = obj.GetComponent<MEJobContainer>().job;
                    text += obj.name + "=" + posX + "," + posY + ";" + job + "\n";
                    break;
                case "InmateSet":
                case "GuardSet":
                case "DTAFShark":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    string wpID = obj.GetComponent<MESetWaypointContainer>().id.ToString();
                    string wpOrder = obj.GetComponent<MESetWaypointContainer>().order.ToString();
                    text += wpID + "," + wpOrder + "\n";
                    break;
            }
        }
        text += "\n";
        text += "[VentObjectProperties]\n";
        foreach (Transform obj in tiles.Find("VentObjects"))
        {
            float posX = (obj.position.x + 1.6f) / 1.6f;
            float posY = (obj.position.y + 1.6f) / 1.6f;
            switch (obj.name)
            {
                case "Item":
                    int id = obj.GetComponent<MEItemIDContainer>().id;
                    text += "Item=" + posX + "," + posY + ";" + id + "\n";
                    break;
                case "Item-":
                    id = obj.GetComponent<MEItemIDContainer>().id;
                    text += "Item-=" + posX + "," + posY + ";" + id + "\n";
                    break;
                case "ChristmasDesk":
                case "DTAFSpecialDesk":
                case "ETSpecialDesk":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    foreach (int num in obj.GetComponent<MEDeskListContainer>().ids)
                    {
                        text += num + ",";
                    }
                    text = text.Substring(0, text.Length - 1); //remove last comma
                    text += "\n";
                    break;
                case "DTAFSign":
                case "SSSign":
                case "DTAFPlaque":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    string header = obj.GetComponent<MESignTextContainer>().header;
                    string body = obj.GetComponent<MESignTextContainer>().body;
                    text += "{HEADER}:" + Regex.Escape(header) + "{BODY}:" + Regex.Escape(body) + "\n";
                    break;
                case "WorkDoor":
                    string job = obj.GetComponent<MEJobContainer>().job;
                    text += obj.name + "=" + posX + "," + posY + ";" + job + "\n";
                    break;
                case "InmateSet":
                case "GuardSet":
                case "DTAFShark":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    string wpID = obj.GetComponent<MESetWaypointContainer>().id.ToString();
                    string wpOrder = obj.GetComponent<MESetWaypointContainer>().order.ToString();
                    text += wpID + "," + wpOrder + "\n";
                    break;
            }
        }
        text += "\n";
        text += "[RoofObjectProperties]\n";
        foreach (Transform obj in tiles.Find("RoofObjects"))
        {
            float posX = (obj.position.x + 1.6f) / 1.6f;
            float posY = (obj.position.y + 1.6f) / 1.6f;
            switch (obj.name)
            {
                case "Item":
                    int id = obj.GetComponent<MEItemIDContainer>().id;
                    text += "Item=" + posX + "," + posY + ";" + id + "\n";
                    break;
                case "Item-":
                    id = obj.GetComponent<MEItemIDContainer>().id;
                    text += "Item-=" + posX + "," + posY + ";" + id + "\n";
                    break;
                case "ChristmasDesk":
                case "DTAFSpecialDesk":
                case "ETSpecialDesk":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    foreach (int num in obj.GetComponent<MEDeskListContainer>().ids)
                    {
                        text += num + ",";
                    }
                    text = text.Substring(0, text.Length - 1); //remove last comma
                    text += "\n";
                    break;
                case "DTAFSign":
                case "SSSign":
                case "DTAFPlaque":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    string header = obj.GetComponent<MESignTextContainer>().header;
                    string body = obj.GetComponent<MESignTextContainer>().body;
                    text += "{HEADER}:" + Regex.Escape(header) + "{BODY}:" + Regex.Escape(body) + "\n";
                    break;
                case "WorkDoor":
                    string job = obj.GetComponent<MEJobContainer>().job;
                    text += obj.name + "=" + posX + "," + posY + ";" + job + "\n";
                    break;
                case "InmateSet":
                case "GuardSet":
                case "DTAFShark":
                    text += obj.name + "=" + posX + "," + posY + ";";
                    string wpID = obj.GetComponent<MESetWaypointContainer>().id.ToString();
                    string wpOrder = obj.GetComponent<MESetWaypointContainer>().order.ToString();
                    text += wpID + "," + wpOrder + "\n";
                    break;
            }
        }
    }
    private void ZipFiles()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "Prisons", "CustomPrisons") + Path.DirectorySeparatorChar;
        string tempPath = Path.Combine(Application.streamingAssetsPath, "temp") + Path.DirectorySeparatorChar;

        bool addedNewTiles = false;
        bool addedNewGround = false;
        bool addedNewItems = false;
        bool addedNewMusic = false;
        bool addedNewSpeech = false;
        bool addedNewIcon = false;

        SubMenuController smc = GetComponent<SubMenuController>();
        MEButtonController bc = GetComponent<MEButtonController>();

        string tilesPath = smc.tilesPath;
        string groundPath = smc.groundPath;
        string iconPath = smc.iconPath;
        string itemsPath = bc.itemsPath;
        string speechPath = bc.speechPath;
        string musicPath = bc.musicPath;

        List<string> filesToZip = new List<string>();

        File.WriteAllText(path + "Data.ini", text); //make Data.ini file
        filesToZip.Add(path + "Data.ini");

        //copy files to location temporarily
        try
        {
            File.Copy(tilesPath, path + "Tiles.png", true);
            filesToZip.Add(path + "Tiles.png");
            addedNewTiles = true;
        }
        catch { }
        try
        {
            File.Copy(groundPath, path + "Ground.png", true);
            filesToZip.Add(path + "Ground.png");
            addedNewGround = true;
        }
        catch { }
        try
        {
            File.Copy(iconPath, path + "Icon.png", true);
            filesToZip.Add(path + "Icon.png");
            addedNewIcon = true;
        }
        catch { }
        try
        {
            File.Copy(itemsPath, path + "Items.ini", true);
            filesToZip.Add(path + "Items.ini");
            addedNewItems = true;
        }
        catch { }
        try
        {
            File.Copy(speechPath, path + "Speech.ini", true);
            filesToZip.Add(path + "Speech.ini");
            addedNewSpeech = true;
        }
        catch { }
        try
        {
            File.Copy(musicPath, path + "Music.zip", true);
            filesToZip.Add(path + "Music.zip");
            addedNewMusic = true;
        }
        catch { }

        //see if the custom map loaded had any preexisting custom stuffs (this checks if there isnt a "new" custom asset added and that that asset is set to custom)
        if (hasCustomTiles && !addedNewTiles)
        {
            if (File.Exists(tempPath + "Tiles.png"))
            {
                filesToZip.Add(tempPath + "Tiles.png");
            }
        }
        if (hasCustomGround && !addedNewGround)
        {
            if (File.Exists(tempPath + "Ground.png"))
            {
                filesToZip.Add(tempPath + "Ground.png");
            }
        }
        if (hasCustomItems && !addedNewItems)
        {
            if (File.Exists(tempPath + "Items.ini"))
            {
                filesToZip.Add(tempPath + "Items.ini");
            }
        }
        if (hasCustomSpeech && !addedNewSpeech)
        {
            if (File.Exists(tempPath + "Speech.ini"))
            {
                filesToZip.Add(tempPath + "Speech.ini");
            }
        }
        if (hasCustomMusic && !addedNewMusic)
        {
            if (File.Exists(tempPath + "Music.zip"))
            {
                filesToZip.Add(tempPath + "Music.zip");
            }
        }
        if (hasCustomIcon && !addedNewIcon)
        {
            if (File.Exists(tempPath + "Icon.png"))
            {
                filesToZip.Add(tempPath + "Icon.png");
            }
        }

        //zip files
        string mapName = uic.Find("PropertiesPanel").Find("NameInputField").Find("Text Area").Find("Text").GetComponent<TextMeshProUGUI>().text;

        using (FileStream zipToOpen = new FileStream(path + mapName + ".zip", FileMode.Create))
        {
            using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create))
            {
                foreach(string filePath in filesToZip)
                {
                    archive.CreateEntryFromFile(filePath, Path.GetFileName(filePath));
                }
                if(Directory.Exists(tempPath + "Items"))
                {
                    foreach(string aPath in Directory.GetFiles(tempPath + "Items"))
                    {
                        archive.CreateEntryFromFile(aPath, Path.Combine("Items", Path.GetFileName(aPath)));
                    }
                }
            }
        }

        //delete others (done in LoadMap.cs now to fix ts)

        //rename zip to zmap (ensure unique name if file exists)
        string originalZip = Path.Combine(path, mapName + ".zip");
        string targetZmap = Path.ChangeExtension(originalZip, ".zmap");

        try
        {
            if (!File.Exists(targetZmap))
            {
                File.Move(originalZip, targetZmap);
            }
            else
            {
                // find an available numbered filename
                int num = 1;
                string candidate;
                do
                {
                    candidate = Path.Combine(path, mapName + " " + num.ToString() + ".zmap");
                    num++;
                } while (File.Exists(candidate));

                File.Move(originalZip, candidate);
            }
        }
        catch
        {
        }

    }
}
