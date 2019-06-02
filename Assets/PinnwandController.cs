using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Pinnwand;
using System;
using System.Linq;
using UnityEngine.EventSystems;
using System.Collections.ObjectModel;
using Unity.Notifications.Android;
using FantomLib;

public class PinnwandController : MonoBehaviour {


    //Kopie von abgespeichertem :
    //public UDateTime a;

    public PinnwandData data;

    #region prefabs

    public GameObject dayPrefab;
    public GameObject taskPrefab;
    #endregion

    #region UI
    public GameObject daysView;
    public Button newDateBtn;
    public GameObject TaskEditor;
    public Text binText;
    public GameObject NotifEditor;
    public Text notifDateString;
    public Text notifTimeString;
    public Toggle notifActiveToggle;
    #endregion

    #region lists
    public List<GameObject> days;
    public List<GameObject> tasks;
    #endregion

    public int e;

    // Use this for initialization
    void Start () {


        //data = new PinnwandData();

        //data.allDays.Add(new Day(System.DateTime.Now));
        ////data.allDays.Add(new Day(1, 1, 2001));
        ////data.allDays.Add(new Day(5, 1, 2009));
        ////data.allDays.Add(new Day(3, 1, 2001));
        ////data.allDays.Add(new Day(2, 1, 2001));
        ////data.allDays[0].tasks.Add(new Task("nee"));

        //data.allDays.Sort((a, b) => a.date.CompareTo(b.date));

        //PinnwandDataEditor.SavePinnwandData(data);

        UpdateCalendar();

        #region test notification

        //NotifT();
        
        #endregion
    }

    //private void OnEnable()
    //{
    //    newDateBtn.GetComponent<FantomLib.DatePickerController>().OnResult.AddListener(AddDayObject);
    //}
    //private void OnDisable()
    //{
    //    newDateBtn.GetComponent<FantomLib.DatePickerController>().OnResult.RemoveListener(AddDayObject);
    //}

    void UpdateCalendar()
    {

        #region data holen
        data = PinnwandDataEditor.LoadPinnwandData();
        if (data == null)
        {
            data = new PinnwandData();
        }
        #endregion

        #region entfernen

        foreach(GameObject g in days)
        {
            Destroy(g.gameObject);
        }

        #endregion

        #region erzeugen

        foreach (Day d in data.allDays)
        {
            //Debug.Log(d.tasks[0].infoText);
            CreateDayObject(d);
        }

        #endregion

        #region bin

        string bint = "Deleted Days: \n\n";

        int dayI = 0;
        foreach(Day del in data.deletedDays)
        {
            dayI++;

            bint += "("+ dayI + ")" + del.date.ToLongDateString() + "\n";

            int taskI = 0;
            foreach(Task t in del.tasks)
            {
                taskI++;

                bint += taskI + ". Task '" + t.title + "': '" + t.infoText + "' ";
            }
            bint += "\n\n";
        }

        bint += "Deleted Tasks: \n\n";

        int TaskI = 0;
        foreach (Task del in data.deletedTasks)
        {
            TaskI++;
            bint += TaskI + ". Task '" + del.title + "': " + del.infoText + "' ";
            bint += "\n\n";
        }

        binText.text = bint;
        
        #endregion
    }

    void CreateDayObject(Day day)
    {
        GameObject go = Instantiate(dayPrefab, daysView.transform);
        days.Add(go);
        go.name = "DayPanel";

        if (day.date == null)
        {
            day.date = new DateTime(2020, 01, 02);
        }

        go.GetComponent<DayPanel>().myDay = day;

        Text dateTxt = go.transform.Find("dateText").GetComponent<Text>();

        Debug.Log(day.date);
        dateTxt.text = day.date.ToLongDateString();

        Transform taskCont = go.FindInChildren("Content").transform;

        foreach (Task t in day.tasks)
        {
            GameObject tObj = Instantiate(taskPrefab, taskCont);
            Text taskTxt = tObj.transform.Find("taskText").GetComponent<Text>();
            Text titleTxt = tObj.transform.Find("taskTitle").GetComponent<Text>();
            Toggle doneT = tObj.FindInChildren("DoneToggle").GetComponent<Toggle>();

            taskTxt.text = t.infoText;
            titleTxt.text = t.title;
            doneT.isOn = t.done;

            if (t.done)
            {
                //taskTxt.fontStyle = FontStyles.Strikethrough;
                //titleTxt.fontStyle = FontStyles.Strikethrough;
            }

            tObj.GetComponent<TaskPanel>().myTask = t;
            
            tasks.Add(tObj);

        }

        //indexe anpassen:

        //foreach(GameObject pan in tasks)
        //{
            //int i = pan.transform.GetSiblingIndex();
            //Task thiss = pan.GetComponent<TaskPanel>().myTask;
            //int dayIndex = data.allDays.IndexOf(day);
            //int taskindex = data.allDays[dayIndex].tasks.IndexOf(thiss);
            
        //}
        //PinnwandDataEditor.SavePinnwandData(data);
    }

