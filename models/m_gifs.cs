using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.models
{
    public class m_gifs
    {
        private List<e_gif> gifs;


        public m_gifs()
        {
            initializeData();
        }

        private void initializeData()
        {
            gifs = new List<e_gif>()
            {
                new e_gif() {id=0, path="E:\\бебра 2\\giffy\\utilities\\data\\images\\c632c49a-c474-4e11-99c2-84c1260c60f8.png", bind="F10", name="MLGWTFFFF", createDate=DateTime.Now},
                new e_gif() {id=1, path="E:\\бебра 2\\giffy\\utilities\\data\\images\\c632c49a-c474-4e11-99c2-84c1260c60f8.png", bind="F11", name="quickscope когда жесткий момент", createDate=DateTime.Now},
                new e_gif() {id=2, path="E:\\бебра 2\\giffy\\utilities\\data\\images\\c632c49a-c474-4e11-99c2-84c1260c60f8.png", bind="F12", name="silly глупый кот смотрит", createDate=DateTime.Now},
            };
        }

        public List<e_gif> getGifs()
        {
            return gifs;
        }
    }
}
