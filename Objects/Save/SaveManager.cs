using GuessWordMG.Engine.Helpers;
using GuessWordMG.Objects.Data;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace GuessWordMG.Objects.Save
{
    public class SaveManager
    {
        public static SaveManager Instance { get; private set; } = new SaveManager();

        private string _appDataDir;
        private string _savePath;
        private string _userDataPath;

        private SaveManager()
        {
            var helper = new FileHelper();
            _appDataDir = helper.AppDataFolder;
            _savePath = Path.Combine(helper.AppDataFolder, "save");
            _userDataPath = Path.Combine(helper.AppDataFolder, "userdata");

            var dirInfo = new DirectoryInfo(_appDataDir);
            if (!dirInfo.Exists)
            {
                dirInfo.Create();
            }
        }

        public bool TrySetSaveData(SaveData saveData)
        {
            return TryWriteData<SaveData>(_savePath, saveData);
        }
        public bool TryGetSaveData(out SaveData save)
        {
            save = new SaveData();
            try
            {
                return TryReadData<SaveData>(_savePath, out save);
            }
            catch (Exception ex)
            {
                //errorMsg = "Can't load save file. Error: " + ex.Message;
                return false;
            }
        }
        public void DeleteSave()
        {
            var fileInfo = new FileInfo(_savePath);
            if (fileInfo.Exists)
            {
                fileInfo.Delete();
            }
        }
        public SaveData NewSave()
        {
            var rnd = new RandomNumberGenerator();
            var save = new SaveData();
            save.Seed = rnd.NextRandom();

            return save;
        }

        public bool TrySetUserData(UserData userData)
        {
            return TryWriteData<UserData>(_userDataPath, userData);
        }
        public bool TryGetUserData(out UserData userData)
        {
            userData = new UserData();
            try
            {
                return TryReadData<UserData>(_userDataPath, out userData);
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public UserData GetUserData()
        {
            UserData userData = new UserData()
            {
                CultureName = Resources.Resources.Culture.Name,
                Record = 0
            };
            if (TryGetUserData(out var loadedData))
            {
                userData = loadedData;
            }
            return userData;
        }

        public bool TryWriteData<T>(string path, T data)
        {
            try
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));

                using (FileStream fs = new FileStream(path, FileMode.OpenOrCreate))
                {
                    xmlSerializer.Serialize(fs, data);
                }
                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        public bool TryReadData<T>(string path, out T data) where T : class
        {
            data = default;

            var fileInfo = new FileInfo(path);
            if (fileInfo.Exists)
            {
                XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));

                using (FileStream fs = new FileStream(path, FileMode.Open))
                {
                    data = xmlSerializer.Deserialize(fs) as T;
                }
                return data != null;
            }
            return false;
        }
    }
}
