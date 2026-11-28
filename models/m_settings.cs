using giffy.utilities.entities;
using giffy.utilities.Services.serviceLocator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.models
{
    public class m_settings
    {
        private e_settings settings;

        public m_settings()
        {
            initializeData();
        }

        private void initializeData()
        {
            settings = serviceLocator.instance.yamlService.getSettings();
        }

        public e_settings getSettings() => settings;

        public void changeSettings(e_settings newSettings)
        {
            settings = newSettings;
            serviceLocator.instance.yamlService.setSettings(newSettings);
        }
    }
}
