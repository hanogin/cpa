using API.Dal.Context;
using ILogger = Serilog.ILogger;

namespace Service
{
    public class TestService
    {
        private readonly CpaContext _context;
        private readonly ILogger _logger;

        public TestService(
        CpaContext context,
        ILogger logger)
        {
            _context = context;
            _logger = logger;
        }

        // For keep sql server
        public void KeepServerALive()
        {
            Console.WriteLine("Thread will sleep for 2 seconds...");
            Thread.Sleep(2000);
            Console.WriteLine("Thread woke up after 2 seconds.");
            //_logger.Debug("KeepServerALive");
            _context.AppUsers.First();
        }
    }
}
