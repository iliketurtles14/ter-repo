using NUnit.Framework;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CreateNote : MonoBehaviour
{
    private Transform mc;
    private PauseController pc;
    private Transform currentPanel;
    public bool inNote;
    private string playerName;
    private Map currentMap;
    private string wardenName;
    private void Start()
    {
        mc = RootObjectCache.GetRoot("MenuCanvas").transform;
        pc = RootObjectCache.GetRoot("ScriptObject").GetComponent<PauseController>();
        CloseAllNotes();
        StartCoroutine(StartWait());
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame(); //extra wait for SetWardenName.cs
        playerName = RootObjectCache.GetRoot("Player").GetComponent<PlayerCollectionData>().playerData.displayName.Replace("\n", "");
        currentMap = RootObjectCache.GetRoot("ScriptObject").GetComponent<LoadPrison>().currentMap;
        if (string.IsNullOrEmpty(currentMap.warden))
        {
            wardenName = currentMap.wardenName;
        }
        else
        {
            wardenName = currentMap.warden;
        }
    }
    private void Update()
    {
        //if (Input.GetKeyDown(KeyCode.Alpha1))
        //{
        //    CreateWardenNote("day1", "This is the first day!!!", "Warden diddy heh");
        //}
    }
    private void CloseAllNotes()
    {
        List<Transform> panels = new List<Transform>()
        {
            mc.Find("NormalNote"),
            mc.Find("NoSigNote"),
            mc.Find("ETNote"),
            mc.Find("DTAFNote"),
            mc.Find("AlcaNote"),
            mc.Find("NoteLoseJobMenuPanel"),
            mc.Find("NoteGetJobMenuPanel"),
            mc.Find("NoteSolitaryMenuPanel")
        };
        foreach(Transform panel in panels)
        {
            currentPanel = panel;
            CloseWardenNote();
        }
        currentPanel = null;
    }
    public void CloseWardenNote()
    {
        Transform panel = currentPanel;
        foreach (Transform child in panel)
        {
            child.gameObject.SetActive(false);
        }
        panel.GetComponent<BoxCollider2D>().enabled = false;
        panel.GetComponent<Image>().enabled = false;
        mc.Find("Black").GetComponent<Image>().enabled = false;
        pc.Unpause();
        inNote = false;
    }
    public void CreateWardenNote(string type, string msg, string warden) //normal, dtaf, et, noSig, alca, loseJob, getJob, solitary
    {
        Transform panel = null;
        switch (type)
        {
            case "normal":
                panel = mc.Find("NormalNote");
                break;
            case "dtaf":
                panel = mc.Find("DTAFNote");
                break;
            case "et":
                panel = mc.Find("ETNote");
                break;
            case "noSig":
                panel = mc.Find("NoSigNote");
                break;
            case "alca":
                panel = mc.Find("AlcaNote");
                break;
            case "loseJob":
                panel = mc.Find("NoteLoseJobMenuPanel");
                break;
            case "getJob":
                panel = mc.Find("NoteGetJobMenuPanel");
                break;
            case "solitary":
                panel = mc.Find("NoteSolitaryMenuPanel");
                break;
            default:
                panel = mc.Find("NoteDay1MenuPanel");
                break;
        }
        currentPanel = panel;
        if (msg.Contains("$name"))
        {
            msg = msg.Replace("$name", playerName);
        }
        if (msg.Contains("$warden"))
        {
            msg = msg.Replace("$warden", wardenName);
        }
        if (warden.Contains("$warden"))
        {
            warden = warden.Replace("$warden", wardenName);
        }
        if (warden.Contains("$name"))
        {
            warden = warden.Replace("$name", playerName);
        }
        if (msg.StartsWith("Caught"))
        {
            string crime = msg;
            msg = GetNoteText("CaughtMessage", -1);
            msg = msg.Replace("$crime", GetNoteText(crime, -1));
            msg = msg.Replace("$name", playerName);
            msg = msg.Replace("#", "\n");
        }
        panel.Find("NoteText").GetComponent<TextMeshProUGUI>().text = msg;
        if(panel.Find("WardenText") != null)
        {
            panel.Find("WardenText").GetComponent<TextMeshProUGUI>().text = warden;
        }

        foreach(Transform child in panel)
        {
            child.gameObject.SetActive(true);
        }
        panel.GetComponent<BoxCollider2D>().enabled = true;
        panel.GetComponent<Image>().enabled = true;
        mc.Find("Black").GetComponent<Image>().enabled = true;
        pc.Pause(true);
        inNote = true;
        PSoundController.PlaySound("open");
    }
    public string GetNoteText(string messageType, int intellect)//pretty much js for solitary and job baord stuff
    {
        try
        {
            string message = GetINIVar("Notes", messageType, currentMap.speech);
            if (message.Contains("$intellect"))
            {
                message = message.Replace("$intellect", intellect.ToString());
            }
            if (message.Contains("#"))
            {
                message = message.Replace("#", "\n");
            }

            return message;
        }
        catch(Exception e)
        {
            Debug.LogError(e);
        }
        return messageType; //just as a last resort ig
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
}
