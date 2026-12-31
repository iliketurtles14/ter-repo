using NavMeshPlus.Components;
using NavMeshPlus.Extensions;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text.RegularExpressions;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Networking;

public class LoadPrison : MonoBehaviour
{
    private Sprite tileset;
    private Sprite ground;
    private Sprite icon;
    public List<AudioClip> music;
    public Dictionary<int, Sprite> customItemSprites = new Dictionary<int, Sprite>();
    public string[] speech;
    public string[] items;

    private List<Sprite> ItemSprites = new List<Sprite>();
    private List<Sprite> NPCSprites = new List<Sprite>();
    private List<Sprite> PrisonObjectSprites = new List<Sprite>();
    private List<Sprite> UISprites = new List<Sprite>();

    private ApplyPrisonData dataScript;
    private ItemDataCreator creatorScript;
    private Saving savingScript;

    private List<string> musicNames = new List<string>
    {
        "chow.mp3", "escaped.mp3", "lightsout.mp3", "lockdown.mp3", "rollcall.mp3",
        "shower.mp3", "work.mp3", "workout.mp3", "freetime.mp3"
    };
    private Dictionary<string, int> tilesetDict = new Dictionary<string, int>()
    {
        { "tutorial", 0 }, { "perks", 1 }, { "stalagflucht", 2 }, { "shanktonstatepen", 3 },
        { "jungle", 4 }, { "sanpancho", 5 }, { "irongate", 6 }, { "CCL", 7 },
        { "BC", 8 }, { "TOL", 9 }, { "pcpen", 10 }, { "SS", 11 },
        { "DTAF", 12 }, { "escapeteam", 13 }, { "alca", 14 }, { "EA", 15 },
        { "campepsilon", 16 }, { "fortbamford", 17 }
    };

    private Dictionary<string, string> prisonDict = new Dictionary<string, string>() //this is for converting the result text to the real prison names
    {
        { "perks", "perks" }, { "stalag", "stalagflucht" }, { "shankton", "shanktonstatepen" },
        { "jungle", "jungle" }, { "sanpancho", "sanpancho" }, { "irongate", "irongate" },
        { "JC", "CCL" }, { "BC", "BC" }, { "london", "TOL" }, { "PCP", "pcpen" }, { "SS", "SS" },
        { "DTAF", "DTAF" }, { "ET", "escapeteam" }, { "alca", "alca" }, { "fhurst", "EA" },
        { "epsilon", "campepsilon" }, { "bamford", "fortbamford" }, { "tutorial", "tutorial" }
    };
    private Dictionary<int, string> layerDict = new Dictionary<int, string>()
    {
        { 0, "Underground" }, { 1, "Ground" }, { 2, "Vents" }, { 3, "Roof" }
    };
    private Dictionary<int, string> outfitDict = new Dictionary<int, string>
    {
        { 0, "Inmate" }, { 1, "POW" }, { 2, "Elf" }, { 3, "Prisoner" }, { 4, "Tux" }
    };
    private Dictionary<int, string> bodyDict = new Dictionary<int, string>
    {
        { 0, "Normal" }, { 1, "SS" }, { 2, "ET" }, { 3, "DTAF" }
    };
    private Dictionary<int, string> wardenCharacterDict = new Dictionary<int, string>
    {
        { 0, "Normal" }, { 1, "Santa" }, { 2, "Ringmaster" }, { 3, "Villain" }
    };
    private List<string> prisonNames = new List<string> //without tutorial
    {
        "perks", "stalag", "shankton", "jungle", "sanpancho", "irongate", "JC", "BC", "london", "PCP", "SS", "DTAF", "ET", "alca", "fhurst",
        "epsilon", "bamford"
    };
    //these dictionaries compare the tile ID to what tile it should be based on the prison (not used anymore. replaced with the Tile class and the TilesetAttributes.txt file in Resources)
    /*
    private Dictionary<int, string> perksDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstNoShad" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstacle" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstNoShad" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstNoShad" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstNoShad" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstNoShad" }, { 58, "obstNoShad" }, { 59, "elec" },
        { 60, "obstacle" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstNoShad" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "inFloor" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "inFloor" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "inFloor" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "obstNoShad" },
        { 92, "obstacle" }, { 93, "outFloor" }, { 94, "obstNoShad" }, { 95, "obstNoShad" },
        { 96, "obstacle" }, { 97, "obstNoShad" }, { 98, "obstNoShad" }, { 99, "obstNoShad" }
    };
    private Dictionary<int, string> stalagDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstNoShad" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstacle" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "inFloor" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "inFloor" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "inFloor" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstNoShad" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstNoShad" }, { 58, "obstNoShad" }, { 59, "elec" },
        { 60, "obstacle" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstNoShad" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "outFloor" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "outFloor" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstacle" }, { 79, "outFloor" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "outFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "outFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "outFloor" },
        { 92, "obstacle" }, { 93, "obstNoShad" }, { 94, "obstNoShad" }, { 95, "outFloor" },
        { 96, "obstacle" }, { 97, "obstNoShad" }, { 98, "outFloor" }, { 99, "outFloor" }
    };
    private Dictionary<int, string> shanktonDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstNoShad" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstacle" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstNoShad" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstNoShad" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstNoShad" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstNoShad" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "outFloor" }, { 58, "inFloor" }, { 59, "elec" },
        { 60, "obstacle" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstacle" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "inFloor" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "inFloor" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "inFloor" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "obstNoShad" },
        { 92, "obstacle" }, { 93, "obstNoShad" }, { 94, "obstNoShad" }, { 95, "obstNoShad" },
        { 96, "obstacle" }, { 97, "obstNoShad" }, { 98, "obstNoShad" }, { 99, "obstNoShad" }
    };
    private Dictionary<int, string> jungleDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstNoShad" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstacle" }, { 43, "obstacle" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstacle" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstacle" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstacle" }, { 54, "obstacle" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstNoShad" }, { 58, "outFloor" }, { 59, "elec" },
        { 60, "chip" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "chip" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "outFloor" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "outFloor" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "outFloor" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "outFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstacle" }, { 87, "outFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstacle" }, { 91, "outFloor" },
        { 92, "obstacle" }, { 93, "obstNoShad" }, { 94, "obstNoShad" }, { 95, "outFloor" },
        { 96, "obstacle" }, { 97, "obstNoShad" }, { 98, "outFloor" }, { 99, "outFloor" }
    };
    private Dictionary<int, string> panchoDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstNoShad" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstNoShad" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstNoShad" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstNoShad" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstacle" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstacle" }, { 58, "obstNoShad" }, { 59, "elec" },
        { 60, "obstacle" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstNoShad" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "obstNoShad" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "obstNoShad" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstacle" }, { 79, "obstNoShad" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstacle" }, { 83, "obstNoShad" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "obstNoShad" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "obstNoShad" },
        { 92, "obstacle" }, { 93, "obstNoShad" }, { 94, "obstNoShad" }, { 95, "obstNoShad" },
        { 96, "obstacle" }, { 97, "obstNoShad" }, { 98, "obstNoShad" }, { 99, "obstNoShad" }
    };
    private Dictionary<int, string> hmpDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstNoShad" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstNoShad" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstNoShad" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstacle" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstNoShad" }, { 54, "obstacle" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstNoShad" }, { 58, "inFloor" }, { 59, "elec" },
        { 60, "obstacle" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstNoShad" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "inFloor" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "inFloor" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "inFloor" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "obstNoShad" },
        { 92, "obstacle" }, { 93, "outFloor" }, { 94, "obstNoShad" }, { 95, "obstNoShad" },
        { 96, "obstacle" }, { 97, "obstNoShad" }, { 98, "obstNoShad" }, { 99, "outFloor" }
    };
    private Dictionary<int, string> tutorialDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstacle" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstNoShad" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstNoShad" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstNoShad" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstNoShad" }, { 58, "obstNoShad" }, { 59, "elec" },
        { 60, "obstNoShad" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstNoShad" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "obstNoShad" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "obstNoShad" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "obstNoShad" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "obstNoShad" },
        { 92, "obstacle" }, { 93, "outFloor" }, { 94, "obstNoShad" }, { 95, "obstNoShad" },
        { 96, "obstacle" }, { 97, "obstNoShad" }, { 98, "obstNoShad" }, { 99, "obstNoShad" }
    };
    private Dictionary<int, string> jingleDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstacle" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstacle" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "chip" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "chip" }, { 43, "chip" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstNoShad" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "outFloor" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "outFloor" }, { 58, "outFloor" }, { 59, "elec" },
        { 60, "obstNoShad" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "cut" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "inFloor" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "obstNoShad" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "obstNoShad" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "obstNoShad" },
        { 92, "obstacle" }, { 93, "obstacle" }, { 94, "obstacle" }, { 95, "obstNoShad" },
        { 96, "obstacle" }, { 97, "outFloor" }, { 98, "inFloor" }, { 99, "obstNoShad" }
    };
    private Dictionary<int, string> bcDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "inFloor" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstacle" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstacle" }, { 43, "obstacle" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstacle" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstacle" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstacle" }, { 54, "obstacle" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstNoShad" }, { 58, "outFloor" }, { 59, "elec" },
        { 60, "chip" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "chip" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "obstNoShad" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "obstNoShad" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "obstNoShad" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "obstNoShad" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "obstNoShad" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "inFloor" },
        { 92, "obstacle" }, { 93, "obstNoShad" }, { 94, "obstNoShad" }, { 95, "obstNoShad" },
        { 96, "obstacle" }, { 97, "outFloor" }, { 98, "obstNoShad" }, { 99, "obstNoShad" }
    };
    private Dictionary<int, string> tolDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "outFloor" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "outFloor" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstNoShad" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstNoShad" }, { 22, "obstNoShad" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "outFloor" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstacle" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstNoShad" }, { 43, "obstacle" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstacle" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "outFloor" }, { 54, "obstacle" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "outFloor" }, { 58, "outFloor" }, { 59, "elec" },
        { 60, "obstacle" }, { 61, "obstacle" }, { 62, "obstNoShad" }, { 63, "elec" },
        { 64, "outFloor" }, { 65, "obstacle" }, { 66, "obstacle" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "obstacle" }, { 71, "inFloor" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "obstacle" }, { 75, "outFloor" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "outFloor" }, { 79, "inFloor" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "outFloor" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "outFloor" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "outFloor" }, { 91, "obstNoShad" },
        { 92, "obstacle" }, { 93, "outFloor" }, { 94, "obstacle" }, { 95, "outFloor" },
        { 96, "obstacle" }, { 97, "obstNoShad" }, { 98, "outFloor" }, { 99, "outFloor" }
    };
    private Dictionary<int, string> pcpDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstNoShad" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "inFloor" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "inFloor" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "inFloor" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "inFloor" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "inFloor" }, { 43, "inFloor" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstNoShad" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstNoShad" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "outFloor" }, { 58, "outFloor" }, { 59, "elec" },
        { 60, "obstacle" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstacle" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "inFloor" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "inFloor" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "inFloor" }, { 79, "inFloor" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "inFloor" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "outFloor" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "inFloor" }, { 90, "outFloor" }, { 91, "outFloor" },
        { 92, "obstacle" }, { 93, "inFloor" }, { 94, "outFloor" }, { 95, "outFloor" },
        { 96, "obstacle" }, { 97, "outFloor" }, { 98, "outFloor" }, { 99, "outFloor" }
    };
    private Dictionary<int, string> ssDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstNoShad" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstacle" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "chip" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "chip" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "inFloor" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "inFloor" }, { 47, "obstacle" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "inFloor" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstacle" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstacle" }, { 58, "obstNoShad" }, { 59, "elec" },
        { 60, "chip" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstacle" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "obstNoShad" },
        { 72, "outFloor" }, { 73, "obstacle" }, { 74, "outFloor" }, { 75, "obstNoShad" },
        { 76, "cut" }, { 77, "inFloor" }, { 78, "obstNoShad" }, { 79, "obstNoShad" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstacle" }, { 83, "obstNoShad" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "inFloor" }, { 87, "obstNoShad" },
        { 88, "obstacle" }, { 89, "obstacle" }, { 90, "obstacle" }, { 91, "obstacle" },
        { 92, "obstacle" }, { 93, "obstacle" }, { 94, "obstacle" }, { 95, "obstacle" },
        { 96, "obstacle" }, { 97, "inFloor" }, { 98, "obstacle" }, { 99, "obstacle" }
    };
    private Dictionary<int, string> dtafDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "obstacle" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "inFloor" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "obstacle" }, { 23, "obstacle" },
        { 24, "chip" }, { 25, "obstNoShad" }, { 26, "obstNoShad" }, { 27, "obstNoShad" },
        { 28, "obstacle" }, { 29, "obstacle" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstacle" }, { 35, "obstacle" },
        { 36, "obstNoShad" }, { 37, "obstacle" }, { 38, "chip" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstacle" }, { 43, "obstacle" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstacle" }, { 47, "obstacle" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstacle" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstacle" }, { 54, "obstacle" }, { 55, "obstacle" },
        { 56, "obstNoShad" }, { 57, "obstNoShad" }, { 58, "obstNoShad" }, { 59, "inFloor" },
        { 60, "obstNoShad" }, { 61, "obstacle" }, { 62, "obstNoShad" }, { 63, "inFloor" },
        { 64, "obstNoShad" }, { 65, "obstNoShad" }, { 66, "obstNoShad" }, { 67, "obstacle" },
        { 68, "obstacle" }, { 69, "obstacle" }, { 70, "inFloor" }, { 71, "obstacle" },
        { 72, "obstacle" }, { 73, "obstacle" }, { 74, "inFloor" }, { 75, "obstacle" },
        { 76, "inFloor" }, { 77, "inFloor" }, { 78, "inFloor" }, { 79, "obstacle" },
        { 80, "obstNoShad" }, { 81, "obstNoShad" }, { 82, "obstacle" }, { 83, "obstacle" },
        { 84, "obstacle" }, { 85, "inFloor" }, { 86, "obstNoShad" }, { 87, "inFloor" },
        { 88, "obstNoShad" }, { 89, "obstacle" }, { 90, "inFloor" }, { 91, "obstNoShad" },
        { 92, "obstacle" }, { 93, "obstacle" }, { 94, "obstacle" }, { 95, "obstacle" },
        { 96, "obstacle" }, { 97, "obstacle" }, { 98, "obstacle" }, { 99, "obstacle" }
    };
    private Dictionary<int, string> etDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "outFloor" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "outFloor" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "outFloor" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "outFloor" },
        { 16, "obstacle" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "outFloor" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstacle" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstacle" }, { 43, "obstacle" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstacle" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstacle" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstacle" }, { 54, "obstacle" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "outFloor" }, { 58, "outFloor" }, { 59, "elec" },
        { 60, "chip" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "chip" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "outFloor" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "outFloor" },
        { 76, "obstNoShad" }, { 77, "highFloor" }, { 78, "inFloor" }, { 79, "outFloor" },
        { 80, "obstNoShad" }, { 81, "outFloor" }, { 82, "inFloor" }, { 83, "outFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstacle" }, { 87, "obstacle" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstacle" }, { 91, "outFloor" },
        { 92, "obstacle" }, { 93, "obstNoShad" }, { 94, "outFloor" }, { 95, "outFloor" },
        { 96, "obstacle" }, { 97, "outFloor" }, { 98, "outFloor" }, { 99, "outFloor" }
    };
    private Dictionary<int, string> alcaDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstacle" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstacle" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstNoShad" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstNoShad" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstNoShad" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstNoShad" }, { 58, "inFloor" }, { 59, "elec" },
        { 60, "obstNoShad" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstNoShad" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "outFloor" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "outFloor" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "outFloor" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "inFloor" },
        { 92, "obstacle" }, { 93, "outFloor" }, { 94, "obstNoShad" }, { 95, "obstNoShad" },
        { 96, "obstacle" }, { 97, "obstNoShad" }, { 98, "outFloor" }, { 99, "obstNoShad" }
    };
    private Dictionary<int, string> fhurstDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstacle" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstNoShad" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstNoShad" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstNoShad" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstNoShad" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstNoShad" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstNoShad" }, { 58, "inFloor" }, { 59, "elec" },
        { 60, "obstacle" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstNoShad" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "obstNoShad" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "obstNoShad" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "obstNoShad" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "obstNoShad" },
        { 92, "obstacle" }, { 93, "outFloor" }, { 94, "obstNoShad" }, { 95, "obstNoShad" },
        { 96, "obstacle" }, { 97, "obstNoShad" }, { 98, "obstNoShad" }, { 99, "obstNoShad" }
    };
    private Dictionary<int, string> epsilonDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstacle" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstNoShad" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstNoShad" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstNoShad" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstNoShad" }, { 58, "inFloor" }, { 59, "elec" },
        { 60, "obstNoShad" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstNoShad" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "obstNoShad" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "obstNoShad" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "obstNoShad" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "obstNoShad" },
        { 92, "obstacle" }, { 93, "outFloor" }, { 94, "obstNoShad" }, { 95, "obstNoShad" },
        { 96, "obstacle" }, { 97, "outFloor" }, { 98, "obstNoShad" }, { 99, "obstNoShad" }
    };
    private Dictionary<int, string> bamfordDict = new Dictionary<int, string>()
    {
        { 0, "inFloor" }, { 1, "inFloor" }, { 2, "inFloor" }, { 3, "obstacle" },
        { 4, "inFloor" }, { 5, "obstacle" }, { 6, "obstacle" }, { 7, "vertWall" },
        { 8, "inFloor" }, { 9, "obstacle" }, { 10, "obstacle" }, { 11, "obstacle" },
        { 12, "obstNoShad" }, { 13, "obstacle" }, { 14, "obstacle" }, { 15, "obstacle" },
        { 16, "obstacle" }, { 17, "obstacle" }, { 18, "obstacle" }, { 19, "obstacle" },
        { 20, "chip" }, { 21, "obstacle" }, { 22, "bar" }, { 23, "obstNoShad" },
        { 24, "chip" }, { 25, "horiLedge" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "vertLedge" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstNoShad" }, { 35, "horiWall" },
        { 36, "obstacle" }, { 37, "obstacle" }, { 38, "obstNoShad" }, { 39, "obstacle" },
        { 40, "obstacle" }, { 41, "obstacle" }, { 42, "obstNoShad" }, { 43, "obstNoShad" },
        { 44, "obstacle" }, { 45, "obstacle" }, { 46, "obstNoShad" }, { 47, "outFloor" },
        { 48, "obstacle" }, { 49, "obstacle" }, { 50, "obstNoShad" }, { 51, "obstacle" },
        { 52, "obstacle" }, { 53, "obstNoShad" }, { 54, "obstNoShad" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstNoShad" }, { 58, "obstNoShad" }, { 59, "elec" },
        { 60, "obstNoShad" }, { 61, "obstacle" }, { 62, "outFloor" }, { 63, "elec" },
        { 64, "obstNoShad" }, { 65, "obstacle" }, { 66, "outFloor" }, { 67, "obstacle" },
        { 68, "inFloor" }, { 69, "lowFloor" }, { 70, "outFloor" }, { 71, "obstNoShad" },
        { 72, "outFloor" }, { 73, "medFloor" }, { 74, "outFloor" }, { 75, "obstNoShad" },
        { 76, "cut" }, { 77, "highFloor" }, { 78, "obstNoShad" }, { 79, "obstNoShad" },
        { 80, "cut" }, { 81, "outFloor" }, { 82, "obstNoShad" }, { 83, "inFloor" },
        { 84, "obstacle" }, { 85, "outFloor" }, { 86, "obstNoShad" }, { 87, "inFloor" },
        { 88, "obstacle" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "inFloor" },
        { 92, "obstacle" }, { 93, "outFloor" }, { 94, "obstNoShad" }, { 95, "inFloor" },
        { 96, "obstacle" }, { 97, "outFloor" }, { 98, "inFloor" }, { 99, "inFloor" }
    };
    private Dictionary<int, string> customDict = new Dictionary<int, string>()
    {
        { 0, "chip" }, { 1, "chip" }, { 2, "chip" }, { 3, "chip" },
        { 4, "chip" }, { 5, "chip" }, { 6, "chip" }, { 7, "chip" },
        { 8, "cut" }, { 9, "cut" }, { 10, "cut" }, { 11, "cut" },
        { 12, "cut" }, { 13, "cut" }, { 14, "cut" }, { 15, "cut" },
        { 16, "bar" }, { 17, "bar" }, { 18, "elec" }, { 19, "elec" },
        { 20, "vertWall" }, { 21, "vertWall" }, { 22, "horiWall" }, { 23, "horiWall" },
        { 24, "obstacle" }, { 25, "obstacle" }, { 26, "obstacle" }, { 27, "obstacle" },
        { 28, "obstacle" }, { 29, "obstacle" }, { 30, "obstacle" }, { 31, "obstacle" },
        { 32, "obstacle" }, { 33, "obstacle" }, { 34, "obstacle" }, { 35, "obstacle" },
        { 36, "outFloor" }, { 37, "outFloor" }, { 38, "outFloor" }, { 39, "outFloor" },
        { 40, "outFloor" }, { 41, "outFloor" }, { 42, "outFloor" }, { 43, "outFloor" },
        { 44, "inFloor" }, { 45, "inFloor" }, { 46, "inFloor" }, { 47, "inFloor" },
        { 48, "inFloor" }, { 49, "inFloor" }, { 50, "inFloor" }, { 51, "inFloor" },
        { 52, "obstacle" }, { 53, "obstacle" }, { 54, "obstacle" }, { 55, "obstacle" },
        { 56, "obstacle" }, { 57, "obstacle" }, { 58, "obstacle" }, { 59, "obstacle" },
        { 60, "obstacle" }, { 61, "obstacle" }, { 62, "obstacle" }, { 63, "obstacle" },
        { 64, "obstacle" }, { 65, "obstacle" }, { 66, "obstacle" }, { 67, "obstacle" },
        { 68, "obstacle" }, { 69, "obstacle" }, { 70, "obstacle" }, { 71, "obstacle" },
        { 72, "horiLedge" }, { 73, "vertLedge" }, { 74, "highFloor" }, { 75, "medFloor" },
        { 76, "lowFloor" }, { 77, "obstNoShad" }, { 78, "obstNoShad" }, { 79, "obstNoShad" },
        { 80, "obstNoShad" }, { 81, "obstNoShad" }, { 82, "obstNoShad" }, { 83, "obstNoShad" },
        { 84, "obstNoShad" }, { 85, "obstNoShad" }, { 86, "obstNoShad" }, { 87, "obstNoShad" },
        { 88, "obstNoShad" }, { 89, "obstNoShad" }, { 90, "obstNoShad" }, { 91, "obstNoShad" },
        { 92, "obstNoShad" }, { 93, "obstNoShad" }, { 94, "obstNoShad" }, { 95, "obstNoShad" },
        { 96, "obstNoShad" }, { 97, "obstNoShad" }, { 98, "obstNoShad" }, { 99, "obstNoShad" }
    };
    */
    private GetGivenData givenDataScript;
    private DataSender dataSenderScript;

