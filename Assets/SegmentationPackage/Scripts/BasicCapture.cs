using System;
using UnityEngine;

[System.Serializable]
public class BasicCapture: MonoBehaviour
{
    public virtual int GetHeight() { return 0;  }
    public virtual int GetWidth() { return 0;  }
    public virtual int GetChannels() { return 0;  }
    public virtual void GetImg(ref IntPtr ptr) {}
    public virtual bool IsReady() { return false;  }
}
