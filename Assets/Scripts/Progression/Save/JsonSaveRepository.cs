using System;
using System.IO;
using Cysharp.Threading.Tasks;
using Shared.Core.Services;
using UnityEngine;

namespace Infrastructure.Persistence
{
    public sealed class JsonSaveRepository : ISaveRepository
    {
        private const string SAVE_FILE_NAME = "space_shooter_save.json";
        private readonly string _savePath;
        private readonly object _writeLock = new();

        public JsonSaveRepository()
            : this(Path.Combine(Application.persistentDataPath, SAVE_FILE_NAME))
        {
        }

        public JsonSaveRepository(string savePath)
        {
            if (string.IsNullOrWhiteSpace(savePath))
            {
                Debug.LogError("Save path must not be empty.");
                return;
            }

            _savePath = savePath;
        }

        public string SavePath => _savePath;

        public bool Exists()
        {
            return File.Exists(_savePath);
        }

        public async UniTask<TSaveData> LoadAsync<TSaveData>() where TSaveData : class
        {
            string json = await UniTask.RunOnThreadPool(() => File.ReadAllText(_savePath));
            if (string.IsNullOrWhiteSpace(json))
            {
                Debug.LogWarning($"Save file is empty: '{_savePath}'.");
                return null;
            }

            TSaveData data = JsonUtility.FromJson<TSaveData>(json);
            if (data == null)
            {
                Debug.LogWarning($"Save file could not be deserialized as '{typeof(TSaveData).FullName}'.");
                return null;
            }

            return data;
        }

        public async UniTask SaveAsync<TSaveData>(TSaveData data) where TSaveData : class
        {
            if (data == null)
            {
                Debug.LogError("Cannot save null data.");
                return;
            }

            string json = JsonUtility.ToJson(data, true);
            if (string.IsNullOrWhiteSpace(json))
            {
                Debug.LogError($"Save data could not be serialized as '{typeof(TSaveData).FullName}'.");
                return;
            }

            await UniTask.RunOnThreadPool(() => WriteAtomic(json));
        }

        public async UniTask DeleteAsync()
        {
            await UniTask.RunOnThreadPool(() =>
            {
                if (File.Exists(_savePath))
                    File.Delete(_savePath);
            });
        }

        public async UniTask MoveCorruptedAsync()
        {
            await UniTask.RunOnThreadPool(() =>
            {
                if (!File.Exists(_savePath))
                    return;

                string corruptedPath = GetCorruptedPath();
                File.Move(_savePath, corruptedPath);
            });
        }

        private void WriteAtomic(string json)
        {
            lock (_writeLock)
            {
                string directory = Path.GetDirectoryName(_savePath);
                if (!string.IsNullOrEmpty(directory))
                    Directory.CreateDirectory(directory);

                string tempPath = _savePath + ".tmp";
                File.WriteAllText(tempPath, json);

                if (!File.Exists(_savePath))
                {
                    File.Move(tempPath, _savePath);
                    return;
                }

                File.Copy(tempPath, _savePath, true);
                File.Delete(tempPath);
            }
        }

        private string GetCorruptedPath()
        {
            string corruptedPath = _savePath + ".corrupted";
            if (!File.Exists(corruptedPath))
                return corruptedPath;

            string timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
            return $"{_savePath}.{timestamp}.corrupted";
        }
    }
}
