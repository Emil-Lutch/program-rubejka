using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace rubejka_proga
{
    internal class DataStorage
    {
        private static readonly string FilePath =
           Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "trains.json");

        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore,
            MissingMemberHandling = MissingMemberHandling.Ignore
        };
        public static string GetFilePath()
        {
            return FilePath;
        }
        public static List<Train> Load()
        {
            try
            {
                if (!File.Exists(FilePath))
                    return new List<Train>();

                var json = File.ReadAllText(FilePath);
                if (string.IsNullOrWhiteSpace(json))
                    return new List<Train>();

                var trains = JsonConvert.DeserializeObject<List<Train>>(json, Settings);
                return trains ?? new List<Train>();
            }
            catch (System.Exception ex)
            {
                throw new System.IO.IOException(
                    "Не удалось загрузить данные из файла:\n" + FilePath + "\n\n" + ex.Message, ex);
            }
        }
        public static void Save(List<Train> trains)
        {
            try
            {
                var json = JsonConvert.SerializeObject(trains ?? new List<Train>(), Settings);
                File.WriteAllText(FilePath, json);
            }
            catch (System.Exception ex)
            {
                throw new System.IO.IOException(
                    "Не удалось сохранить данные в файл:\n" + FilePath + "\n\n" + ex.Message, ex);
            }
        }
    }
}


