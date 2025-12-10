using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeCare.CoreLib.Models;

namespace WeCareMauiApp.Intefaces
{
    public interface IWorkerService
    {
        //This is for the selection page
        Task<List<Worker>> GetAllWorkersAsync();
     
        // Get specific worker by ID for detailed data fetching and caching
        Task<Worker?> GetWorkerByIdAsync(int workerId);

        // Update worker profile (includes image data)
        Task<Worker?> UpdateWorkerAsync(Worker worker);

        // TODO: Code for other functionality (Specify in comments)
    }
}
