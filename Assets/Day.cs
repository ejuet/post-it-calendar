using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

namespace Pinnwand
{
    [System.Serializable]
    public class Day
    {
        public DateTime date = new DateTime();
        public List<Task> tasks;

        public Day()
        {
            tasks = new List<Task>();
        }

        public Day(int day, int month, int year)
        {
            tasks = new List<Task>();
            date = new DateTime(year, month, day);
        }

        public Day(DateTime date)
        {
            this.date = date;
            tasks = new List<Task>();
        }
    }
}

