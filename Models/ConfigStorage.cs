using I2_TIK.ViewModels;
using Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ViewModels;

namespace I2_TIK.Models
{
    public class SaveConfig
    {
        public double? Vpp_0 { get; set; }
        public double? PW1_V0 { get; set; }
        public double? PW2_V0 { get; set; }
        public int? Delay { get; set; }
    }

    public class ConfigStorage
    {
        private static string Path = $"C:\\Users\\{Environment.UserName}\\AppData\\Roaming\\{nameof(I2_TIK)}\\Config.json";
        public static void Save()
        {
            if (!Directory.Exists(Path))
            {
                Directory.CreateDirectory($"C:\\Users\\{Environment.UserName}\\AppData\\Roaming\\{nameof(I2_TIK)}");
            }
            var data = new SaveConfig
            {
                Vpp_0 = LiveChartViewModel.V_0,
                Delay = LiveChartViewModel.Delay,
            };

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            });
            File.WriteAllText(Path, json);
        }

        public static void Load()
        {
            if (!File.Exists(Path))
            {
                return;
            }
            var json = File.ReadAllText(Path);
            var data = JsonSerializer.Deserialize<SaveConfig>(json);

            if (data == null) return;
            LiveChartViewModel.V_0 = data.Vpp_0 ?? LiveChartViewModel.V_0;
            LiveChartViewModel.Delay = data.Delay ?? LiveChartViewModel.Delay;

        }
    }
}
