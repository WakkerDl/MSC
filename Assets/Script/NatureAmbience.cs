using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NatureAmbience : MonoBehaviour
{
    public DayNightCycle dayNightCycle;
    public AudioSource birdsSource;
    public AudioSource cricketsSource;
    public float maxVolume = 0.15f;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float hour = dayNightCycle.currentTime;

        float targetBirds = 0f;
        float targetCrickets = 0f;

        if(hour >= 8f && hour < 9f)
        {
            targetBirds = Mathf.InverseLerp(8f, 9f, hour) * maxVolume;
        }
        else if(hour >= 9f && hour < 19f)
        {
            targetBirds = maxVolume;
        }
        else if(hour >= 19f && hour <= 21.5f)
        {
            targetBirds = Mathf.InverseLerp(21.5f, 19f, hour) * maxVolume;
        }

        if (hour >= 20.5f && hour < 22f)
        {
            targetCrickets = Mathf.InverseLerp(20.5f, 22f, hour) * maxVolume;
        }
        else if(hour >= 22f || hour < 5f)
        {
            targetCrickets = maxVolume;
        }
        else if(hour >= 5f && hour <= 6f)
        {
            targetCrickets = Mathf.InverseLerp(6f, 5f, hour) * maxVolume;
        }

        birdsSource.volume = Mathf.MoveTowards(birdsSource.volume, targetBirds, Time.deltaTime * 0.15f);
        cricketsSource.volume = Mathf.MoveTowards(cricketsSource.volume, targetCrickets, Time.deltaTime * 0.15f);
    }
}
