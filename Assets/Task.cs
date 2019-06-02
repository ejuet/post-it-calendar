using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Notifications.Android;

namespace Pinnwand
{

    [System.Serializable]
    public class Task
    {
        public string title;
        public string infoText;

        public bool done;

        //notification:
        public int identifier;
        public System.DateTime fireTime;
        public bool notificationActive;
        

        public Task()
        {
            title = "";
            infoText = "";
            done = false;
            identifier = -7;
            fireTime = System.DateTime.Now;
            notificationActive = false;
        }
        public Task(string title, string info) : this()
        {
            infoText = info;
            this.title = title;
        }
        public Task(string title, string info, System.DateTime fireT) : this(title, info)
        {
            fireTime = fireT;
        }
    }

    
}
