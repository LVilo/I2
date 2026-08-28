using LSI_CS_Controls.Production;
using System.IO;
using System.Text.Json;
using ViewModels;
using ViewModels.DevicesViewModels;

namespace Models
{
    public class SavePortsStateModel
    {
        public string? PortSG { get; set; }
        public string? PortPW1 { get; set; }
        public string? PortPW2 { get; set; }
        public string? PortFan { get; set; }
    }

    public class PortsStorage
    {
        private static string Path = $"C:\\Users\\{Environment.UserName}\\AppData\\Roaming\\{nameof(I2_TIK)}\\Ports.json";
        public static void Save()
        {
            if (!Directory.Exists(Path))
            {
                Directory.CreateDirectory($"C:\\Users\\{Environment.UserName}\\AppData\\Roaming\\{nameof(I2_TIK)}");
            }
            var data = new SavePortsStateModel
            {
                PortSG = DevicesViewModel.SG.PortItem,
                PortPW1 = DevicesViewModel.PW1.PortItem,
                PortPW2 = DevicesViewModel.PW2.PortItem,
                PortFan = DevicesViewModel.Fan.PortItem,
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
            var data = JsonSerializer.Deserialize<SavePortsStateModel>(json);

            if (data == null) return;

            DevicesViewModel.SG.PortItem = data.PortSG;
            DevicesViewModel.PW1.PortItem = data.PortPW1;
            DevicesViewModel.PW2.PortItem = data.PortPW2;
            DevicesViewModel.Fan.PortItem = data.PortFan;

        }
    }
}