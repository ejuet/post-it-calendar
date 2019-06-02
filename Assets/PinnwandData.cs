using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Pinnwand
{
    [System.Serializable]
    public class PinnwandData
    {
        public string info;
        public List<Day> allDays = new List<Day>();

        public List<Day> deletedDays = new List<Day>();
        public List<Task> deletedTasks = new List<Task>();

        public PinnwandData()
        {
            allDays = new List<Day>();
            deletedDays = new List<Day>();
            deletedTasks = new List<Task>();
        }


    }
}



