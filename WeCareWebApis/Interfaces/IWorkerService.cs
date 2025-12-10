using WeCare.CoreLib.Models;

namespace WeCareWebApis.Interfaces
{
    public interface IWorkerService
    {
        Worker CreateWorker(Worker worker);
        void DeleteWorkerById(int id);
        Worker EditWorker(Worker worker);
        List<Worker> GetAllWorkers();
        Worker? GetWorkerById(int id);
        bool WorkerExists(int id);
    }
}
