/*
   oooo oooooooooooo  .oooooo..o ooooo     ooo  .oooooo..o        .oooooo.   ooooo   ooooo ooooooooo.   ooooo  .oooooo..o ooooooooooooo      ooooo  .oooooo..o      oooo    oooo ooooo ooooo      ooo   .oooooo.    
   `888 `888'     `8 d8P'    `Y8 `888'     `8' d8P'    `Y8       d8P'  `Y8b  `888'   `888' `888   `Y88. `888' d8P'    `Y8 8'   888   `8      `888' d8P'    `Y8      `888   .8P'  `888' `888b.     `8'  d8P'  `Y8b   
    888  888         Y88bo.       888       8  Y88bo.           888           888     888   888   .d88'  888  Y88bo.           888            888  Y88bo.            888  d8'     888   8 `88b.    8  888           
    888  888oooo8     `"Y8888o.   888       8   `"Y8888o.       888           888ooooo888   888ooo88P'   888   `"Y8888o.       888            888   `"Y8888o.        88888[       888   8   `88b.  8  888           
    888  888    "         `"Y88b  888       8       `"Y88b      888           888     888   888`88b.     888       `"Y88b      888            888       `"Y88b       888`88b.     888   8     `88b.8  888     ooooo 
    888  888       o oo     .d8P  `88.    .8'  oo     .d8P      `88b    ooo   888     888   888  `88b.   888  oo     .d8P      888            888  oo     .d8P       888  `88b.   888   8       `888  `88.    .88'  
.o. 88P o888ooooood8 8""88888P'     `YbodP'    8""88888P'        `Y8bood8P'  o888o   o888o o888o  o888o o888o 8""88888P'      o888o          o888o 8""88888P'       o888o  o888o o888o o8o        `8   `Y8bood8P'   
`Y888P                                                                                                                                                                                                              
*/                                                                                                                                                                                                         

