using System;
using System.IO;
using Save.Model;
using UnityEngine;

namespace Save.Controller
{
    public class SaveSystem : MonoBehaviour
    {
        public static SaveSystem Instance { get; private set; }
        private readonly string jsonFileName = "SaveData.json";
        private string jsonFilePath;
        [HideInInspector] public SaveData SaveData;

        private void Awake()
        {
            Instance = this;
            jsonFilePath = Application.persistentDataPath + "/" + jsonFileName;
            if(!File.Exists(jsonFilePath))
                ClassToJson();
            
            JsonToClass(jsonFilePath);
        }

        private void ClassToJson()
        {
            string json = JsonUtility.ToJson(SaveData);
            StreamWriter streamWriter = new(jsonFilePath, false);
            streamWriter.WriteLine(json);
            streamWriter.Close();
        }

        private void JsonToClass(string path)
        {
            StreamReader streamReader = new(path);
            string json = streamReader.ReadToEnd();
            streamReader.Close();
            SaveData = JsonUtility.FromJson<SaveData>(json);
        }

        private void OnDestroy()
        {
            ClassToJson();
        }

        public void SetInt(string parameter, int data)
        {
            if(parameter == "Stage")
                SaveData.Stage = data;
        }

        public int GetInt(string parameter)
        {
            if(parameter == "Stage")
                return SaveData.Stage;
            return -1;
        }

        public void SetFloat(string parameter, float data)
        {
            if(parameter == "Master")
                SaveData.Master = data;
            else if(parameter == "SE")
                SaveData.SE = data;
            else if(parameter == "BGM")
                SaveData.BGM = data;
        }

        public float GetFloat(string parameter)
        {
            if(parameter == "Master")
                return SaveData.Master;
            else if(parameter == "SE")
                return SaveData.SE;
            else if(parameter == "BGM")
                return SaveData.BGM;
            return -1f;
        }

        public void SetString(string parameter, string data)
        {
            if(parameter == "Localize")
                SaveData.Localize = data;
            else if(parameter == "IsCleared")
                SaveData.IsCleared = data;
            else if(parameter == "IsUnlocking")
                SaveData.IsUnlocking = data;
        }

        public string GetString(string parameter)
        {
            if(parameter == "Localize")
                return SaveData.Localize;
            else if(parameter == "IsCleared")
                return SaveData.IsCleared;
            else if(parameter == "IsUnlocking")
                return SaveData.IsUnlocking;
            return " ";
        }
    }
}