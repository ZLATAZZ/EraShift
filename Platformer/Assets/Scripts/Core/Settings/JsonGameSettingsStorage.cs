using System;
using System.IO;
using UnityEngine;

namespace VVK.Core.Settings
{
    public sealed class JsonGameSettingsStorage : IGameSettingsStorage
    {
        private const string FileName = "game_settings.json";

        private readonly string _filePath;

        public JsonGameSettingsStorage()
        {
            _filePath = Path.Combine(Application.persistentDataPath, FileName);
        }

        public GameSettingsData Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    return CreateDefault();
                }

                string json = File.ReadAllText(_filePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    return CreateDefault();
                }

                GameSettingsData data = JsonUtility.FromJson<GameSettingsData>(json);
                return data ?? CreateDefault();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Failed to load game settings. Default settings will be used. {exception.Message}");
                return CreateDefault();
            }
        }

        public void Save(GameSettingsData data)
        {
            if (data == null)
            {
                data = CreateDefault();
            }

            try
            {
                string directory = Path.GetDirectoryName(_filePath);

                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Failed to save game settings. {exception.Message}");
            }
        }

        public void Delete()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    File.Delete(_filePath);
                }
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Failed to delete game settings. {exception.Message}");
            }
        }

        private static GameSettingsData CreateDefault()
        {
            return new GameSettingsData();
        }
    }
}