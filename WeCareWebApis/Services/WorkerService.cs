using WeCare.CoreLib.Models;
using WeCareWebApis.Data;
using WeCareWebApis.Interfaces;

namespace WeCareWebApis.Services
{
    public class WorkerService : IWorkerService
    {
        private readonly WeCareDbContext _context;
        public WorkerService(WeCareDbContext context)
        {
            _context = context;
        }

        public List<Worker> GetAllWorkers()
        {
            return _context.Workers.ToList();
        }

        public Worker? GetWorkerById(int id)
        {
            return _context.Workers.FirstOrDefault(w => w.WorkerId == id);
        }

        public bool WorkerExists(int id)
        {
            return _context.Workers.Any(e => e.WorkerId == id);
        }

        public Worker CreateWorker(Worker worker)
        {

            worker.User = null;

            _context.Workers.Add(worker);
            _context.SaveChanges();

            return GetWorkerById(worker.WorkerId) ?? worker;

        }

        public void DeleteWorkerById(int id)
        {
            Worker? worker = GetWorkerById(id);

            if (worker != null)
            {

                _context.Workers.Remove(worker);
                _context.SaveChanges();
            }
        }

        public Worker EditWorker(Worker worker)
        {

            Worker? existingWorker = GetWorkerById(worker.WorkerId);

            if (existingWorker != null)
            {
                existingWorker.PhoneNumber = worker.PhoneNumber;
                existingWorker.Address = worker.Address;
                existingWorker.Bio = worker.Bio;
                existingWorker.Skills = worker.Skills;
                existingWorker.FirstName = worker.FirstName;
                existingWorker.LastName = worker.LastName;

                _context.SaveChanges();
                return existingWorker;
            }
            return worker;
        }
    }
}
