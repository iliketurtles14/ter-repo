using UnityEngine;
using Discord.Sdk;
using System.Linq;
using UnityEngine.SceneManagement;
using System.Collections;
using System;
public class DiscordDisplay : MonoBehaviour
{
    private Client client;
    public static DiscordDisplay instance { get; private set; }
    private ulong clientID = 1583683053988089878;
    private string scene;
    private int setDay;
    private string setPrison;
    private bool ready = false;
    private Map currentMap;
    private Routine routineScript;
    private ulong gameTime;
    private void Start()
    {
        gameTime = Convert.ToUInt64(DateTimeOffset.UtcNow.ToUnixTimeMilliseconds());
    }
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);

        client = new Client();
        client.SetApplicationId(clientID);
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        setDay = -1;
        setPrison = null;
        ready = false;

        this.scene = scene.name;
        switch (this.scene)
        {
            case "Main Menu":
                SetNewActivity("In Main Menu");
                break;
            case "Map Editor":
                SetNewActivity("In Map Editor");
                break;
            case "Prison":
                StartCoroutine(StartWait());
                break;
        }
    }
    private IEnumerator StartWait()
    {
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        yield return new WaitForEndOfFrame();
        routineScript = RootObjectCache.GetRoot("InventoryCanvas").transform.Find("Time").GetComponent<Routine>();
        currentMap = RootObjectCache.GetRoot("ScriptObject").GetComponent<LoadPrison>().currentMap;
        ready = true;
    }
    private void Update()
    {
        if(scene != "Prison" || !ready)
        {
            return;
        }

        if(setDay != routineScript.day || setPrison != currentMap.mapName)
        {
            setDay = routineScript.day;
            setPrison = currentMap.mapName;
            SetNewActivity("In " + setPrison, "Day " + setDay.ToString());
        }
    }
    private void OnApplicationQuit()
    {
        client.Disconnect();
        client.Dispose();
        client = null;
    }
    public void SetNewActivity(string details)
    {
        Activity activity = new Activity();
        activity.SetType(ActivityTypes.Playing);
        activity.SetDetails(details);
        ActivityTimestamps timestamps = new ActivityTimestamps();
        timestamps.SetStart(gameTime);
        activity.SetTimestamps(timestamps);
        client.UpdateRichPresence(activity, (ClientResult result) =>
        {
            if (result.Successful())
            {
                Debug.Log("Rich presence updated!");
            }
            else
            {
                Debug.LogError(result.Error());
            }
        });
    }
    public void SetNewActivity(string details, string state)
    {
        Activity activity = new Activity();
        activity.SetType(ActivityTypes.Playing);
        activity.SetDetails(details);
        activity.SetState(state);
        ActivityTimestamps timestamps = new ActivityTimestamps();
        timestamps.SetStart(gameTime);
        activity.SetTimestamps(timestamps);
        client.UpdateRichPresence(activity, (ClientResult result) =>
        {
            if (result.Successful())
            {
                Debug.Log("Rich presence updated!");
            }
            else
            {
                Debug.LogError(result.Error());
            }
        });
    }
}