    public void AddDayObject(string date)
    {
        DateTime chosen = Convert.ToDateTime(date);

        PinnwandData bisher = PinnwandDataEditor.LoadPinnwandData();

        if (bisher.allDays == null)
        {
            bisher.allDays = new List<Day>();
        }

        foreach(Day dd in bisher.allDays)
        {
            if(dd.date == chosen)
            {
                return;
            }
        }

        bisher.allDays.Add(new Day(chosen));
        bisher.allDays.Sort((a, b) => a.date.CompareTo(b.date));

        PinnwandDataEditor.SavePinnwandData(bisher);

        UpdateCalendar();

        //CreateDayObject(new Day(chosen));
        
    }

    public void ToggleTaskEditor(bool active)
    {

        TaskEditor.SetActive(active);

        if (active)
        {
            UpdateTaskEditor();
        }
        else
        {
            //SaveTaskFromEditor();
            //SaveEditedTask();
            SaveeEditedTask();
        }
    }
    

    void UpdateTaskEditor()
    {
        if(EventSystem.current.currentSelectedGameObject.transform.parent.GetComponent<TaskPanel>() != null)
        {

            lastEditedTask = EventSystem.current.currentSelectedGameObject.transform.parent.gameObject;
        }

        Task thiss = lastEditedTask.GetComponent<TaskPanel>().myTask;

        if (thiss != null)
        {
            InputField taskInput = TaskEditor.FindInChildren("TaskInput").GetComponent<InputField>();
            taskInput.text = thiss.infoText;

            InputField titleInput = TaskEditor.FindInChildren("HeadlineInput").GetComponent<InputField>();
            titleInput.text = thiss.title;

            if (notifDateString.gameObject.activeInHierarchy)
            {
                notifDateString.text = thiss.fireTime.Date.ToLongDateString();
                notifTimeString.text = thiss.fireTime.TimeOfDay.ToString();

                //notifDateString.GetComponentInParent<DatePickerController>().defaultDate = thiss.fireTime.ToString("yyyy/M/d");
                //notifTimeString.GetComponentInParent<TimePickerController>().defaultTime = thiss.fireTime.ToString("H:mm");

                notifDateString.GetComponentInParent<DatePickerController>().defaultDate = thiss.fireTime.Year + "/" + thiss.fireTime.Month + "/" + thiss.fireTime.Day;
                notifTimeString.GetComponentInParent<TimePickerController>().defaultTime = thiss.fireTime.Hour + ":" + thiss.fireTime.Minute;

                notifActiveToggle.isOn = thiss.notificationActive;
            }
            
        }

        
    }

    //ersetzt durch saveeditedtask
    //void SaveTaskFromEditor()
    //{
    //    Day neuerTag = new Day();
    //    neuerTag = lastEdited.myDay;


    //    //Änderungen Aufgaben:
    //    Task neueAufgabe = new Task();
    //    neueAufgabe = lastEdited.myTask;
    //    neueAufgabe.infoText = TaskEditor.FindInChildren("TaskInput").GetComponent<TMP_InputField>().text;
    //    neueAufgabe.title = TaskEditor.FindInChildren("HeadlineInput").GetComponent<TMP_InputField>().text;


    //    neuerTag.tasks.Remove(lastEdited.myTask);
    //    data.allDays.Remove(lastEdited.myDay);

    //    neuerTag.tasks.Add(neueAufgabe);
    //    data.allDays.Add(neuerTag);


