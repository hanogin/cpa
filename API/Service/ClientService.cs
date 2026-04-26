using API.Dal.Context;
using API.Dal.Context.Interface;
using API.Dal.Entities;
using API.Helper.Config;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ILogger = Serilog.ILogger;

namespace API.Service
{

    public class ClientService
    {
        private readonly CpaContext _context;
        private readonly AppSettingsSecret _configSecret;
        private readonly ILogger _logger;
        private readonly IDapperBaseRepository _con;

        public ClientService(
        CpaContext context,
        IDapperBaseRepository dapper,
        IOptionsMonitor<AppSettingsSecret> configSecret,
        ILogger logger)
        {
            _configSecret = configSecret.CurrentValue;
            _logger = logger;
            _con = dapper;
            _context = context;
        }

        public void UpdatePersonalDetails(AppClient value)
        {
            _context.Entry(value).State = EntityState.Modified;

            _context.SaveChanges();
        }

        public int CreatePersonalDetails(AppClient value)
        {
            var entity = value;
            _context.AppClients.Add(entity);
            _context.SaveChanges();

            return entity.ClientId;
        }
    }
}