    private Transform tiles;

    public Map currentMap;
    private void Start()
    {
        givenDataScript = GetGivenData.instance;
        dataSenderScript = DataSender.instance;
        creatorScript = GetComponent<ItemDataCreator>();
        savingScript = GetComponent<Saving>();
        tiles = RootObjectCache.GetRoot("Tiles").transform;
        StartCoroutine(LoadWait());
    }
    private IEnumerator LoadWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        StartLoad();
    }
    public void StartLoad()
    {
        givenDataScript = GetGivenData.instance;
        dataSenderScript = DataSender.instance;
        
        currentMap = MakeMapObject(dataSenderScript.currentMapPath);

        bool isLoading = false;
        if (DataSender.instance.currentSave != -1 && File.Exists(System.IO.Path.Combine(Application.streamingAssetsPath, "Saves", "Save" + DataSender.instance.currentSave.ToString() + ".ini")))
        {
            isLoading = true;
        }

        SetGround();
        SetTiles();
        SetObjects();
        if (!isLoading)
        {
            SetItems();
        }
        SetFunctionlessItems();
        SetShadows();
        //doing zones now !!! >:3
        SetZones();
        SetUndergroundDirt();

        if (isLoading)
        {
            StartCoroutine(savingScript.Load());
        }
    }
    private void SetItems()
    {
        List<string[]> objectProperties = new List<string[]>()
        {
            currentMap.undergroundObjectProperties,
            currentMap.groundObjectProperties,
            currentMap.ventObjectProperties,
            currentMap.roofObjectProperties
        };
        List<string> objectLayers = new List<string>()
        {
            "UndergroundObjects",
            "GroundObjects",
            "VentObjects",
            "RoofObjects"
        };
        List<string> sortingLayers = new List<string>()
        {
            "UndergroundVisible",
            "Ground",
            "Vents",
            "Roof"
        };
        List<int> gameObjectLayers = new List<int>()
        {
            LayerMask.NameToLayer("Underground"),
            LayerMask.NameToLayer("Ground"),
            LayerMask.NameToLayer("Vents"),
            LayerMask.NameToLayer("Roof")
        };

        for(int i = 0; i < 4; i++)
        {
            foreach(string line in objectProperties[i])
            {
                string lineName = "";
                try
                {
                    lineName = line.Split("=")[0];
                }
                catch
                {
                    continue;
                }
                if(lineName != "Item")
                {
                    continue;
                }
                string lineData = line.Split("=")[1];
                string rawPos = lineData.Split(";")[0];
                int itemID = Convert.ToInt32(lineData.Split(";")[1]);
                Vector2 pos = new Vector2(Convert.ToSingle(rawPos.Split(",")[0]), Convert.ToSingle(rawPos.Split(",")[1]));
                pos = new Vector2((pos.x * 1.6f) - 1.6f, (pos.y * 1.6f) - 1.6f);

                ItemData data = creatorScript.CreateItemData(itemID);
                GameObject itemObj = Instantiate(data.prefab, pos, Quaternion.identity, tiles.Find(objectLayers[i]));
                itemObj.GetComponent<ItemCollectionData>().itemData = data;
                itemObj.GetComponent<SpriteRenderer>().sprite = data.sprite;
                itemObj.GetComponent<SpriteRenderer>().sortingLayerName = sortingLayers[i];
                itemObj.layer = gameObjectLayers[i];
            }
        }
    }
    private void SetFunctionlessItems()
    {
        List<string[]> objectProperties = new List<string[]>()
        {
            currentMap.undergroundObjectProperties,
            currentMap.groundObjectProperties,
            currentMap.ventObjectProperties,
            currentMap.roofObjectProperties
        };
        List<string> objectLayers = new List<string>()
        {
            "UndergroundObjects",
            "GroundObjects",
            "VentObjects",
            "RoofObjects"
        };
        List<string> sortingLayers = new List<string>()
        {
            "Underground",
            "Ground",
            "Vents",
            "Roof"
        };
        List<int> gameObjectLayers = new List<int>()
        {
            LayerMask.NameToLayer("Underground"),
            LayerMask.NameToLayer("Ground"),
            LayerMask.NameToLayer("Vents"),
            LayerMask.NameToLayer("Roof")
        };

        for (int i = 0; i < 4; i++)
        {
            foreach (string line in objectProperties[i])
            {
                string lineName = "";
                try
                {
                    lineName = line.Split("=")[0];
                }
                catch
                {
                    continue;
                }
                if (lineName != "Item-")
                {
                    continue;
                }
                string lineData = line.Split("=")[1];
                string rawPos = lineData.Split(";")[0];
                int itemID = Convert.ToInt32(lineData.Split(";")[1]);
                Vector2 pos = new Vector2(Convert.ToSingle(rawPos.Split(",")[0]), Convert.ToSingle(rawPos.Split(",")[1]));
                pos = new Vector2((pos.x * 1.6f) - 1.6f, (pos.y * 1.6f) - 1.6f);

                GameObject itemObj = new GameObject();
                itemObj.name = "FunctionlessItem";
                itemObj.AddComponent<SpriteRenderer>().sprite = creatorScript.CreateItemData(itemID).sprite;
                itemObj.GetComponent<SpriteRenderer>().sortingLayerID = 3;
                itemObj.GetComponent<SpriteRenderer>().sortingLayerName = sortingLayers[i];
                itemObj.GetComponent<SpriteRenderer>().drawMode = SpriteDrawMode.Sliced;
                itemObj.GetComponent<SpriteRenderer>().size = new Vector2(1.6f, 1.6f);
                itemObj.transform.position = pos;
                itemObj.transform.parent = tiles.Find(objectLayers[i]);
                itemObj.layer = gameObjectLayers[i];
            }
        }

    }
    private void SetShadows()
    {
        int sizeX = currentMap.sizeX;
        int sizeY = currentMap.sizeY;
        char[,] shadArr = new char[sizeX, sizeY];
        char[,] roofShadArr = new char[sizeX, sizeY];

        List<string> eTypes = new List<string>()
        {
            "WorkDoor", "BlankDoor", "WhiteDoor", "GuardDoor", "StaffDoor", "EnteranceDoor",
            "CellDoor", "UtilityDoor"
        };

        // fill with o
        for (int x = 0; x < sizeX; x++)
        {
            for (int y = 0; y < sizeY; y++)
            {
                shadArr[x, y] = 'o';
            }
        }

        //fill roof with d
        for(int x = 0; x < sizeX; x++)
        {
            for(int y = 0; y < sizeY; y++)
            {
                roofShadArr[x, y] = 'd';
            }
        }


        // tiels

        /*
         * 't' - casts shadows and is above shadows
         * 'd' - doesnt cast shadows and is above shadows
         * 'o' - doesnt cast shadows and is below shadows
         * 'g' - does cast shadows and is below shadows
         * 'e' - doors (does cast shadows and makes a full shad at it)
         * 
         * (shads)
         * 'f' - full shad
         * 'b' - bottom shad
         * 'r' - right shad
        */
        foreach (int[] tileVars in currentMap.tilesList)
        {
            if (tileVars[0] == 100)
            {
                continue;
            }
            
            Tile tileObj = currentMap.tilesetData[tileVars[0]];

            int x = tileVars[1] - 1;
            int y = tileVars[2] - 1;

            if (tileVars[3] == 1 && x >= 0 && x < sizeX && y >= 0 && y < sizeY) //ground
            {
                if (tileObj.drawsShads && !tileObj.belowShads)
                {
                    shadArr[x, y] = 't';
                }
                else if (!tileObj.drawsShads && !tileObj.belowShads)
                {
                    shadArr[x, y] = 'd';
                }
                else if(tileObj.drawsShads && tileObj.belowShads)
                {
                    shadArr[x, y] = 'g';
                }
                else if(!tileObj.drawsShads && tileObj.belowShads)
                {
                    shadArr[x, y] = 'o';
                }
            }
            if (tileVars[3] == 3 && x >= 0 && x < sizeX && y >= 0 && y < sizeY) //roof
            {
                if (tileObj.drawsShads && !tileObj.belowShads)
                {
                    roofShadArr[x, y] = 't';
                }
                else if (!tileObj.drawsShads && !tileObj.belowShads)
                {
                    roofShadArr[x, y] = 'd';
                }
                else if (tileObj.drawsShads && tileObj.belowShads)
                {
                    roofShadArr[x, y] = 'g';
                }
                else if (!tileObj.drawsShads && tileObj.belowShads)
                {
                    roofShadArr[x, y] = 'o';
                }
            }
        }

        // doors
        for (int i = 0; i < currentMap.objNames.Count; i++)
        {
            float[] objVars = currentMap.objVars[i];

            int x = Mathf.RoundToInt(objVars[0]) - 1;
            int y = Mathf.RoundToInt(objVars[1]) - 1;

            if (objVars[2] == 1 && x >= 0 && x < sizeX && y >= 0 && y < sizeY) //ground
            {
                if (eTypes.Contains(currentMap.objNames[i]))
                {
                    shadArr[x, y] = 'e';
                }
            }
            if (objVars[2] == 3 && x >= 0 && x < sizeX && y >= 0 && y < sizeY) //roof
            {
                if (eTypes.Contains(currentMap.objNames[i]))
                {
                    roofShadArr[x, y] = 'e';
                }
            }
        }

        // shads
        bool[,] groundG = new bool[sizeX, sizeY];

        for (int x = 0; x < sizeX; x++)
            for (int y = 0; y < sizeY; y++)
                groundG[x, y] = shadArr[x, y] == 'g';

        for (int y = sizeY - 1; y >= 0; y--)
        {
            for (int x = sizeX - 1; x >= 0; x--)
            {
                if (shadArr[x, y] == 'o' || shadArr[x, y] == 'd')
                    continue;

                if (shadArr[x, y] == 't' || shadArr[x, y] == 'e' || groundG[x, y])
                {
                    // Cast Right
                    if (x + 1 < sizeX)
                    {
                        if (shadArr[x + 1, y] == 'b')
                            shadArr[x + 1, y] = 'f';
                        else if (shadArr[x + 1, y] == 'o' || groundG[x + 1, y])
                            shadArr[x + 1, y] = 'r';
                    }

                    // Cast Down
                    if (y - 1 >= 0)
                    {
                        if (shadArr[x, y - 1] == 'r')
                            shadArr[x, y - 1] = 'f';
                        else if (shadArr[x, y - 1] == 'o' || groundG[x, y - 1])
                            shadArr[x, y - 1] = 'b';
                    }

                    // Cast Corner
                    if (x + 1 < sizeX && y - 1 >= 0)
                    {
                        if (shadArr[x + 1, y - 1] != 't' &&
                            shadArr[x + 1, y - 1] != 'd' &&
                            shadArr[x + 1, y - 1] != 'e' &&
                            !groundG[x + 1, y - 1])
                        {
                            shadArr[x + 1, y - 1] = 'f';
                        }
                    }
                }
            }
        }
        // roof shads
        bool[,] roofG = new bool[sizeX, sizeY];

        for (int x = 0; x < sizeX; x++)
            for (int y = 0; y < sizeY; y++)
                roofG[x, y] = roofShadArr[x, y] == 'g';

        for (int y = sizeY - 1; y >= 0; y--)
        {
            for (int x = sizeX - 1; x >= 0; x--)
            {
                if (roofShadArr[x, y] == 'o' || roofShadArr[x, y] == 'd')
                    continue;

                if (roofShadArr[x, y] == 't' || roofShadArr[x, y] == 'e' || roofG[x, y])
                {
                    // Cast Right
                    if (x + 1 < sizeX)
                    {
                        if (roofShadArr[x + 1, y] == 'b')
                            roofShadArr[x + 1, y] = 'f';
                        else if (roofShadArr[x + 1, y] == 'o' || roofG[x + 1, y])
                            roofShadArr[x + 1, y] = 'r';
                    }

                    // Cast Down
                    if (y - 1 >= 0)
                    {
                        if (roofShadArr[x, y - 1] == 'r')
                            roofShadArr[x, y - 1] = 'f';
                        else if (roofShadArr[x, y - 1] == 'o' || roofG[x, y - 1])
                            roofShadArr[x, y - 1] = 'b';
                    }

                    // Cast Corner
                    if (x + 1 < sizeX && y - 1 >= 0)
                    {
                        if (roofShadArr[x + 1, y - 1] != 't' &&
                            roofShadArr[x + 1, y - 1] != 'd' &&
                            roofShadArr[x + 1, y - 1] != 'e' &&
                            !roofG[x + 1, y - 1])
                        {
                            roofShadArr[x + 1, y - 1] = 'f';
                        }
                    }
                }
            }
        }
        // change doors to full shads
        for (int x = 0; x < sizeX; x++)
        {
            for (int y = 0; y < sizeY; y++)
            {
                if (shadArr[x, y] == 'e')
                {
                    shadArr[x, y] = 'f';
                }
                if (roofShadArr[x, y] == 'e')
                {
                    roofShadArr[x, y] = 'f';
                }
            }
        }

        int width = shadArr.GetLength(0);
        int height = shadArr.GetLength(1);

        Texture2D shadowTex = new Texture2D(width * 16, height * 16, TextureFormat.RGBA32, false);
        shadowTex.filterMode = FilterMode.Point;
        Texture2D roofShadowTex = new Texture2D(width * 16, height * 16, TextureFormat.RGBA32, false);
        roofShadowTex.filterMode = FilterMode.Point;

        Color32[] clearPixels = new Color32[width * 16 * height * 16];
        shadowTex.SetPixels32(clearPixels);
        roofShadowTex.SetPixels32(clearPixels);

        Sprite fSprite = Resources.Load<Sprite>("PrisonResources/Sprites/ShadFull");
        Sprite rSprite = Resources.Load<Sprite>("PrisonResources/Sprites/ShadRight");
        Sprite bSprite = Resources.Load<Sprite>("PrisonResources/Sprites/ShadBottom");

        Color[] fPixels = fSprite.texture.GetPixels((int)fSprite.rect.x, (int)fSprite.rect.y, 16, 16);
        Color[] rPixels = rSprite.texture.GetPixels((int)rSprite.rect.x, (int)rSprite.rect.y, 16, 16);
        Color[] bPixels = bSprite.texture.GetPixels((int)bSprite.rect.x, (int)bSprite.rect.y, 16, 16);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                char piece = shadArr[x, y];
                if (piece == 'f' || piece == 'r' || piece == 'b')
                {
                    Color[] pixelsToDraw = piece == 'f' ? fPixels : (piece == 'r' ? rPixels : bPixels);

                    int pixelX = x * 16;
                    int pixelY = y * 16; 

                    shadowTex.SetPixels(pixelX, pixelY, 16, 16, pixelsToDraw);
                }

                piece = roofShadArr[x, y];
                if (piece == 'f' || piece == 'r' || piece == 'b')
                {
                    Color[] pixelsToDraw = piece == 'f' ? fPixels : (piece == 'r' ? rPixels : bPixels);

                    int pixelX = x * 16;
                    int pixelY = y * 16;

                    roofShadowTex.SetPixels(pixelX, pixelY, 16, 16, pixelsToDraw);
                }
            }
        }

        shadowTex.Apply();
        roofShadowTex.Apply();

        //byte[] bytes = shadowTex.EncodeToPNG();
        //string desktopPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.Desktop);
        //string fileExportPath = Path.Combine(desktopPath, "ShadowTestExport.png");
        //File.WriteAllBytes(fileExportPath, bytes);
        //Debug.Log("Exported Shadow PNG to: " + fileExportPath);

        Sprite finalShadowSprite = Sprite.Create(shadowTex, new Rect(0, 0, shadowTex.width, shadowTex.height), new Vector2(0.5f, 0.5f), 100f);
        Sprite finalRoofShadowSprite = Sprite.Create(roofShadowTex, new Rect(0, 0, roofShadowTex.width, roofShadowTex.height), new Vector2(0.5f, 0.5f), 100f);

        tiles.Find("ShadowPlane").GetComponent<SpriteRenderer>().sprite = finalShadowSprite;
        Vector2 size = tiles.Find("ShadowPlane").GetComponent<SpriteRenderer>().size;
        tiles.Find("ShadowPlane").position = new Vector3(-.8f, -.8f, -2f);
        tiles.Find("ShadowPlane").position += new Vector3((size.x * 10f) / 2f, (size.y * 10f) / 2f);

        tiles.Find("RoofShadowPlane").GetComponent<SpriteRenderer>().sprite = finalRoofShadowSprite;
        tiles.Find("RoofShadowPlane").position = tiles.Find("ShadowPlane").position;
    }
    private void SetZones()
    {
        List<string> zoneNames = currentMap.zoneNames;
        List<float[]> zoneVars = currentMap.zoneVars;

        for(int i = 0; i < zoneNames.Count; i++)
        {
            Vector2 zonePos = new Vector2(zoneVars[i][0] * 1.6f, zoneVars[i][1] * 1.6f);
            zonePos += new Vector2(-1.6f, -1.6f);
            Vector2 zoneSize = new Vector2(zoneVars[i][2] * 1.6f, zoneVars[i][3] * 1.6f);
            zoneSize += new Vector2(-.1f, -.1f);//so you cant touch zones through walls
            GameObject zone = new GameObject();
            zone.transform.position = zonePos;
            zone.layer = LayerMask.NameToLayer("Ground");
            zone.AddComponent<BoxCollider2D>().isTrigger = true;
            zone.GetComponent<BoxCollider2D>().size = zoneSize;
            zone.name = zoneNames[i];
            zone.transform.parent = tiles.Find("Zones");
        }
    }
    private void SetGround()
    {
        Texture2D groundTex;
        string groundChoice = currentMap.groundStr;

        if (groundChoice != "Custom")
        {
            if (groundChoice == "black")
            {
                groundTex = givenDataScript.groundTextureList[19];
            }
            else
            {
                int prisonIndex = tilesetDict[prisonDict[groundChoice]];
                groundTex = givenDataScript.groundTextureList[prisonIndex];
            }
        }
        else
        {
            groundTex = ground.texture;
        }

        groundTex.filterMode = FilterMode.Point;

        bool isTiled = false;
        if (groundChoice != "BC" && groundChoice != "JC" && groundChoice != "DTAF" && groundChoice != "Custom")
        {
            groundTex = textureCornerGet(groundTex, 16, 16);
            isTiled = true;
        }

        Transform groundTransform = tiles.Find("GroundPlane");

        Sprite groundSprite = Sprite.Create(groundTex, new Rect(0, 0, groundTex.width, groundTex.height), new Vector2(.5f, .5f), 100.0f);

        groundTransform.GetComponent<SpriteRenderer>().sprite = groundSprite;

        if (isTiled)
        {
            groundTransform.GetComponent<SpriteRenderer>().drawMode = SpriteDrawMode.Tiled;
            groundTransform.GetComponent<SpriteRenderer>().size = new Vector2(currentMap.sizeX * .16f, currentMap.sizeY * .16f);
        }
        else
        {
            groundTransform.GetComponent<SpriteRenderer>().drawMode = SpriteDrawMode.Sliced;
            groundTransform.GetComponent<SpriteRenderer>().size = new Vector2(groundTex.width * .01f, groundTex.height * .01f);
        }

        //set underground plane
        tiles.Find("UndergroundPlane").GetComponent<SpriteRenderer>().sprite = TextureToSprite(givenDataScript.groundTextureList[18]);
        tiles.Find("UndergroundPlane").GetComponent<SpriteRenderer>().size = new Vector2(currentMap.sizeX * .16f, currentMap.sizeY * .16f);

        //set ground sizes
        int x = currentMap.sizeX;
        int y = currentMap.sizeY;

        if (isTiled)
        {
            groundTransform.position = new Vector2((x - 1) * .8f, (y - 1) * .8f);
        }
        else
        {
            float sizeX = groundTransform.GetComponent<SpriteRenderer>().size.x * 10f;
            float sizeY = groundTransform.GetComponent<SpriteRenderer>().size.y * 10f;

            groundTransform.position = new Vector2(-.8f, -.8f);
            groundTransform.position += new Vector3(sizeX / 2f, sizeY / 2f, 0);
        }
        tiles.Find("UndergroundPlane").position = new Vector2((x - 1) * .8f, (y - 1) * .8f);
    }
    private void SetTiles()
    {
        int sizeX = currentMap.sizeX;
        int sizeY = currentMap.sizeY;
        int[,] groundArr = new int[sizeX, sizeY];
        int[,] undergroundArr = new int[sizeX, sizeY];
        int[,] ventArr = new int[sizeX, sizeY];
        int[,] roofArr = new int[sizeX, sizeY];
        List<int[,]> arrays = new List<int[,]>()
        {
            undergroundArr, groundArr, ventArr, roofArr
        };

        int[,] groundTopArr = new int[sizeX, sizeY];
        int[,] undergroundTopArr = new int[sizeX, sizeY];
        int[,] ventTopArr = new int[sizeX, sizeY];
        int[,] roofTopArr = new int[sizeX, sizeY];
        List<int[,]> topArrays = new List<int[,]>
        {
            undergroundTopArr, groundTopArr, ventTopArr, roofTopArr
        };


        foreach (int[,] array in arrays)
        {
            for (int x = 0; x < sizeX; x++)
            {
                for (int y = 0; y < sizeY; y++)
                {
                    array[x, y] = 100;
                }
            }
        }

        foreach (int[,] array in topArrays)
        {
            for (int x = 0; x < sizeX; x++)
            {
                for (int y = 0; y < sizeY; y++)
                {
                    array[x, y] = 100;
                }
            }
        }

        foreach (int[] tileVars in currentMap.tilesList) //make tile arrays
        {
            int x = tileVars[1] - 1;
            int y = tileVars[2] - 1;

            if (x >= 0 && x < sizeX && y >= 0 && y < sizeY)
            {
                if (tileVars[0] < 100 && !currentMap.tilesetData[tileVars[0]].drawAbovePlayer)
                {
                    arrays[tileVars[3]][x, y] = tileVars[0];
                }
                else
                {
                    topArrays[tileVars[3]][x, y] = tileVars[0];
                }
            }
        }

        //make images
        Sprite groundTiles = null;
        Sprite undergroundTiles = null;
        Sprite ventTiles = null;
        Sprite roofTiles = null;
        Sprite groundTopTiles = null;
        Sprite undergroundTopTiles = null;
        Sprite ventTopTiles = null;
        Sprite roofTopTiles = null;
        int index = 0;
        List<Sprite> tileSprites = SliceAndDice(currentMap.tileset);
        foreach (int[,] array in arrays)
        {
            int width = array.GetLength(0);
            int height = array.GetLength(1);

            Texture2D texture = new Texture2D(width * 16, height * 16, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color32[] clearPixels = new Color32[width * 16 * height * 16];
            texture.SetPixels32(clearPixels);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int piece = array[x, y];
                    if (piece != 100) //clear
                    {
                        Color[] pixels = tileSprites[piece].texture.GetPixels((int)tileSprites[piece].rect.x, (int)tileSprites[piece].rect.y, 16, 16);

                        int pixelX = x * 16;
                        int pixelY = y * 16;

                        texture.SetPixels(pixelX, pixelY, 16, 16, pixels);
                    }
                }
            }

            texture.Apply();

            switch (index)
            {
                case 0:
                    undergroundTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
                case 1:
                    groundTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
                case 2:
                    ventTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
                case 3:
                    roofTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
            }

            index++;
        }
        foreach (int[,] array in arrays)
        {
            int width = array.GetLength(0);
            int height = array.GetLength(1);

            Texture2D texture = new Texture2D(width * 16, height * 16, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color32[] clearPixels = new Color32[width * 16 * height * 16];
            texture.SetPixels32(clearPixels);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int piece = array[x, y];
                    if (piece != 100) //clear
                    {
                        Color[] pixels = tileSprites[piece].texture.GetPixels((int)tileSprites[piece].rect.x, (int)tileSprites[piece].rect.y, 16, 16);

                        int pixelX = x * 16;
                        int pixelY = y * 16;

                        texture.SetPixels(pixelX, pixelY, 16, 16, pixels);
                    }
                }
            }

            texture.Apply();

            switch (index)
            {
                case 0:
                    undergroundTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
                case 1:
                    groundTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
                case 2:
                    ventTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
                case 3:
                    roofTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
            }

            index++;
        }
        index = 0;
        foreach (int[,] array in topArrays)
        {
            int width = array.GetLength(0);
            int height = array.GetLength(1);

            Texture2D texture = new Texture2D(width * 16, height * 16, TextureFormat.RGBA32, false);
            texture.filterMode = FilterMode.Point;

            Color32[] clearPixels = new Color32[width * 16 * height * 16];
            texture.SetPixels32(clearPixels);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int piece = array[x, y];
                    if (piece != 100) //clear
                    {
                        Color[] pixels = tileSprites[piece].texture.GetPixels((int)tileSprites[piece].rect.x, (int)tileSprites[piece].rect.y, 16, 16);

                        int pixelX = x * 16;
                        int pixelY = y * 16;

                        texture.SetPixels(pixelX, pixelY, 16, 16, pixels);
                    }
                }
            }

            texture.Apply();

            switch (index)
            {
                case 0:
                    undergroundTopTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
                case 1:
                    groundTopTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
                case 2:
                    ventTopTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
                case 3:
                    roofTopTiles = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100f);
                    break;
            }

            index++;
        }

        tiles.Find("GroundTiles").GetComponent<SpriteRenderer>().sprite = groundTiles;
        Vector2 size = tiles.Find("GroundTiles").GetComponent<SpriteRenderer>().size;
        tiles.Find("GroundTiles").position = new Vector3(-.8f, -.8f);
        tiles.Find("GroundTiles").position += new Vector3((size.x * 10f) / 2f, (size.y * 10f) / 2f);
        tiles.Find("UndergroundTiles").GetComponent<SpriteRenderer>().sprite = undergroundTiles;
        tiles.Find("UndergroundTiles").position = tiles.Find("GroundTiles").position;
        tiles.Find("VentTiles").GetComponent<SpriteRenderer>().sprite = ventTiles;
        tiles.Find("VentTiles").position = tiles.Find("GroundTiles").position;
        tiles.Find("RoofTiles").GetComponent<SpriteRenderer>().sprite = roofTiles;
        tiles.Find("RoofTiles").position = tiles.Find("GroundTiles").position;
        tiles.Find("GroundTopTiles").GetComponent<SpriteRenderer>().sprite = groundTopTiles;
        tiles.Find("GroundTopTiles").position = tiles.Find("GroundTiles").position;
        tiles.Find("UndergroundTopTiles").GetComponent<SpriteRenderer>().sprite = undergroundTopTiles;
        tiles.Find("UndergroundTopTiles").position = tiles.Find("GroundTiles").position;
        tiles.Find("VentTopTiles").GetComponent<SpriteRenderer>().sprite = ventTopTiles;
        tiles.Find("VentTopTiles").position = tiles.Find("GroundTiles").position;
        tiles.Find("RoofTopTiles").GetComponent<SpriteRenderer>().sprite = roofTopTiles;
        tiles.Find("RoofTopTiles").position = tiles.Find("GroundTiles").position;

        //actual tile objects for collision
        int groundLayer = LayerMask.NameToLayer("Ground");
        int undergroundLayer = LayerMask.NameToLayer("Underground");
        int ventLayer = LayerMask.NameToLayer("Vents");
        int roofLayer = LayerMask.NameToLayer("Roof");

        foreach (int[] tileVars in currentMap.tilesList)
        {
            if (tileVars[0] == 100) //if its an empty tile
            {
                Vector3 emptyTilePos = new Vector3((tileVars[1] * 1.6f) - 1.6f, (tileVars[2] * 1.6f) - 1.6f, 0);
                GameObject emptyTile = new GameObject("Empty");
                emptyTile.transform.position = emptyTilePos;
                emptyTile.AddComponent<TileCollectionData>().tileData = new TileData();
                emptyTile.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                emptyTile.GetComponent<TileCollectionData>().tileData.holeStability = -1;
                emptyTile.AddComponent<NavMeshModifier>();
                emptyTile.AddComponent<BoxCollider2D>().isTrigger = true;
                emptyTile.GetComponent<BoxCollider2D>().size = new Vector2(1.6f, 1.6f);
                emptyTile.tag = "Digable";
                emptyTile.layer = groundLayer;
                emptyTile.transform.parent = tiles.Find("Ground");
                continue;
            }
            Tile tileObj = currentMap.tilesetData[tileVars[0]];
            //Debug.Log("Tile ID: " + tileVars[0] + ", TileType: " + tileType);
            string tileLayer = layerDict[tileVars[3]];

            GameObject tile;
            if (tileObj.GetTileType() == "inFloor" || tileObj.GetTileType() == "outFloor")
            {
                tile = Instantiate(Resources.Load<GameObject>("PrisonPrefabs/Tiles/Floor"), tiles.Find(tileLayer));
            }
            else
            {
                tile = Instantiate(Resources.Load<GameObject>("PrisonPrefabs/Tiles/Wall"), tiles.Find(tileLayer));
            }

            Vector3 tilePos = new Vector3((tileVars[1] * 1.6f) - 1.6f, (tileVars[2] * 1.6f) - 1.6f, 0);
            tile.transform.position = tilePos;
            tile.name = tileVars[0].ToString();
            tile.GetComponent<TileCollectionData>().tileData = new TileData();
            tile.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
            tile.GetComponent<TileCollectionData>().tileData.holeStability = -1;
            tile.AddComponent<SetColliderShape>().sprite = tileSprites[tileVars[0]];
            if (!tileObj.canPath)
            {
                tile.GetComponent<NavMeshModifier>().area = 1; //not walkable
            }
            else
            {
                tile.GetComponent<NavMeshModifier>().area = 0; //walkable
            }

            switch (tileLayer)
            {
                case "Underground":
                    tile.layer = undergroundLayer;
                    break;
                case "Ground":
                    tile.layer = groundLayer;
                    break;
                case "Vents":
                    tile.layer = ventLayer;
                    break;
                case "Roof":
                    tile.layer = roofLayer;
                    break;
            }
        }

        //set tile tags
        foreach (Transform tile in tiles.Find("Ground"))
        {
            Tile tileObj = TileTools.GetTileObj(tile.gameObject, currentMap);
            if(tileObj == null)
            {
                continue;
            }
            switch (tileObj.GetTileType())
            {
                case "inFloor":
                case "outFloor":
                    tile.tag = "Digable";
                    break;
                case "wall":
                    tile.tag = "Wall";
                    break;
                case "fence":
                    tile.tag = "Fence";
                    break;
                case "elecFence":
                    tile.tag = "ElectricFence";
                    break;
                case "bars":
                    tile.tag = "Bars";
                    break;
                case "obstacle":
                    tile.tag = "Obstacle";
                    break;
            }
            switch (tileObj.GetRoofLedgeType())
            {
                case "horiLedge":
                case "vertLedge":
                    tile.tag = "RoofLedge";
                    break;
                case "horiHigh":
                case "vertHigh":
                    tile.tag = "HighWall";
                    break;
            }
        }
        foreach (Transform tile in tiles.Find("Underground"))
        {
            Tile tileObj = TileTools.GetTileObj(tile.gameObject, currentMap);
            if (tileObj == null)
            {
                continue;
            }
            switch (tileObj.GetTileType())
            {
                case "inFloor":
                case "outFloor":
                    tile.tag = "Digable";
                    break;
                case "wall":
                    tile.tag = "Wall";
                    break;
                case "fence":
                    tile.tag = "Fence";
                    break;
                case "elecFence":
                    tile.tag = "ElectricFence";
                    break;
                case "bars":
                    tile.tag = "Bars";
                    break;
                case "obstacle":
                    tile.tag = "Obstacle";
                    break;
            }
            switch (tileObj.GetRoofLedgeType())
            {
                case "horiLedge":
                case "vertLedge":
                    tile.tag = "RoofLedge";
                    break;
                case "horiHigh":
                case "vertHigh":
                    tile.tag = "HighWall";
                    break;
            }
        }
        foreach (Transform tile in tiles.Find("Vents"))
        {
            Tile tileObj = TileTools.GetTileObj(tile.gameObject, currentMap);
            if (tileObj == null)
            {
                continue;
            }
            switch (tileObj.GetTileType())
            {
                case "inFloor":
                case "outFloor":
                    tile.tag = "Digable";
                    break;
                case "wall":
                    tile.tag = "Wall";
                    break;
                case "fence":
                    tile.tag = "Fence";
                    break;
                case "elecFence":
                    tile.tag = "ElectricFence";
                    break;
                case "bars":
                    tile.tag = "Bars";
                    break;
                case "obstacle":
                    tile.tag = "Obstacle";
                    break;
            }
            switch (tileObj.GetRoofLedgeType())
            {
                case "horiLedge":
                case "vertLedge":
                    tile.tag = "RoofLedge";
                    break;
                case "horiHigh":
                case "vertHigh":
                    tile.tag = "HighWall";
                    break;
            }
        }
        foreach (Transform tile in tiles.Find("Roof"))
        {
            Tile tileObj = TileTools.GetTileObj(tile.gameObject, currentMap);
            if (tileObj == null)
            {
                continue;
            }
            switch (tileObj.GetTileType())
            {
                case "inFloor":
                case "outFloor":
                    tile.tag = "Digable";
                    break;
                case "wall":
                    tile.tag = "Wall";
                    break;
                case "fence":
                    tile.tag = "Fence";
                    break;
                case "elecFence":
                    tile.tag = "ElectricFence";
                    break;
                case "bars":
                    tile.tag = "Bars";
                    break;
                case "obstacle":
                    tile.tag = "Obstacle";
                    break;
            }
            switch (tileObj.GetRoofLedgeType())
            {
                case "horiLedge":
                case "vertLedge":
                    tile.tag = "RoofLedge";
                    break;
                case "horiHigh":
                case "vertHigh":
                    tile.tag = "HighWall";
                    break;
            }
        }

        //set fence isOutside
        foreach (Transform tile1 in tiles.Find("Ground"))
        {
            if (tile1.CompareTag("Fence") || tile1.CompareTag("ElectricFence"))
            {
                foreach (Transform tile2 in tiles.Find("Ground"))
                {
                    Tile tileObj = TileTools.GetTileObj(tile2.gameObject, currentMap);
                    if (tileObj == null)
                    {
                        continue;
                    }
                    if (tileObj.GetTileType() == "inFloor" &&
                        (Vector2.Distance(tile2.position, tile1.position + new Vector3(1.6f, 0)) <= .01f ||
                        Vector2.Distance(tile2.position, tile1.position + new Vector3(-1.6f, 0)) <= .01f ||
                        Vector2.Distance(tile2.position, tile1.position + new Vector3(0, 1.6f)) <= .01f ||
                        Vector2.Distance(tile2.position, tile1.position + new Vector3(0, -1.6f)) <= .01f))
                    {
                        tile1.GetComponent<TileCollectionData>().tileData.isOutside = false;
                        break;
                    }
                }
            }
        }
    }
    private void SetObjects()
    {
        int groundLayer = LayerMask.NameToLayer("Ground");
        int undergroundLayer = LayerMask.NameToLayer("Underground");
        int ventLayer = LayerMask.NameToLayer("Vents");
        int roofLayer = LayerMask.NameToLayer("Roof");
        int ventCoverLayer = LayerMask.NameToLayer("VentCovers");

        for (int i = 0; i < currentMap.objNames.Count; i++)
        {
            float[] objVars = currentMap.objVars[i];
            string objName = currentMap.objNames[i];

            bool isFunctionless = false;
            if (objName.Contains("-"))
            {
                objName = objName.Replace("-", "");
                isFunctionless = true;
            }

            bool objIsAvailable = false;
            GameObject objPrefab = null;
            foreach (GameObject obj in Resources.LoadAll<GameObject>("PrisonPrefabs/Objects"))
            {
                if (obj.name == objName)
                {
                    objIsAvailable = true;
                    objPrefab = obj;
                }
            }
            if (objName.StartsWith("Ladder"))//special cases can go here :)
            {
                objIsAvailable = true;

                if (objName == "LadderUp")
                {
                    switch (objVars[2])
                    {
                        case 1:
                            objPrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/LadderUp (Ground)");
                            objName = "LadderUp (Ground)";
                            break;
                        case 2:
                            objPrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/LadderUp (Vent)");
                            objName = "LadderUp (Vent)";
                            break;
                        default:
                            objIsAvailable = false;
                            break;
                    }
                }
                else if (objName == "LadderDown")
                {
                    switch (objVars[2])
                    {
                        case 2:
                            objPrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/LadderDown (Vent)");
                            objName = "LadderDown (Vent)";
                            break;
                        case 3:
                            objPrefab = Resources.Load<GameObject>("PrisonPrefabs/Objects/LadderDown (Roof)");
                            objName = "LadderDown (Roof)";
                            break;
                        default:
                            objIsAvailable = false;
                            break;
                    }
                }
            }

            if (objIsAvailable)
            {
                Vector3 objPos = new Vector3((objVars[0] * 1.6f) - 1.6f, (objVars[1] * 1.6f) - 1.6f, 0);
                GameObject objInst = Instantiate(objPrefab);
                string objLayer = layerDict[Convert.ToInt32(objVars[2])];
                objInst.transform.position = objPos;
                if (objVars[2] == 2) //this is here because "Vents" and "VentObjects" are named differently (the 's' isnt on the VentObjects one, which the layerDict uses)
                {
                    objInst.transform.parent = tiles.Find("VentObjects");
                }
                else
                {
                    objInst.transform.parent = tiles.Find(objLayer + "Objects");
                }
                objInst.name = objName;
                switch (objLayer)
                {
                    case "Underground":
                        objInst.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        objInst.GetComponent<SpriteRenderer>().sortingLayerName = "UndergroundVisible";
                        objInst.layer = undergroundLayer;
                        break;
                    case "Ground":
                        objInst.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        objInst.GetComponent<SpriteRenderer>().sortingLayerName = "Ground";
                        objInst.layer = groundLayer;
                        break;
                    case "Vents":
                        objInst.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        objInst.GetComponent<SpriteRenderer>().sortingLayerName = "Vents";
                        objInst.layer = ventLayer;
                        if(objName == "Vent")
                        {
                            objInst.layer = ventCoverLayer;
                        }
                        break;
                    case "Roof":
                        objInst.GetComponent<SpriteRenderer>().sortingOrder = 2;
                        objInst.GetComponent<SpriteRenderer>().sortingLayerName = "Roof";
                        objInst.layer = roofLayer;
                        if (objInst.name.StartsWith("SpotLight"))
                        {
                            objInst.layer = LayerMask.NameToLayer("SpotLight");
                            objInst.transform.Find("PlayerCatch").gameObject.layer = LayerMask.NameToLayer("Roof");
                        }
                        break;
                }
                //add things with unique sortingOrders here vvv
                if (objInst.name.StartsWith("Detector"))
                {
                    objInst.GetComponent<SpriteRenderer>().sortingOrder = 7;
                }
                else if(objInst.name == "SSTreeTop")
                {
                    objInst.GetComponent<SpriteRenderer>().sortingOrder = 7;
                }
                else if(objInst.name.Contains("Candy") && objInst.name.Contains("Top"))
                {
                    objInst.GetComponent<SpriteRenderer>().sortingOrder = 7;
                }
                else if(objInst.name == "SSCarpet" || objInst.name == "DTAFCarpet" || objInst.name == "DTAFSharkWalkway" || objInst.name == "ETStatueWalkway")
                {
                    objInst.transform.position = new Vector3(objInst.transform.position.x, objInst.transform.position.y, 1);
                }
                else if(objInst.name == "ETStatuePlaque")
                {
                    objInst.transform.position = new Vector3(objInst.transform.position.x, objInst.transform.position.y, -1);
                }
                else if(objInst.name == "DTAFPlantTop")
                {
                    objInst.GetComponent<SpriteRenderer>().sortingOrder = 7;
                }

                dataScript = RootObjectCache.GetRoot("ScriptObject").GetComponent<ApplyPrisonData>();
                ItemSprites = dataScript.ItemSprites;
                NPCSprites = dataScript.NPCSprites;
                PrisonObjectSprites = dataScript.PrisonObjectSprites;
                UISprites = dataScript.UISprites;

                switch (objInst.name)
                {
                    case "NPCDesk":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[51];
                        break;
                    case "PlayerDesk":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[143];
                        break;
                    case "Benchpress":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[52];
                        break;
                    case "Treadmill":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[54];
                        break;
                    case "RunningMat":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[212];
                        break;
                    case "PushupMat":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[213];
                        break;
                    case "SpeedBag":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[259];
                        objInst.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[258];
                        objInst.transform.Find("Bag").GetComponent<SpriteRenderer>().size = new Vector2(1, 1.2f);
                        break;
                    case "PunchingMat":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[236];
                        objInst.transform.Find("Bag").GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[234];
                        objInst.transform.Find("Bag").GetComponent<SpriteRenderer>().size = new Vector2(.8f, 1.7f);
                        break;
                    case "JumpropeMat":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[238];
                        break;
                    case "PullupBar":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[250];
                        break;
                    case "ComputerTable":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[188];
                        break;
                    case "PlayerBedVertical":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[264];
                        break;
                    case "MedicBed":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[56];
                        break;
                    case "Lounger":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[206];
                        break;
                    case "Seat":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[78];
                        break;
                    case "EmptyVentCover":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[138];
                        break;
                    case "Vent":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[137];
                        objInst.GetComponent<TileCollectionData>().tileData = new TileData();
                        objInst.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                        objInst.GetComponent<TileCollectionData>().tileData.holeStability = -1;
                        break;
                    case "SheetRope":
                        objInst.GetComponent<SpriteRenderer>().sprite = UISprites[162];
                        break;
                    case "Rope":
                        objInst.GetComponent<SpriteRenderer>().sprite = UISprites[163];
                        break;
                    case "Grapple":
                        objInst.GetComponent<SpriteRenderer>().sprite = UISprites[163];
                        break;
                    case "100%HoleDown":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[132];
                        break;
                    case "100%HoleUp":
                        objInst.GetComponent<UnityEngine.Rendering.Universal.Light2D>().lightCookieSprite = UISprites[38];
                        break;
                    case "Brace":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[96];
                        break;
                    case "Rock":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[41];
                        break;
                    case "LadderDown (Vent)":
                    case "LadderDown (Roof)":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[140];
                        break;
                    case "LadderUp (Ground)":
                    case "LadderUp (Vent)":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[147];
                        break;
                    case "SlatsHorizontal":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[139];
                        objInst.GetComponent<TileCollectionData>().tileData = new TileData();
                        objInst.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                        objInst.GetComponent<TileCollectionData>().tileData.holeStability = -1;
                        break;
                    case "SlatsVertical":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[40];
                        objInst.GetComponent<TileCollectionData>().tileData = new TileData();
                        objInst.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                        objInst.GetComponent<TileCollectionData>().tileData.holeStability = -1;
                        break;
                    case "Table":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[60];
                        break;
                    case "BookBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[95];
                        break;
                    case "MailBox":
                    case "SSMailBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[204];
                        break;
                    case "TailorBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[200];
                        break;
                    case "ClothesBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[201];
                        break;
                    case "DirtyLaundry":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[75];
                        break;
                    case "Washer":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[82];
                        break;
                    case "CleanLaundry":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[76];
                        break;
                    case "TimberBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[87];
                        break;
                    case "FurnitureBox":
                    case "SSToyBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[186];
                        break;
                    case "DeliveryTruckUp":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[193];
                        break;
                    case "DeliveryTruckDown":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[194];
                        break;
                    case "DeliveryTruckRight":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[191];
                        break;
                    case "DeliveryTruckLeft":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[192];
                        break;
                    case "RedBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[202];
                        break;
                    case "BlueBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[203];
                        break;
                    case "Freezer":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[55];
                        break;
                    case "Oven":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[79];
                        break;
                    case "MetalBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[89];
                        break;
                    case "LicensePress":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[91];
                        break;
                    case "PlatesBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[90];
                        break;
                    case "BedVertical":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[264];
                        break;
                    case "JanitorDesk":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[93];
                        break;
                    case "YardWorkBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[211];
                        break;
                    case "BlankDoor":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[179];
                        break;
                    case "StaffDoor":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[176];
                        break;
                    case "WhiteDoor":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[190];
                        break;
                    case "GuardDoor":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[327];
                        break;
                    case "EnteranceDoor":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[177];
                        break;
                    case "WorkDoor":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[174];
                        break;
                    case "CellDoor":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[178];
                        break;
                    case "UtilityDoor":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[175];
                        break;
                    case "ToiletDown":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[253];
                        break;
                    case "ToiletLeft":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[34];
                        break;
                    case "ToiletRight":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[35];
                        break;
                    case "ZipUp":
                    case "ZipRight":
                    case "ZipLeft":
                    case "ZipDown":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[247];
                        break;
                    case "ZipEnd":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[248];
                        break;
                    case "Sink":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[32];
                        break;
                    case "SSTree":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[356];
                        break;
                    case "ChristmasDesk":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[359];
                        break;
                    case "GreenCar":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[367];
                        break;
                    case "BlueCar":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[368];
                        break;
                    case "BrownCar":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[369];
                        break;
                    case "JingleTruck":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[370];
                        break;
                    case "SSSantaSleigh":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[372];
                        break;
                    case "JingleSantaSleigh":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[378];
                        break;
                    case "SSCandyCaneRightTop":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[328];
                        break;
                    case "SSCandyCaneLeftTop":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[329];
                        break;
                    case "SSCandyCaneRightBottom":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[330];
                        break;
                    case "SSCandyCaneLeftBottom":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[331];
                        break;
                    case "SSBoxVertical":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[332];
                        break;
                    case "SSBoxHorizontal":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[333];
                        break;
                    case "SSLetterBags":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[334];
                        break;
                    case "SSPresent1":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[335];
                        break;
                    case "SSPresent2":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[336];
                        break;
                    case "SSPresent3":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[337];
                        break;
                    case "SSLetterBasket":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[339];
                        break;
                    case "SSLetterShredder":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[340];
                        break;
                    case "SSGuardBedDouble":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[343];
                        break;
                    case "SSLamp":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[344];
                        break;
                    case "SSSpecialChair":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[346];
                        break;
                    case "SSCouch":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[347];
                        break;
                    case "SSCarpet":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[348];
                        break;
                    case "SSToyWoodBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[351];
                        break;
                    case "SSSleigh":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[352];
                        break;
                    case "SSSign":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[353];
                        break;
                    case "DTAFCarpet":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[304];
                        break;
                    case "DTAFWorldMap":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[305];
                        break;
                    case "DTAFSharkWalkway":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[306];
                        break;
                    case "DTAFSpecialDesk":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[307];
                        break;
                    case "DTAFComputerLeft":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[308];
                        break;
                    case "DTAFComputerRight":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[309];
                        break;
                    case "DTAFComputerDown":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[310];
                        break;
                    case "DTAFShark":
                        objInst.name = "DTAFSharkWP";
                        break;
                    case "DTAFPlaque":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[320];
                        break;
                    case "DTAFSign":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[323];
                        break;
                    case "DTAFRocket":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[324];
                        break;
                    case "DTAFWardenChair":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[325];
                        break;
                    case "DTAFComputer":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[326];
                        break;
                    case "DTAFCylindar":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[288];
                        break;
                    case "DTAFSpecialChairRight":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[290];
                        break;
                    case "DTAFSpecialChairLeft":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[291];
                        break;
                    case "DTAFComputerStair":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[292];
                        break;
                    case "DTAFComputerBox":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[293];
                        break;
                    case "DTAFComputerCylindar":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[294];
                        break;
                    case "DTAFSpecialChairUp":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[295];
                        break;
                    case "DTAFTableLong":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[296];
                        break;
                    case "DTAFPlantTop":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[297];
                        break;
                    case "DTAFPlantBottom":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[298];
                        break;
                    case "DTAFTruckVertical":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[299];
                        break;
                    case "DTAFTruckHorizontal":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[300];
                        break;
                    case "DTAFSpecialChairDoubleDown":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[301];
                        break;
                    case "DTAFSpecialChairDoubleRight":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[302];
                        break;
                    case "DTAFSpecialChairDoubleUp":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[303];
                        break;
                    case "ETTank":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[268];
                        break;
                    case "ETStatueWalkway":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[269];
                        break;
                    case "ETSpecialDesk":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[270];
                        break;
                    case "ETPlayerDesk":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[271];
                        break;
                    case "ETNPCDesk":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[272];
                        break;
                    case "ETTable":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[273];
                        break;
                    case "ETStatuePlaque":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[278];
                        break;
                    case "ETChair":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[283];
                        break;
                    case "ETLocker":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[285];
                        break;
                    case "ETPhone":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[286];
                        break;
                    case "ETStatue":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[287];
                        break;
                    case "AlcaBoat":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[251];
                        break;
                    case "Bookshelf":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[50];
                        break;
                    case "CutleryTable":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[67];
                        break;
                    case "MedicDesk":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[94];
                        break;
                    case "Locker":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[187];
                        break;
                    case "Payphone":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[189];
                        break;
                    case "Stash":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[224];
                        break;
                    case "VisitorPlayer":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[78];
                        break;
                    case "VisitorNPC":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[78];
                        break;
                    case "Camera":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[72];
                        break;
                    case "GuardBed":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[144];
                        break;
                    case "SolitaryBed":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[148];
                        break;
                    case "Generator":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[165];
                        break;
                    case "CharlieGate":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[229];
                        break;
                    case "CheckpointCharlie":
                        objInst.GetComponent<SpriteRenderer>().sprite = NPCSprites[3];
                        break;
                    case "BedHorizontal":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[265];
                        break;
                    case "PlayerBedHorizontal":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[265];
                        break;
                    case "Concrete":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[282];
                        break;
                    case "Wall":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[349];
                        break;
                    case "SSTreeTop":
                        objInst.GetComponent<SpriteRenderer>().sprite = PrisonObjectSprites[377];
                        break;

                }

                //functionless objects owo
                if (isFunctionless)
                {
                    objInst.name = "FunctionlessObject";
                    objInst.tag = "Untagged";
                    
                    foreach (Component comp in objInst.GetComponents<Component>())
                    {
                        if (comp is SpriteRenderer or Collider2D or Transform)
                        {
                            continue;
                        }

                        if (comp is Behaviour behaviour)
                        {
                            behaviour.enabled = false;
                        }
                    }
                }
            }
        }
    }
    private void SetUndergroundDirt()
    {
        GameObject dirtPrefab = Resources.Load<GameObject>("PrisonPrefabs/Underground/Dirt");
        Vector3 northOffset = new Vector3(0, 1.6f);
        Vector3 southOffset = new Vector3(0, -1.6f);
        Vector3 eastOffset = new Vector3(1.6f, 0);
        Vector3 westOffset = new Vector3(-1.6f, 0);
        bool northOpen;
        bool southOpen;
        bool eastOpen;
        bool westOpen;
        foreach (Transform tile1 in tiles.Find("Underground"))
        {
            northOpen = false;
            southOpen = false;
            eastOpen = false;
            westOpen = false;
            if (tile1.CompareTag("Digable"))
            {
                foreach(Transform tile2 in tiles.Find("Underground"))
                {
                    if (Vector2.Distance(tile2.position, tile1.position + northOffset) <= .01f)
                    {
                        northOpen = true;
                    }
                    if (Vector2.Distance(tile2.position, tile1.position + southOffset) <= .01f)
                    {
                        southOpen = true;
                    }
                    if (Vector2.Distance(tile2.position, tile1.position + eastOffset) <= .01f)
                    {
                        eastOpen = true;
                    }
                    if (Vector2.Distance(tile2.position, tile1.position + westOffset) <= .01f)
                    {
                        westOpen = true;
                    }
                }
                foreach(Transform obj in tiles.Find("UndergroundObjects"))
                {
                    if(obj.name == "Dirt(Clone)")
                    {
                        if (Vector2.Distance(obj.position, tile1.position + northOffset) <= .01f)
                        {
                            northOpen = true;
                        }
                        if (Vector2.Distance(obj.position, tile1.position + southOffset) <= .01f)
                        {
                            southOpen = true;
                        }
                        if (Vector2.Distance(obj.position, tile1.position + eastOffset) <= .01f)
                        {
                            eastOpen = true;
                        }
                        if (Vector2.Distance(obj.position, tile1.position + westOffset) <= .01f)
                        {
                            westOpen = true;
                        }
                    }
                }
                if (!northOpen)
                {
                    GameObject dirtObj = Instantiate(dirtPrefab, tile1.position + northOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
                    dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
                    dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                    dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
                }
                if (!southOpen)
                {
                    GameObject dirtObj = Instantiate(dirtPrefab, tile1.position + southOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
                    dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
                    dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                    dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
                }
                if (!eastOpen)
                {
                    GameObject dirtObj = Instantiate(dirtPrefab, tile1.position + eastOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
                    dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
                    dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                    dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
                }
                if (!westOpen)
                {
                    GameObject dirtObj = Instantiate(dirtPrefab, tile1.position + westOffset, Quaternion.identity, tiles.Find("UndergroundObjects"));
                    dirtObj.GetComponent<TileCollectionData>().tileData = new TileData();
                    dirtObj.GetComponent<TileCollectionData>().tileData.currentDurability = 100;
                    dirtObj.GetComponent<TileCollectionData>().tileData.holeStability = -1;
                }
            }
        }
        foreach (Transform tile in tiles.Find("UndergroundObjects"))
        {
            if (tile.name.StartsWith("Dirt(Clone)"))
            {
                tile.GetComponent<Collider2D>().enabled = true;
            }
        }
    }
    public Map MakeMapObject(string path)
    {
        //unzip files
        string extractPath = Path.Combine(Application.streamingAssetsPath, "temp") + Path.DirectorySeparatorChar;

        ZipFile.ExtractToDirectory(path, extractPath);

        //load Data.ini to a string[]
        string[] data = File.ReadAllLines(Path.Combine(extractPath, "Data.ini"));
        File.Delete(Path.Combine(extractPath, "Data.ini"));

        for (int i = 0; i < data.Length; i++)
        {
            data[i] = data[i].Trim();
            data[i] = data[i].Replace("\n", "");
            data[i] = data[i].Replace("\r", "");
            data[i] = data[i].Replace("\u200B", "");
        }

        string tilesetStr = GetINIVar("Properties", "Tileset", data);
        string groundStr = GetINIVar("Properties", "Ground", data);
        string iconStr = GetINIVar("Properties", "Icon", data);
        string musicStr = GetINIVar("Properties", "Music", data);
        string speechStr = GetINIVar("Properties", "Speech", data);
        string itemsStr = GetINIVar("Properties", "Items", data);

        //load other files to memory
        if (File.Exists(Path.Combine(extractPath, "Tiles.png")))
        {
            tileset = ConvertPNGToSprite(Path.Combine(extractPath, "Tiles.png"));
            File.Delete(Path.Combine(extractPath, "Tiles.png"));
        }
        if (File.Exists(Path.Combine(extractPath, "Ground.png")))
        {
            ground = ConvertPNGToSprite(Path.Combine(extractPath, "Ground.png"));
            File.Delete(Path.Combine(extractPath, "Ground.png"));
        }
        if (File.Exists(Path.Combine(extractPath, "Icon.png")))
        {
            icon = ConvertPNGToSprite(Path.Combine(extractPath, "Icon.png"));
            File.Delete(Path.Combine(extractPath, "Icon.png"));
        }
        if (File.Exists(Path.Combine(extractPath, "Speech.ini")) && speechStr == "Custom")
        {
            speech = File.ReadAllLines(Path.Combine(extractPath, "Speech.ini"));
            File.Delete(Path.Combine(extractPath, "Speech.ini"));
        }
        else
        {
            speech = Resources.Load<TextAsset>("Speech").text.Split("\n");
        }
        if (File.Exists(Path.Combine(extractPath, "Items.ini")) && itemsStr == "Custom")
        {
            Debug.Log("doing the right thing");
            items = File.ReadAllLines(Path.Combine(extractPath, "Items.ini"));
            File.Delete(Path.Combine(extractPath, "Items.ini"));
        }
        else
        {
            Debug.Log("doing the wrong thing");
            items = Resources.Load<TextAsset>("Items").text.Split("\n");
        }
        if (File.Exists(Path.Combine(extractPath, "Music.zip")))
        {
            ZipFile.ExtractToDirectory(Path.Combine(extractPath, "Music.zip"), extractPath);
            StartCoroutine(ConvertMP3ToAudioClip("file://" + extractPath));
            File.Delete(Path.Combine(extractPath, "Music.zip"));
            //it deletes the files in the coroutine
        }
        if (Directory.Exists(Path.Combine(extractPath, "Items")))
        {
            foreach (string file in Directory.GetFiles(Path.Combine(extractPath, "Items")))
            {
                int id = Convert.ToInt32(Path.GetFileName(file).Split('.')[0]);
                Sprite sprite = ConvertPNGToSprite(Path.Combine(extractPath, "Items", file));
                customItemSprites.Add(id, sprite);
            }

            Directory.Delete(Path.Combine(extractPath, "Items"), true);
        }

        string mapName = GetINIVar("Properties", "MapName", data);
        string note = GetINIVar("Properties", "Note", data);
        if (string.IsNullOrEmpty(note))
        {
            note = "";
        }
        note = Regex.Unescape(note);
        string alcaNote = GetINIVar("Properties", "AlcaNote", data);
        if (string.IsNullOrEmpty(alcaNote))
        {
            alcaNote = "";
        }
        alcaNote = Regex.Unescape(alcaNote);
        bool useAlcaNote = GetINIVar("Properties", "UseAlcaNote", data) == "True";
        int noteType = 0;
        try
        {
            noteType = Convert.ToInt32(GetINIVar("Properties", "NoteType", data));
        }
        catch { }
        bool useDiffWardenName = GetINIVar("Properties", "UseDiffWardenName", data) == "True";
        string warden = GetINIVar("Properties", "Warden", data);
        string wardenName = warden;
        if (useDiffWardenName)
        {
            wardenName = GetINIVar("Properties", "DiffWardenName", data);
        }
        int guardCount = Convert.ToInt32(GetINIVar("Properties", "Guards", data));
        int inmateCount = Convert.ToInt32(GetINIVar("Properties", "Inmates", data));
        if (tilesetStr != "Custom")
        {
            tileset = TextureToSprite(givenDataScript.tileTextureList[tilesetDict[prisonDict[tilesetStr]]]);
        }
        if (groundStr != "Custom")
        {
            if (groundStr == "black")
            {
                ground = TextureToSprite(givenDataScript.groundTextureList[19]);
            }
            else
            {
                ground = TextureToSprite(givenDataScript.groundTextureList[tilesetDict[prisonDict[groundStr]]]);
            }
        }

        //music for non custom (custom was set before at the file place)
        AudioClip freetime = null;
        AudioClip chow = null;
        AudioClip escaped = GetGivenData.instance.musicList[10];
        AudioClip lightsout = null;
        AudioClip lockdown = null;
        AudioClip rollcall = null;
        AudioClip shower = null;
        AudioClip work = null;
        AudioClip workout = null;
        Dictionary<string, int> freetimeDict = new Dictionary<string, int>
        {
            { "perks", 24 }, { "stalag", 39 }, { "shankton", 27 }, {"jungle", 21 }, { "sanpancho", 26 },
            { "irongate", 20 }, { "JC", 29 }, { "BC", 27 }, { "london", 27 }, { "PCP", 27 }, { "SS", 29 },
            { "DTAF", 2 }, { "ET", 11 }, { "alca", 0 }, { "fhurst", 27 }, { "epsilon", 27 }, { "bamford", 27 }
        };

        if(musicStr != "Custom")
        {
            freetime = GetGivenData.instance.musicList[freetimeDict[musicStr]];
        }

        switch (musicStr)
        {
            case "perks":
            case "stalag":
            case "shankton":
            case "jungle":
            case "sanpancho":
            case "irongate":
            case "BC":
            case "london":
            case "PCP":
            case "alca":
            case "fhurst":
            case "epsilon":
            case "bamford":
                chow = GetGivenData.instance.musicList[1];
                lightsout = GetGivenData.instance.musicList[22];
                lockdown = GetGivenData.instance.musicList[23];
                rollcall = GetGivenData.instance.musicList[25];
                shower = GetGivenData.instance.musicList[28];
                work = GetGivenData.instance.musicList[42];
                workout = GetGivenData.instance.musicList[43];
                break;
            case "JC":
            case "SS":
                chow = GetGivenData.instance.musicList[30];
                lightsout = GetGivenData.instance.musicList[31];
                lockdown = GetGivenData.instance.musicList[32];
                rollcall = GetGivenData.instance.musicList[33];
                shower = GetGivenData.instance.musicList[34];
                work = GetGivenData.instance.musicList[37];
                workout = GetGivenData.instance.musicList[38];
                break;
            case "ET":
                chow = GetGivenData.instance.musicList[12];
                lightsout = GetGivenData.instance.musicList[13];
                lockdown = GetGivenData.instance.musicList[14];
                rollcall = GetGivenData.instance.musicList[15];
                shower = GetGivenData.instance.musicList[16];
                work = GetGivenData.instance.musicList[18];
                workout = GetGivenData.instance.musicList[19];
                break;
            case "DTAF":
                chow = GetGivenData.instance.musicList[3];
                lightsout = GetGivenData.instance.musicList[4];
                lockdown = GetGivenData.instance.musicList[5];
                rollcall = GetGivenData.instance.musicList[6];
                shower = GetGivenData.instance.musicList[7];
                work = GetGivenData.instance.musicList[8];
                workout = GetGivenData.instance.musicList[9];
                break;
            case "Custom":
                break;
        }

        if(musicStr != "Custom")
        {
            music = new List<AudioClip>
            {
                chow, escaped, lightsout, lockdown, rollcall, shower, work, workout, freetime
            };
        }

        if (iconStr == "None")
        {
            icon = Resources.Load<Sprite>("Map Editor Resources/UI Stuff/noicon");
        }
        int npcLevel = Convert.ToInt32(GetINIVar("Properties", "NPCLevel", data));
        string grounds = GetINIVar("Properties", "Grounds", data);
        string sizeStr = GetINIVar("Properties", "Size", data);
        string[] sizeParts = sizeStr.Split('x');
        int sizeX = Convert.ToInt32(sizeParts[0]);
        int sizeY = Convert.ToInt32(sizeParts[1]);
        string hint1 = Regex.Unescape(GetINIVar("Properties", "Hint1", data));
        string hint2 = Regex.Unescape(GetINIVar("Properties", "Hint2", data));
        string hint3 = Regex.Unescape(GetINIVar("Properties", "Hint3", data));
        string snowingStr = GetINIVar("Properties", "Snowing", data);
        string stunRodsStr = GetINIVar("Properties", "StunRods", data);
        string ssVisitorsStr = GetINIVar("Properties", "SSVisitors", data);
        bool snowing = false;
        bool stunRods = false;
        if (snowingStr == "True")
        {
            snowing = true;
        }
        if (stunRodsStr == "True")
        {
            stunRods = true;
        }
        bool ssVisitors = ssVisitorsStr == "True";
        bool etSpeech = GetINIVar("Properties", "ETSpeech", data) == "True";
        bool tutorial = GetINIVar("Properties", "Tutorial", data) == "True";
        bool customTileAttributes = GetINIVar("Properties", "CustomTileAttributes", data) == "True";
        List<Tile> tileList = new List<Tile>();
        if (customTileAttributes)
        {
            for (int i = 0; i < 100; i++)
            {
                string rawTileData = GetINIVar("TileAttributes", "tile" + i.ToString(), data);
                string[] tileData = rawTileData.Split(";");
                int tileType = Convert.ToInt32(tileData[0]);
                int roofLedgeType = Convert.ToInt32(tileData[1]);
                int roofFloorHeight = Convert.ToInt32(tileData[2]);
                bool drawsShads = tileData[3] == "True";
                bool drawAbovePlayer = tileData[4] == "True";
                bool canPath = tileData[5] == "True";
                bool belowShads = tileData[6] == "True";
                bool seeThrough = tileData[7] == "True";
                bool isBroken = tileData[8] == "True";
                Tile tile = new Tile(tileType, roofLedgeType, roofFloorHeight, drawsShads, drawAbovePlayer, canPath, belowShads, seeThrough, isBroken);
                tileList.Add(tile);
            }
        }
        else
        {
            string theMapName = tilesetStr;
            if (!prisonNames.Contains(theMapName))
            {
                theMapName = "perks"; //default to the perks tileset preset
            }
            string[] tilesetData = Resources.Load<TextAsset>("TilesetData").text.Split("\n");
            for(int i = 0; i < 100; i++)
            {
                string rawTileData = GetINIVar(theMapName, "tile" + i.ToString(), tilesetData);
                string[] tileData = rawTileData.Split(";");
                int tileType = Convert.ToInt32(tileData[0]);
                int roofLedgeType = Convert.ToInt32(tileData[1]);
                int roofFloorHeight = Convert.ToInt32(tileData[2]);
                bool drawsShads = tileData[3] == "True";
                bool drawAbovePlayer = tileData[4] == "True";
                bool canPath = tileData[5] == "True";
                bool belowShads = tileData[6] == "True";
                bool seeThrough = tileData[7] == "True";
                bool isBroken = tileData[8] == "True";
                Tile tile = new Tile(tileType, roofLedgeType, roofFloorHeight, drawsShads, drawAbovePlayer, canPath, belowShads, seeThrough, isBroken);
                tileList.Add(tile);
            }
        }
        Tile brokenTile = null;
        foreach(Tile tile in tileList)
        {
            if (tile.isBroken)
            {
                brokenTile = tile;
                break;
            }
        }
        if(brokenTile == null)
        {
            brokenTile = new Tile(4, 0, 1, false, false, true, true, true, true);
        }
        string playerBody = bodyDict[Convert.ToInt32(GetINIVarForPicker("Properties", "PlayerCharacter", data))];
        string playerOutfit = outfitDict[Convert.ToInt32(GetINIVarForPicker("Properties", "PlayerOutfit", data))];
        string npcBody = bodyDict[Convert.ToInt32(GetINIVarForPicker("Properties", "NPCCharacter", data))];
        string npcOutfit = outfitDict[Convert.ToInt32(GetINIVarForPicker("Properties", "NPCOutfit", data))];
        string wardenCharacter = wardenCharacterDict[Convert.ToInt32(GetINIVarForPicker("Properties", "WardenCharacter", data))];
        List<string> routineSet = GetINISet("Routine", data);
        Dictionary<int, string> routineDict = new Dictionary<int, string>();
        foreach (string str in routineSet)
        {
            if (!string.IsNullOrEmpty(str))
            {
                string[] strParts = str.Split('=');
                int time = Convert.ToInt32(strParts[0]);
                string period = strParts[1];
                routineDict.Add(time, period);
            }
        }
        string startingJob = GetINIVar("Jobs", "StartingJob", data);
        bool janitor = GetINIVar("Properties", "Janitor", data) == "True";
        bool gardening = GetINIVar("Properties", "Gardening", data) == "True";
        bool laundry = GetINIVar("Properties", "Laundry", data) == "True";
        bool kitchen = GetINIVar("Properties", "Kitchen", data) == "True";
        bool tailor = GetINIVar("Properties", "Tailor", data) == "True";
        bool woodshop = GetINIVar("Properties", "Woodshop", data) == "True";
        bool metalshop = GetINIVar("Properties", "Metalshop", data) == "True";
        bool deliveries = GetINIVar("Properties", "Deliveries", data) == "True";
        bool mailman = GetINIVar("Properties", "Mailman", data) == "True";
        bool library = GetINIVar("Properties", "Library", data) == "True";
        bool letter = GetINIVar("Properties", "LetterOrganization", data) == "True";
        bool toymaker = GetINIVar("Properties", "Toymaker", data) == "True";
        bool taskmaster = GetINIVar("Properties", "Taskmaster", data) == "True";
        bool manure = GetINIVar("Properties", "ManureControl", data) == "True";
        List<int[]> tilesList = new List<int[]>();
        List<string> groundTiles = GetINISet("GroundTiles", data);
        List<string> undergroundTiles = GetINISet("UndergroundTiles", data);
        List<string> ventTiles = GetINISet("VentTiles", data);
        List<string> roofTiles = GetINISet("RoofTiles", data);
        foreach (string str in groundTiles)
        {
            string[] strParts = str.Split('=');
            string[] tileVars = strParts[1].Split(',');
            int tileID = Convert.ToInt32(strParts[0].Split('e')[1]);
            int posX = Convert.ToInt32(tileVars[0]);
            int posY = Convert.ToInt32(tileVars[1]);
            int layer = 1;
            int[] tileArr = new int[4]
            {
                tileID, posX, posY, layer
            };
            tilesList.Add(tileArr);
        }
        foreach (string str in undergroundTiles)
        {
            string[] strParts = str.Split('=');
            string[] tileVars = strParts[1].Split(',');
            int tileID = Convert.ToInt32(strParts[0].Split('e')[1]);
            int posX = Convert.ToInt32(tileVars[0]);
            int posY = Convert.ToInt32(tileVars[1]);
            int layer = 0;
            int[] tileArr = new int[4]
            {
                tileID, posX, posY, layer
            };
            tilesList.Add(tileArr);
        }
        foreach (string str in ventTiles)
        {
            string[] strParts = str.Split('=');
            string[] tileVars = strParts[1].Split(',');
            int tileID = Convert.ToInt32(strParts[0].Split('e')[1]);
            int posX = Convert.ToInt32(tileVars[0]);
            int posY = Convert.ToInt32(tileVars[1]);
            int layer = 2;
            int[] tileArr = new int[4]
            {
                tileID, posX, posY, layer
            };
            tilesList.Add(tileArr);
        }
        foreach (string str in roofTiles)
        {
            string[] strParts = str.Split('=');
            string[] tileVars = strParts[1].Split(',');
            int tileID = Convert.ToInt32(strParts[0].Split('e')[1]);
            int posX = Convert.ToInt32(tileVars[0]);
            int posY = Convert.ToInt32(tileVars[1]);
            int layer = 3;
            int[] tileArr = new int[4]
            {
                tileID, posX, posY, layer
            };
            tilesList.Add(tileArr);
        }
        List<string> groundObjSet = GetINISet("GroundObjects", data);
        List<string> undergroundObjSet = GetINISet("UndergroundObjects", data);
        List<string> ventObjSet = GetINISet("VentObjects", data);
        List<string> roofObjSet = GetINISet("RoofObjects", data);
        List<string> objNames = new List<string>();
        List<float[]> objVars = new List<float[]>();
        foreach (string str in groundObjSet)
        {
            if (!string.IsNullOrEmpty(str))
            {
                string[] strParts = str.Split("=");
                objNames.Add(strParts[0]);
                string[] varParts = strParts[1].Split(',');
                float[] vars = new float[3]
                {
                    Convert.ToSingle(varParts[0]),
                    Convert.ToSingle(varParts[1]),
                    1
                };

                objVars.Add(vars);
            }
        }
        foreach (string str in undergroundObjSet)
        {
            if (!string.IsNullOrEmpty(str))
            {
                string[] strParts = str.Split("=");
                objNames.Add(strParts[0]);
                string[] varParts = strParts[1].Split(',');
                float[] vars = new float[3]
                {
                    Convert.ToSingle(varParts[0]),
                    Convert.ToSingle(varParts[1]),
                    0
                };

                objVars.Add(vars);
            }
        }
        foreach (string str in ventObjSet)
        {
            if (!string.IsNullOrEmpty(str))
            {
                string[] strParts = str.Split("=");
                objNames.Add(strParts[0]);
                string[] varParts = strParts[1].Split(',');
                float[] vars = new float[3]
                {
                    Convert.ToSingle(varParts[0]),
                    Convert.ToSingle(varParts[1]),
                    2
                };

                objVars.Add(vars);
            }
        }
        foreach (string str in roofObjSet)
        {
            if (!string.IsNullOrEmpty(str))
            {
                string[] strParts = str.Split("=");
                objNames.Add(strParts[0]);
                string[] varParts = strParts[1].Split(',');
                float[] vars = new float[3]
                {
                    Convert.ToSingle(varParts[0]),
                    Convert.ToSingle(varParts[1]),
                    3
                };

                objVars.Add(vars);
            }
        }
        List<string> zoneNames = new List<string>();
        List<float[]> zoneVars = new List<float[]>();
        List<string> zoneSet = GetINISet("Zones", data);
        foreach(string str in zoneSet)
        {
            string[] strParts = str.Split('=');
            zoneNames.Add(strParts[0]);
            string[] varParts = strParts[1].Split(';');
            string[] posParts = varParts[0].Split(',');
            string[] aSizeParts = varParts[1].Split("x");
            float[] vars = new float[4]
            {
                Convert.ToSingle(posParts[0]), Convert.ToSingle(posParts[1]),
                Convert.ToSingle(aSizeParts[0]), Convert.ToSingle(aSizeParts[1])
            };

            zoneVars.Add(vars);
        }

        //get amount of items
        int amountOfItems = 0;
        foreach(string str in items)
        {
            if(str.Contains("[") && str.Contains("]"))
            {
                try
                {
                    Convert.ToInt32(str.Replace("[", "").Replace("]", "").Replace("\n", "").Replace("\r", ""));
                    amountOfItems++;
                }
                catch { }
            }
        }

        string fileName = Path.GetFileNameWithoutExtension(path);

        string[] groundObjectProperties = GetINISet("GroundObjectProperties", data).ToArray();
        string[] undergroundObjectProperties = GetINISet("UndergroundObjectProperties", data).ToArray();
        string[] ventObjectProperties = GetINISet("VentObjectProperties", data).ToArray();
        string[] roofObjectProperties = GetINISet("RoofObjectProperties", data).ToArray();

        string folder = Path.GetDirectoryName(path);
        folder = Path.GetFileName(folder);
        int type = 2;
        switch (folder)
        {
            case "MainPrisons":
                type = 0;
                break;
            case "BonusPrisons":
                type = 1;
                break;
            case "CustomPrisons":
                type = 2;
                break;
        }

        Map map = new Map(fileName, type, mapName, note, noteType, wardenName, warden, useAlcaNote, alcaNote, guardCount, inmateCount, tilesetStr, groundStr, musicStr, speechStr, itemsStr, tileset, ground, icon, speech, items, music, customItemSprites, groundObjectProperties, undergroundObjectProperties, ventObjectProperties, roofObjectProperties, amountOfItems, npcLevel, grounds, sizeX, sizeY, hint1, hint2, hint3, snowing, stunRods, ssVisitors, etSpeech, tutorial, playerBody, playerOutfit, npcBody, npcOutfit, wardenCharacter, routineDict, startingJob, janitor, gardening, laundry, kitchen, tailor, woodshop, metalshop, deliveries, mailman, library, letter, toymaker, taskmaster, manure, tilesList, objNames, objVars, zoneNames, zoneVars, tileList, brokenTile);
        return map;
    }
    private Sprite ConvertPNGToSprite(string path)
    {
        byte[] pngBytes = File.ReadAllBytes(path);
        Texture2D texture = new Texture2D(2, 2);
        texture.LoadImage(pngBytes);

        texture.filterMode = FilterMode.Point;

        return Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), new Vector2(.5f, .5f), 100.0f);
    }
    private IEnumerator ConvertMP3ToAudioClip(string path)
    {
        foreach (string name in musicNames)
        {
            using (UnityWebRequest www = UnityWebRequestMultimedia.GetAudioClip(Path.Combine(path, name), AudioType.MPEG))
            {
                yield return www.SendWebRequest();

                if (www.result != UnityWebRequest.Result.Success)
                {
                    Debug.LogError("Error loading audio: " + www.error);
                }
                else
                {
                    music.Add(DownloadHandlerAudioClip.GetContent(www));
                }
            }
            File.Delete(Path.Combine(path, name));
        }
    }
    private Sprite TextureToSprite(Texture2D texture)
    {
        return Sprite.Create(
            texture,
            new Rect(0, 0, texture.width, texture.height),
            new Vector2(0.5f, 0.5f), // pivot in the center
            100f                     // pixels per unit
        );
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
    private Texture2D textureCornerGet(Texture2D source, int sizeX, int sizeY)
    {
        Color[] pixels = source.GetPixels(0, 0, sizeX, sizeY);

        Texture2D cornerTex = new Texture2D(sizeX, sizeY, source.format, false);
        cornerTex.SetPixels(pixels);
        cornerTex.Apply();
        cornerTex.filterMode = FilterMode.Point;

        return cornerTex;
    }
    private List<Sprite> SliceAndDice(Sprite tileset)
    {
        Texture2D tilesetTex = tileset.texture;
        List<Sprite> tileList = new List<Sprite>();

        int tileWidth = 16;
        int tileHeight = 16;

        // Start from the top row and move down
        for (int y = tilesetTex.height - tileHeight; y >= 0; y -= tileHeight)
        {
            for (int x = 0; x < tilesetTex.width; x += tileWidth)
            {
                Rect rect = new Rect(x, y, tileWidth, tileHeight);
                Sprite subSprite = Sprite.Create(tilesetTex, rect, new Vector2(.5f, .5f), 100f);
                tileList.Add(subSprite);
            }
        }

        return tileList;
    }
}
