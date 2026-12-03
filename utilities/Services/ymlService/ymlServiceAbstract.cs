using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using dirServ = giffy.utilities.Services.directoryService.directoryService;
using fileServ = giffy.utilities.Services.fileService.fileService;

namespace giffy.utilities.Services.ymlService
{
    /// <summary>
    /// Сервис для взаимодействия с файлами типа .yaml/
    /// </summary>
    public abstract class ymlServiceAbstract : IYmlService
    {
        private dirServ dirService;
        private fileServ fileService;
        private string FileName = "settings.yaml";
        private string fulllPathFile;
        private readonly e_settings defaultSettings = new e_settings()
        {
            volume = 100,
            isStartWithSystem = false
        };

        public ymlServiceAbstract(dirServ dirService, fileServ fileService)
        {
            this.dirService = dirService;
            this.fileService = fileService;
            string projectDir = dirService.getProjectDirectory();
            fulllPathFile = Path.Combine(projectDir, FileName);
        }

        /// <summary>
        /// Проверяем существует ли файл
        /// </summary>
        /// <returns></returns>
        public bool checkIfFileExists()
        {
            return fileService.isFileExist(fulllPathFile);
        }

        /// <summary>
        /// Создаем файл
        /// </summary>
        public void createFile()
        {
            fileService.createFile(fulllPathFile);
        }

        /// <summary>
        /// Устанавливаем в файл стандартные данные
        /// </summary>
        public void setDefaultDataFile()
        {
            e_settings settings = defaultSettings;
            setSettings(settings);
        }

        /// <summary>
        /// Создаем файл и вставляем в него стандартные данные
        /// </summary>
        public void createIfNotExist()
        {
            if (checkIfFileExists() == false)
            {
                createFile();
                setDefaultDataFile();
            }
        }

        /// <summary>
        /// Получаем данные из файла. В данном случае настройки из файла настроек.
        /// </summary>
        /// <returns></returns>
        public e_settings getSettings()
        {
            e_settings result = new e_settings();

            string yamlString = fileService.readAllFileText(fulllPathFile);
            IDeserializer deserializer = new DeserializerBuilder().Build();
            result = deserializer.Deserialize<e_settings>(yamlString);

            return result;
        }

        /// <summary>
        /// Изменяем данные из файла. В данном случае настройки из файла настроек.
        /// </summary>
        /// <returns></returns>
        public void setSettings(e_settings newSettings)
        {
            ISerializer serializer = new SerializerBuilder().Build();
            string yamlText = serializer.Serialize(newSettings);

            fileService.writeFileText(fulllPathFile, yamlText);
        }
    }
}
