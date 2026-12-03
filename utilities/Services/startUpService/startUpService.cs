using giffy.utilities.Services.serviceLocator;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;

namespace giffy.utilities.Services.startUpService
{
    /// <summary>
    /// Сервис изменения состояния авто-запуска программы
    /// </summary>
    public class startUpService
    {
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AppName = "Giffy";

        /// <summary>
        /// Метод добавления программы в авто-загрузку
        /// </summary>
        public void addToStartup()
        {
            addToRegedit();
            //addToStartUpFolder();
        }

        /// <summary>
        /// Метод удаления программы из авто-загрузки
        /// </summary>
        public void removeFromStartup()
        {
            removeFromRegedit();
        }

        /// <summary>
        /// Метод добавления программы в авто-загрузку через реестр
        /// </summary>
        private void addToRegedit()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true))
            {
                if (key == null)
                {
                    return;
                }
                else
                {
                    string exePath = Process.GetCurrentProcess().MainModule?.FileName;
                    if (!string.IsNullOrEmpty(exePath) && key.GetValue(AppName) == null)
                    {
                        // Кавычки обязательны, если в пути есть пробелы
                        key.SetValue(AppName, $"\"{exePath}\"");
                    }
                }
            }
        }

        /// <summary>
        /// Метод удаления программы из авто-загрузки через реестр
        /// </summary>
        private void removeFromRegedit()
        {
            using (RegistryKey key = Registry.CurrentUser.OpenSubKey(RunKeyPath, writable: true))
            {
                if (key == null)
                {
                    return;
                }
                else
                {
                    key.DeleteValue(AppName, throwOnMissingValue: false);
                }
            }
        }

        //private void addToStartUpFolder()
        //{
        //    string startUpDir = serviceLocator.serviceLocator.instance.directoryService.getStartUpDirectory();
        //    string exePath = Path.GetFileName(Process.GetCurrentProcess().MainModule?.FileName);
        //    string exeName = exePath.Substring(0, exePath.Length - 4);
        //    serviceLocator.serviceLocator.instance.fileService.createShortCut(startUpDir, exeName);
        //}
    }
}
