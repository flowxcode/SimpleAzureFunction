using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace SimpleAzureFunction
{
    public class HourlyLog
    {
        private readonly ILogger<HourlyLog> _logger;

        public HourlyLog(ILogger<HourlyLog> logger)
        {
            _logger = logger;
        }

        [Function("HourlyLog")]
        public void Run([TimerTrigger("0 * * * * *")] TimerInfo myTimer)
        {
            _logger.LogInformation($"Hourly check: Current time is {DateTime.Now}. This is a simple hourly log.");

            if (myTimer.ScheduleStatus is not null)
            {
                _logger.LogInformation($"Next timer schedule at: {myTimer.ScheduleStatus.Next} plus 1");
            }
        }
    }
}