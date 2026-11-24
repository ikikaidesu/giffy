using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.localDbService
{
    public interface IDbDataService
    {
        List<e_IDbEntity> GetAllData();
        e_IDbEntity getDataById(int id);
        void AddData(e_IDbEntity data);
        void DeleteDataById(int id);
        void UpdateData(e_IDbEntity newData);
    }
}
