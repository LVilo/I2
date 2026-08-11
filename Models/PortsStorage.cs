using System.IO;
using System.Text.Json;
using ViewModels;

namespace Models
{
    public class PortsStorage
    {
        public static void Save()
        {
            var data = new SavePortsStateModel
            {
                SG = DevicesViewModel.SG,
                PW = DevicesViewModel.PW,
                Fan = DevicesViewModel.Fan,
            };

            var json = JsonSerializer.Serialize(data, new JsonSerializerOptions
            {   
                WriteIndented = true
            });
            File.WriteAllText("Ports.json", json);
        }

        public static void Load()
        {
            if (!File.Exists("Ports.json"))
            {
                return;
            }
            var json = File.ReadAllText("Ports.json");
            var data = JsonSerializer.Deserialize<SavePortsStateModel>(json);

            if (data == null) return;

            DevicesViewModel.SG = data.SG ?? new();
            DevicesViewModel.PW = data.PW ?? new();
            DevicesViewModel.Fan = data.Fan ?? new();

        }
    }
}