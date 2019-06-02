using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Pinnwand
{
    public static class PinnwandDataEditor
    {

        public static string savePath = "D:/Benutzer/li/Dokumente/Pinnwand/Assets/TestData/current.pw";

        public static PinnwandData LoadPinnwandData()
        {
            savePath = Path.Combine(Application.persistentDataPath , "current.pw");

            PinnwandData ret = new PinnwandData();
            
            Debug.Log(savePath);

            if (File.Exists(savePath))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream file = File.Open(savePath, FileMode.Open);
                ret = (PinnwandData)bf.Deserialize(file);
                file.Close();

                return ret;
            }
            else
            {
                Debug.LogWarning("Couldn't find PinnwandData on Disk");
                Debug.LogWarning("alldays length is " + ret.allDays.Count);
                SavePinnwandData(ret);
                return ret;
            }

        }

        public static void SavePinnwandData(PinnwandData pinnwandData)
        {

            savePath = Path.Combine(Application.persistentDataPath, "current.pw");

            //if (File.Exists(savePath))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream file = File.Create(savePath);
                bf.Serialize(file, pinnwandData);
                file.Close();
            }

        }
    }


}
