using System;
using UnityEngine;

public class PlayerConfig
{

    public static String HandsIP
    {
        set
        {
            PlayerPrefs.SetString("HandsIP", value);
        }
        get
        {
            return PlayerPrefs.GetString("HandsIP");
        }
    }

    public static String HandsPub
    {
        set
        {
            PlayerPrefs.SetString("HandsPub", value);
        }
        get
        {
            return PlayerPrefs.GetString("HandsPub");
        }
    }
    public static String HandsSub
    {
        set
        {
            PlayerPrefs.SetString("HandsSub", value);
        }
        get
        {
            return PlayerPrefs.GetString("HandsSub");
        }
    }
    public static String ExtraDelay
    {
        set
        {
            PlayerPrefs.SetString("ExtraDelay", value);
        }
        get
        {
            return PlayerPrefs.GetString("ExtraDelay");
        }
    }
}
