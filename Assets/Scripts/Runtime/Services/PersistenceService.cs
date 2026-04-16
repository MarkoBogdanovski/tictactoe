using System.IO;
using UnityEngine;
using XOTicTacToe.Data;

namespace XOTicTacToe.Services
{
    public sealed class PersistenceService
    {
        private const string FileName = "xo_tictactoe_save.json";
        private readonly string filePath;

        public PersistenceService()
        {
            filePath = Path.Combine(Application.persistentDataPath, FileName);
        }

        public PersistentGameData Load()
        {
            if (!File.Exists(filePath))
            {
                return new PersistentGameData();
            }

            try
            {
                return JsonUtility.FromJson<PersistentGameData>(File.ReadAllText(filePath)) ?? new PersistentGameData();
            }
            catch
            {
                return new PersistentGameData();
            }
        }

        public void Save(PersistentGameData data)
        {
            File.WriteAllText(filePath, JsonUtility.ToJson(data, true));
        }
    }
}
