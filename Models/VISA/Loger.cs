using Serilog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSI_CS_Controls.Production
{
    public class Loger
    {
        private static readonly Lazy<Loger> _instance = new Lazy<Loger>(() => new Loger());

        public static Loger Instance => _instance.Value;

        public bool flag = true;

        public Loger()
        {
            Log.Logger = new LoggerConfiguration().MinimumLevel.Debug()
               .WriteTo.File($"Log\\log-{DateTime.Now:dd.MM.yyyy}.txt", //настройка названия файла
               outputTemplate: "{Timestamp:dd.MM.yyyy HH:mm:ss} [{Level:u3}] {Message:lj}{NewLine}{Exception}") // настройка записи в файл
               .CreateLogger();
        }
        public void Write(string msg)
        {
            if (flag is true)
            {
                Log.Information(Environment.UserName + " " + msg);
                Debug.WriteLine(msg);
            }
        }
    }
}