    //    data.allDays.Sort((a, b) => a.date.CompareTo(b.date));

    //    PinnwandDataEditor.SavePinnwandData(data);
    //    UpdateCalendar();
    //}

    public GameObject lastEditedTask;

    //void SaveEditedTask()
    //{
    //    Day chosenDay = lastEditedTask.FindParentWithName("DayPanel").GetComponent<DayPanel>().myDay;

    //    data.allDays.Remove(chosenDay);

    //    chosenDay.tasks.Add(new Task(TaskEditor.FindInChildren("HeadlineInput").GetComponent<TMP_InputField>().text, TaskEditor.FindInChildren("TaskInput").GetComponent<TMP_InputField>().text));

    //    //neu:
    //    chosenDay.tasks.Remove(lastEditedTask.GetComponent<TaskPanel>().myTask);

    //    data.allDays.Add(chosenDay);

    //    data.allDays.Sort((a, b) => a.date.CompareTo(b.date));
        

    //    PinnwandDataEditor.SavePinnwandData(data);
    //    UpdateCalendar();
    //}

    void SaveeEditedTask()
    {
        if (lastEditedTask != null)
        {

            Day chosenDay = lastEditedTask.FindParentWithName("DayPanel").GetComponent<DayPanel>().myDay;

            int dayInd = data.allDays.IndexOf(chosenDay);
            int taskInd = data.allDays[dayInd].tasks.IndexOf(lastEditedTask.GetComponent<TaskPanel>().myTask);
            data.allDays[dayInd].tasks[taskInd].title = TaskEditor.FindInChildren("HeadlineInput").GetComponent<InputField>().text;
            data.allDays[dayInd].tasks[taskInd].infoText = TaskEditor.FindInChildren("TaskInput").GetComponent<InputField>().text;


            PinnwandDataEditor.SavePinnwandData(data);
            UpdateCalendar();
        }
    }

    public void AddTask()
    {
        Day chosenDay = EventSystem.current.currentSelectedGameObject.FindParentWithName("DayPanel").GetComponent<DayPanel>().myDay;

        data.allDays.Remove(chosenDay);

        Task tt = new Task();
        tt.fireTime = chosenDay.date.Date.Add(DateTime.Now.TimeOfDay).AddHours(1);

        chosenDay.tasks.Add(tt);

        data.allDays.Add(chosenDay);

        data.allDays.Sort((a, b) => a.date.CompareTo(b.date));

        PinnwandDataEditor.SavePinnwandData(data);
        UpdateCalendar();
    }

    public void DeleteEditedTask()
    {
        Day chosenDay = lastEditedTask.FindParentWithName("DayPanel").GetComponent<DayPanel>().myDay;

        int dayInd = data.allDays.IndexOf(chosenDay);
        int taskInd = data.allDays[dayInd].tasks.IndexOf(lastEditedTask.GetComponent<TaskPanel>().myTask);

        data.allDays[dayInd].tasks[taskInd].notificationActive = false;
        data.allDays[dayInd].tasks[taskInd].AddNotification();

        data.deletedTasks.Add(data.allDays[dayInd].tasks[taskInd]);
        data.allDays[dayInd].tasks.RemoveAt(taskInd);

        PinnwandDataEditor.SavePinnwandData(data);
        UpdateCalendar();
        lastEditedTask = null;
    }

    public void DeleteDay()
    {
        GameObject DayPan = EventSystem.current.currentSelectedGameObject;
        Day daytoDel = DayPan.transform.parent.GetComponent<DayPanel>().myDay;

        data.deletedDays.Add(daytoDel);
        data.allDays.Remove(daytoDel);

        foreach(Task t in daytoDel.tasks)
        {
            t.notificationActive = false;
            t.AddNotification();
        }

        PinnwandDataEditor.SavePinnwandData(data);
        UpdateCalendar();
    }

