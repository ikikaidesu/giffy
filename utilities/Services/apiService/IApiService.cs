using giffy.utilities.entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace giffy.utilities.Services.apiService
{
    public interface IApiService
    {
        void getApiKey();
        Task<List<e_gif>> getPopularGifsAsync();
        Task<List<e_gif>> getGifsBySearchAsync(string search);
        bool checkIfReturnedDataCorrect(object data);
    }
}
