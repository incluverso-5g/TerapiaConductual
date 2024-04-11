using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace BusControl2 {
    public class BusControl : MonoBehaviour
    {
        public Animator Door1;
        public Animator Door2;
        public Animator StopSign1;
        public Animator StopSign3;

        public float OpenCloseSpeed;

        public bool isOpen = true;

        public void Open(bool open = true)
        {
            string action = "";
            if (open)
            {
                action = "Open";
            }
            else
            {
                action = "Close";
            }
            Door1.SetTrigger(action);
            Door2.SetTrigger(action);
            StopSign1.SetTrigger(action);
            StopSign3.SetTrigger(action);
            isOpen = !isOpen;
        }

        public void ToggleDoor()
        {
            if (isOpen)
            {
                Open(false);
            }
            else
            {
                Open(true);
            }
        }
    }
}