    public void ChangePriorityOfTask(bool toHigher)
    {
        GameObject taskOb = EventSystem.current.currentSelectedGameObject.transform.parent.gameObject;
        Task t = taskOb.GetComponent<TaskPanel>().myTask;
        Day d = taskOb.FindParentWithName("DayPanel").GetComponent<DayPanel>().myDay;

        int dayIndex = data.allDays.IndexOf(d);
        int oldIndex = data.allDays[dayIndex].tasks.IndexOf(t);
        int indexChange;

        if (toHigher)
        {
            indexChange = 1;
        }
        else { indexChange = -1; }

        int newIndex = oldIndex + indexChange;

        if (newIndex >= 0 && newIndex < data.allDays[dayIndex].tasks.Count)
        {

            data.allDays[dayIndex].tasks.Remove(t);
            data.allDays[dayIndex].tasks.Insert(newIndex, t);
        }
        else
        {
            Debug.LogWarning("Dont do that");
        }

        PinnwandDataEditor.SavePinnwandData(data);
        UpdateCalendar();
    }

    public void SetHighestPriority(GameObject that)
    {
        int pr = that.transform.parent.childCount - 1 - 1;
        that.transform.SetSiblingIndex(pr);
    }

    public void ToggleTaskDone(bool done)
    {
        if (EventSystem.current.currentSelectedGameObject != null)
        {
            GameObject taskOb = EventSystem.current.currentSelectedGameObject.transform.parent.gameObject;

            if (taskOb.GetComponent<TaskPanel>() != null)
            {
                Debug.Log(taskOb.name);
                Task t = taskOb.GetComponent<TaskPanel>().myTask;
                Day d = taskOb.FindParentWithName("DayPanel").GetComponent<DayPanel>().myDay;
                Debug.Log(d.date + d.tasks[0].infoText);

                int dayIndex = data.allDays.IndexOf(d);
                Debug.Log(dayIndex);
                if (dayIndex >= 0)
                {
                    int taskIndex = data.allDays[dayIndex].tasks.IndexOf(t);

                    data.allDays[dayIndex].tasks[taskIndex].done = done;

                    if (done)
                    {
                    }
                    else
                    {

                    }

                    PinnwandDataEditor.SavePinnwandData(data);
                    UpdateCalendar();
                }
            }
            
            
        }
    }

    //public void NotificationTest()
    //{

    //    var c = new AndroidNotificationChannel()
    //    {
    //        Id = "channel_id",
    //        Name = "Default Channel",
    //        Importance = Importance.High,
    //        Description = "Generic notifications",
    //    };
    //    AndroidNotificationCenter.RegisterNotificationChannel(c);


    //    var notification = new AndroidNotification();
    //    notification.Title = "SomeTitle";
    //    notification.Text = "SomeText";
    //    notification.FireTime = System.DateTime.Now.AddSeconds(3);

    //    AndroidNotificationCenter.SendNotification(notification, "channel_id");

    //}

    public void NotifT()
    {
        Task t = new Task();

        t.fireTime = System.DateTime.Now.AddSeconds(5);

        t.AddNotification();
    }

    public void ToggleNotifEditor(bool active)
    {

        NotifEditor.SetActive(active);

        if (active)
        {
            UpdateTaskEditor();
        }
        else
        {
            //SaveeEditedTask();
        }
    }

    public void EditNotificationDate(string date)
    {
        DateTime chosen = Convert.ToDateTime(date);

        Day chosenDay = lastEditedTask.FindParentWithName("DayPanel").GetComponent<DayPanel>().myDay;

        int dayInd = data.allDays.IndexOf(chosenDay);
        int taskInd = data.allDays[dayInd].tasks.IndexOf(lastEditedTask.GetComponent<TaskPanel>().myTask);

        TimeSpan zeit = data.allDays[dayInd].tasks[taskInd].fireTime.TimeOfDay;
        data.allDays[dayInd].tasks[taskInd].fireTime = chosen.Add(zeit);

        data.allDays[dayInd].tasks[taskInd].AddNotification();

        PinnwandDataEditor.SavePinnwandData(data);

        notifDateString.text = "Tag: " + chosen.ToLongDateString();

        UpdateTaskEditor();
    }

