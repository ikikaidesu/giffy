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
        public bool checkIfFileExists()
        {
            return fileService.isFileExist(fulllPathFile);
        }
        public void createFile()
        {
            fileService.createFile(fulllPathFile);
        }

        public void setDefaultDataFile()
        {
            e_settings settings = defaultSettings;
            setSettings(settings);
        }

        public void createIfNotExist()
        {
            if (checkIfFileExists() == false)
            {
                createFile();
                setDefaultDataFile();
            }
        }
        public e_settings getSettings()
        {
            e_settings result = new e_settings();

            string yamlString = fileService.readAllFileText(fulllPathFile);
            IDeserializer deserializer = new DeserializerBuilder().Build();
            result = deserializer.Deserialize<e_settings>(yamlString);

            return result;
        }

        public void setSettings(e_settings newSettings)
        {
            ISerializer serializer = new SerializerBuilder().Build();
            string yamlText = serializer.Serialize(newSettings);

            fileService.writeFileText(fulllPathFile, yamlText);
        }
    }
}
