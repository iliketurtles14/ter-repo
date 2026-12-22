using System.Collections;
using UnityEngine;

public class ETPlaqueAnim : MonoBehaviour
{
    private DataSender ds;
    private PauseController pc;
    private Sprite s1;
    private Sprite s2;
    private Sprite s3;
    private Sprite s4;
    private SpriteRenderer sr;
    private void Start()
    {
        ds = DataSender.instance;
        pc = RootObjectCache.GetRoot("ScriptObject").GetComponent<PauseController>();
        s1 = ds.PrisonObjectImages[278];
        s2 = ds.PrisonObjectImages[279];
        s3 = ds.PrisonObjectImages[280];
        s4 = ds.PrisonObjectImages[281];
        sr = GetComponent<SpriteRenderer>();
        StartCoroutine(Anim());
    }
    private IEnumerator Anim()
    {
        while (true)
        {
            sr.sprite = s1;
            float time = 0f;
            while(time <= 2.067f)
            {
                if (pc.isPaused)
                {
                    yield return null;
                    continue;
                }
                time += Time.deltaTime;
                yield return null;
            }
            sr.sprite = s2;
            time = 0f;
            while (time <= .184f)
            {
                if (pc.isPaused)
                {
                    yield return null;
                    continue;
                }
                time += Time.deltaTime;
                yield return null;
            }
            sr.sprite = s3;
            time = 0f;
            while (time <= .184f)
            {
                if (pc.isPaused)
                {
                    yield return null;
                    continue;
                }
                time += Time.deltaTime;
                yield return null;
            }
            sr.sprite = s4;
            time = 0f;
            while (time <= .184f)
            {
                if (pc.isPaused)
                {
                    yield return null;
                    continue;
                }
                time += Time.deltaTime;
                yield return null;
            }
        }
    }
}