    public void EditNotificationTime(string time)
    {
        TimeSpan chosen = Convert.ToDateTime(time).TimeOfDay;

        Day chosenDay = lastEditedTask.FindParentWithName("DayPanel").GetComponent<DayPanel>().myDay;

        int dayInd = data.allDays.IndexOf(chosenDay);
        int taskInd = data.allDays[dayInd].tasks.IndexOf(lastEditedTask.GetComponent<TaskPanel>().myTask);

        data.allDays[dayInd].tasks[taskInd].fireTime = data.allDays[dayInd].tasks[taskInd].fireTime.Date.Add(chosen);

        data.allDays[dayInd].tasks[taskInd].AddNotification();

        PinnwandDataEditor.SavePinnwandData(data);

        notifTimeString.text = "Uhrzeit: " + chosen.ToString();

        UpdateTaskEditor();
    }

    public void ToggleNotificationActive(bool active)
    {

        Day chosenDay = lastEditedTask.FindParentWithName("DayPanel").GetComponent<DayPanel>().myDay;

        int dayInd = data.allDays.IndexOf(chosenDay);
        int taskInd = data.allDays[dayInd].tasks.IndexOf(lastEditedTask.GetComponent<TaskPanel>().myTask);

        data.allDays[dayInd].tasks[taskInd].notificationActive = active;

        PinnwandDataEditor.SavePinnwandData(data);
        UpdateTaskEditor();

        data.allDays[dayInd].tasks[taskInd].AddNotification();

        if (active)
        {
        }
        else
        {

        }
    }

}

 
public static class Helper
{
    public static GameObject FindInChildren(this GameObject go, string name)
    {
        GameObject ret = (from x in go.GetComponentsInChildren<Transform>()
                          where x.gameObject.name == name
                          select x.gameObject).First();
        if (ret == null)
        {
            Debug.LogWarning("Not found");
        }
        return ret;
    }

    public static GameObject FindParentWithName(this GameObject childObject, string name)
    {
        Transform t = childObject.transform;
        while (t.parent != null)
        {
            if (t.parent.name == name)
            {
                return t.parent.gameObject;
            }
            t = t.parent.transform;
        }
        return null; // Could not find a parent with given tag.
    }

    public static void AddNotification(this Task task)
    {
        #region channel
        //nicht id ändern wenn schon in benutzung app:

        AndroidNotificationChannel c = new AndroidNotificationChannel()
        {
            Id = "channel_id",
            Name = "Default Channel",
            Importance = Importance.High,
            Description = "Generic notifications",
        };
        AndroidNotificationCenter.RegisterNotificationChannel(c);

        #endregion

        #region notif
        var notification = new AndroidNotification();
        notification.Title = task.title;
        notification.Text = task.infoText;
        notification.FireTime = task.fireTime;

        string debug = "";

        if (task.notificationActive)
        {
            if (task.identifier == -7)
            {
                //senden
                task.identifier = AndroidNotificationCenter.SendNotification(notification, c.Id);
                debug += "Notiz wurde erstellt: ";
                var x = AndroidNotificationCenter.SendNotification(notification, c.Id);
                Debug.Log(x);
            }
            else if (AndroidNotificationCenter.CheckScheduledNotificationStatus(task.identifier) == NotificationStatus.Scheduled)
            {
                //AndroidNotificationCenter.UpdateScheduledNotification(task.identifier, notification, c.Id);

                debug += "Notiz wurde geupdated: ";

                AndroidNotificationCenter.CancelNotification(task.identifier);
                task.identifier = AndroidNotificationCenter.SendNotification(notification, c.Id);

            }

            debug += "Notiz '" + notification.Title + "' : '" + notification.Text + "', Benachrichtigung am " + notification.FireTime.ToString("MM/dd/yyyy HH:mm:ss");

            Debug.Log(debug + task.identifier + AndroidNotificationCenter.CheckScheduledNotificationStatus(task.identifier).ToString());
        }
        else
        {
            if (task.identifier == -7)
            {
                debug += "Benachrichtigung wurde gar nicht erst erstellt: ";
            }
            //else if (AndroidNotificationCenter.CheckScheduledNotificationStatus(task.identifier) == NotificationStatus.Scheduled)
            else
            {
                AndroidNotificationCenter.CancelNotification(task.identifier);
                debug += "Benachrichtigung wurde gelöscht: ";
                task.identifier = -7;
            }

            debug += "Notiz '" + notification.Title + "' : '" + notification.Text + "', Benachrichtigung am " + notification.FireTime.ToString("MM/dd/yyyy HH:mm:ss");

            Debug.Log(debug);
        }
        

        #endregion
    }

}