using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class DeskRNG : MonoBehaviour
{
    private Dictionary<int, int> itemDeskTierDict = new Dictionary<int, int>();
    private LoadPrison loadPrisonScript;
    private SetDeskNum setDeskNumScript;
    private ItemDataCreator creator;
    private List<DeskItem> deskInv = null;
    private Dictionary<string, List<int>> percentageDict = new Dictionary<string, List<int>>()
    {
        { "Center Perks", new List<int>() { 0, 5, 5, 40, 30, 20 } },
        { "Stalag Flucht", new List<int>() { 0, 10, 10, 30, 30, 20 } },
        { "Shankton State Pen", new List<int>() { 5, 15, 20, 20, 30, 10 } },
        { "Jungle Compound", new List<int>() { 5, 15, 20, 20, 30, 10 } },
        { "San Pancho", new List<int>() { 15, 20, 25, 20, 10, 10 } },
        { "HMP Irongate", new List<int>() { 5, 10, 15, 25, 25, 20 } },
        { "Jingle Cells", new List<int>() { 5, 15, 20, 20, 30, 10 } },
        { "Banned Camp", new List<int>() { 5, 15, 20, 20, 30, 10 } },
        { "London Tower", new List<int>() { 5, 15, 20, 20, 30, 10 } },
        { "Paris Central Pen", new List<int>() { 5, 15, 20, 20, 30, 10 } },
        { "Santa's Sweatshop", new List<int>() { 5, 15, 20, 20, 30, 10 } },
        { "Duct Tapes Are Forever", new List<int>() { 10, 15, 20, 20, 30, 5 } },
        { "Escape Team", new List<int>() { 5, 10, 15, 30, 30, 10 } },
        { "Alcatraz", new List<int>() { 5, 10, 15, 25, 25, 20 } },
        { "Fhurst Peak Correctional", new List<int>() { 5, 15, 20, 20, 30, 10 } },
        { "Camp Epsilon", new List<int>() { 5, 15, 20, 20, 30, 10 } },
        { "Fort Bamford", new List<int>() { 5, 15, 20, 20, 30, 10 } },
        { "Custom", new List<int>() {5, 15, 20, 20, 30, 10} }
    };
    private List<string> prisonNames = new List<string>()
    {
        "Center Perks", "Stalag Flucht", "Shankton State Pen", "Jungle Compound",
        "San Pancho", "HMP Irongate", "Jingle Cells", "Banned Camp",
        "London Tower", "Paris Central Pen", "Santa's Sweatshop", "Duct Tapes Are Forever",
        "Escape Team", "Alcatraz", "Fhurst Peak Correctional", "Camp Epsilon",
        "Fort Bamford"
    };
    private List<int> percentages = new List<int>();//dependent on prison
    private int tokens;
    //public int tokenBase;
    //public int tokenRoof;

    private List<int> tier1Items = new List<int>();
    private List<int> tier2Items = new List<int>();
    private List<int> tier3Items = new List<int>();
    private List<int> tier4Items = new List<int>();
    private List<int> tier5Items = new List<int>();
    private List<int> tier6Items = new List<int>();
    private void Start()
    {
        loadPrisonScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<LoadPrison>();
        setDeskNumScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<SetDeskNum>();
        creator = RootObjectCache.GetRoot("ScriptObject").GetComponent<ItemDataCreator>();

        StartCoroutine(StartWait());
    }
    private IEnumerator StartWait()
    {
        while (true)
        {
            if (!setDeskNumScript.isReadyForRNG)
            {
                yield return new WaitForEndOfFrame();
                continue;
            }
            else
            {
                break;
            }
        }

        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        MakeItemDeskTierDict();
        deskInv = GetComponent<DeskData>().deskInv;

        if(name == "NPCDesk" || name == "ETNPCDesk")
        {
            string currentMapName = loadPrisonScript.currentMap.mapName;
            if (prisonNames.Contains(currentMapName))
            {
                percentages = percentageDict[loadPrisonScript.currentMap.mapName];
            }
            else
            {
                percentages = percentageDict["Custom"];
            }
            Debug.Log("PLEASE DONT FORGET TO CHANGE THIS");
            tokens = 20;

            for(int i = 0; i < loadPrisonScript.currentMap.itemAmount; i++)
            {
                switch (itemDeskTierDict[i])
                {
                    case 1: tier1Items.Add(i); break;
                    case 2: tier2Items.Add(i); break;
                    case 3: tier3Items.Add(i); break;
                    case 4: tier4Items.Add(i); break;
                    case 5: tier5Items.Add(i); break;
                    case 6: tier6Items.Add(i); break;
                }
            }
        }
        if (loadPrisonScript.currentMap.tutorial)
        {
            SetTutorialDesks();
        }
        else
        {
            RandomizeDesk();
        }
    }
    private void SetTutorialDesks()
    {
        if(name == "PlayerDesk")
        {
            AddItem(20);
            AddItem(135);
        }
    }
    public void RandomizeDesk()
    {
        string deskName = name;

        // Clear the desk
        for (int i = 0; i < deskInv.Count; i++)
        {
            deskInv[i].itemData = null;
        }

        // Add predefined items
        if(deskName == "PlayerDesk" || deskName == "NPCDesk" || deskName == "ETNPCDesk" || deskName == "ETPlayerDesk")
        {
            AddItem(82);
            AddItem(146);
            AddItem(128);
            AddItem(134);
        }

        if (deskName == "DevDesk")
        {
            AddItem(012);
            AddItem(015);
            AddItem(018);
            AddItem(019);
            AddItem(000);
            AddItem(021);
            AddItem(026);
            AddItem(027);
            AddItem(028);
            AddItem(026);
            AddItem(027);
            AddItem(028);
            AddItem(105);
            AddItem(102);
            AddItem(131);
            AddItem(140);
            AddItem(140);
            AddItem(140);
            AddItem(140);
            AddItem(140);
            return;
        }

        if(deskName == "YardWorkBox" || deskName == "JanitorDesk")
        {
            RandomizeJobDesks();
            return;
        }

        if (deskName == "PlayerDesk" || deskName == "DevDesk" || deskName == "ETPlayerDesk") //dont need randomization
        {
            return;
        }

        if (deskName.Contains("Special") || deskName == "ChristmasDesk")
        {
            SetCustomDesk();
            return;
        }

        if(deskName == "CutleryTable")
        {
            RandomizeCutlery();
            return;
        }

        if(deskName == "MedicDesk")
        {
            RandomizeMedic();
            return;
        }

        int amountOfItems = 6;
        tokens = UnityEngine.Random.Range(8, 13);

        for(int i = 0; i < amountOfItems && tokens != 0; i++)
        {
            bool isTier1 = false;
            bool isTier2 = false;
            bool isTier3 = false;
            bool isTier4 = false;
            bool isTier5 = false;
            bool isTier6 = false;

            int randPercent = UnityEngine.Random.Range(1, 100);

            if (randPercent <= percentages[0] && tokens >= 6)
            {
                isTier6 = true;
                tokens -= 6;
            }
            else if (randPercent <= percentages[0] + percentages[1] && randPercent > percentages[0] && tokens >= 5)
            {
                isTier5 = true;
                tokens -= 5;
            }
            else if (randPercent <= percentages[0] + percentages[1] + percentages[2] && randPercent > percentages[0] + percentages[1] && tokens >= 4)
            {
                isTier4 = true;
                tokens -= 4;
            }
            else if (randPercent <= percentages[0] + percentages[1] + percentages[2] + percentages[3] && randPercent > percentages[0] + percentages[1] + percentages[2] && tokens >= 3)
            {
                isTier3 = true;
                tokens -= 3;
            }
            else if (randPercent <= percentages[0] + percentages[1] + percentages[2] + percentages[3] + percentages[4] && randPercent > percentages[0] + percentages[1] + percentages[2] + percentages[3] && tokens >= 2)
            {
                isTier2 = true;
                tokens -= 2;
            }
            else if (randPercent <= percentages[0] + percentages[1] + percentages[2] + percentages[3] + percentages[4] + percentages[5] && randPercent > percentages[0] + percentages[1] + percentages[2] + percentages[3] + percentages[4] && tokens >= 1)
            {
                isTier1 = true;
                tokens -= 1;
            }
            else
            {
                i--;
                continue;
            }

            if (isTier1)
            {
                int rand = UnityEngine.Random.Range(0, tier1Items.Count - 1);
                AddItem(tier1Items[rand]);
            }
            else if (isTier2)
            {
                int rand = UnityEngine.Random.Range(0, tier2Items.Count - 1);
                AddItem(tier2Items[rand]);
            }
            else if (isTier3)
            {
                int rand = UnityEngine.Random.Range(0, tier3Items.Count - 1);
                AddItem(tier3Items[rand]);
            }
            else if (isTier4)
            {
                int rand = UnityEngine.Random.Range(0, tier4Items.Count - 1);
                AddItem(tier4Items[rand]);
            }
            else if (isTier5)
            {
                int rand = UnityEngine.Random.Range(0, tier5Items.Count - 1);
                AddItem(tier5Items[rand]);
            }
            else if (isTier6)
            {
                int rand = UnityEngine.Random.Range(0, tier6Items.Count - 1);
                AddItem(tier6Items[rand]);
            }
        }
    }
    private void RandomizeCutlery()
    {
        List<int> ids = new List<int>
        {
            26, 28, 27
        };
        for(int i = 0; i < 20; i++)
        {
            int rand = UnityEngine.Random.Range(0, 3);
            AddItem(ids[rand]);
        }
    }
    private void RandomizeMedic()
    {
        List<int> ids = new List<int>
        {
            110, 78, 79
        };
        for(int i = 0; i < 20; i++)
        {
            int rand = UnityEngine.Random.Range(0, 3);
            AddItem(ids[rand]);
        }
    }
    private void SetCustomDesk()
    {
        string[] layer = null;
        int groundLayer = LayerMask.NameToLayer("Ground");
        int undergroundLayer = LayerMask.NameToLayer("Underground");
        int ventLayer = LayerMask.NameToLayer("Vents");
        int roofLayer = LayerMask.NameToLayer("Roof");
        if(gameObject.layer == groundLayer)
        {
            layer = loadPrisonScript.currentMap.groundObjectProperties;
        }
        else if(gameObject.layer == undergroundLayer)
        {
            layer = loadPrisonScript.currentMap.undergroundObjectProperties;
        }
        else if(gameObject.layer == ventLayer)
        {
            layer = loadPrisonScript.currentMap.ventObjectProperties;
        }
        else if(gameObject.layer == roofLayer)
        {
            layer = loadPrisonScript.currentMap.roofObjectProperties;
        }
        foreach(string line in layer)
        {
            string objName = line.Split("=")[0];
            if(objName == name)
            {
                string deskData = line.Split("=")[1];
                string rawPos = deskData.Split(";")[0];
                string rawItems = deskData.Split(";")[1];

                Vector3 deskPos = new Vector2(Convert.ToSingle(rawPos.Split(",")[0]), Convert.ToSingle(rawPos.Split(",")[1]));
                deskPos = new Vector2((deskPos.x * 1.6f) - 1.6f, (deskPos.y * 1.6f) - 1.6f); 
                if(deskPos != transform.position)
                {
                    continue;
                }
                List<int> itemIDs = new List<int>();
                string[] rawItemIDs = rawItems.Split(",");
                for(int j = 0; j < 20; j++)
                {
                    itemIDs.Add(Convert.ToInt32(rawItemIDs[j]));
                }
                List<ItemData> itemDatas = new List<ItemData>();
                foreach(int id in itemIDs)
                {
                    if(id == -1)
                    {
                        itemDatas.Add(null);
                    }
                    else
                    {
                        itemDatas.Add(creator.CreateItemData(id));
                    }
                }
                for (int j = 0; j < 20; j++)
                {
                    deskInv[j].itemData = itemDatas[j];
                }
            }
        }
    }
    public void RandomizeJobDesks()
    {
        if(name == "YardWorkBox")
        {
            for(int i = 0; i < deskInv.Count; i++)
            {
                AddItem(61);
            }
            int randAmount = UnityEngine.Random.Range(10, 17);
            for(int i = 0; i < randAmount; i++)
            {
                int randPlace = UnityEngine.Random.Range(0, 20);
                deskInv[randPlace].itemData = null;
            }
        }
        else if(name == "JanitorDesk")
        {
            //plunger: 122
            //bleach: 143
            //broom: 57
            //mop: 63
            List<int> items = new List<int>()
            {
                122, 143, 57, 63
            };
            for(int i = 0; i < deskInv.Count; i++)
            {
                AddItem(items[UnityEngine.Random.Range(0, 4)]);
            }
        }
    }
    public void AddItem(int id)
    {
        for (int i = 0; i < deskInv.Count; i++)
        {
            if (deskInv[i].itemData == null)
            {
                deskInv[i].itemData = creator.CreateItemData(id);
                break;
            }
        }
    }
    private void MakeItemDeskTierDict()
    {
        for(int i = 0; i < loadPrisonScript.currentMap.itemAmount; i++)
        {
            string str;
            if(i.ToString().Length == 1)
            {
                str = "00" + i.ToString();
            }
            else if(i.ToString().Length == 2)
            {
                str = "0" + i.ToString();
            }
            else
            {
                str = i.ToString();
            }

            itemDeskTierDict.Add(i, Convert.ToInt32(GetINIVar(str, "DeskTier", loadPrisonScript.currentMap.items)));
        }
    }
    public string GetINIVar(string header, string varName, string[] file)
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
            return null;
        }

        string[] parts = line.Split('=');
        return parts[1];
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