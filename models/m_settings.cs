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

        /// <summary>
        /// Метод инициализации данных.
        /// Получение настроек из файла настроек
        /// </summary>
        private void initializeData()
        {
            settings = serviceLocator.instance.yamlService.getSettings();
        }

        /// <summary>
        /// Метод получения данных настроек
        /// </summary>
        /// <returns>Данные настроек</returns>
        public e_settings getSettings() => settings;

        /// <summary>
        /// Метод изменения настроек.
        /// Происходит проверка на изменение параметра isStartWithSystem и соответствующие действия при изменении(включение или отключение автозагрузки).
        /// А Также запись новых настроек
        /// </summary>
        /// <param name="newSettings"></param>
        public void changeSettings(e_settings newSettings)
        {
            if (newSettings.isStartWithSystem != settings.isStartWithSystem)
            {
                if (newSettings.isStartWithSystem)
                {
                    turnOnStartWithSystem();
                }
                else
                {
                    turnOffStartWithSystem();
                }
            }
            settings = newSettings;
            serviceLocator.instance.yamlService.setSettings(newSettings);
        }

        /// <summary>
        /// Метод запуска приложения с системой. Добавление приложения в автозагрузку
        /// </summary>
        private void turnOnStartWithSystem()
        {
            serviceLocator.instance.startUpService.addToStartup();
        }


        /// <summary>
        /// Метод убирания запуска приложения с системой. Убирает приложение из автозагрузки
        /// </summary>
        private void turnOffStartWithSystem()
        {
            serviceLocator.instance.startUpService.removeFromStartup();
        }
    }
}
