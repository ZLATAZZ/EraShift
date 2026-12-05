using System;
using System.IO;
using UnityEngine;

namespace VVK.Core.Progress
{
    public sealed class JsonGameProgressStorage : IGameProgressStorage
    {
        private const string FileName = "game_progress.json";

        private readonly string _filePath;

        public JsonGameProgressStorage()
        {
            _filePath = Path.Combine(Application.persistentDataPath, FileName);
        }

        public GameProgressData Load()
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

                GameProgressData data = JsonUtility.FromJson<GameProgressData>(json);
                return data ?? CreateDefault();
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"Failed to load game progress. Default progress will be used. {exception.Message}");
                return CreateDefault();
            }
        }

        public void Save(GameProgressData data)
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
                Debug.LogWarning($"Failed to save game progress. {exception.Message}");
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
                Debug.LogWarning($"Failed to delete game progress. {exception.Message}");
            }
        }

        private static GameProgressData CreateDefault()
        {
            return new GameProgressData
            {
                HighestUnlockedLevelIndex = 0
            };
        }
    }
}