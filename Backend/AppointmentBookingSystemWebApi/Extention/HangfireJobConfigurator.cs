using AppointmentBookingSystemService.Interface;
using Hangfire;
using Hangfire.States;

namespace AppointmentBookingSystemWeb.Extensions
{
    public static class HangfireJobConfigurator
    {
        public static void ConfigureRecurringJobs(IServiceProvider serviceProvider)
        {
            var recurringJobManager = serviceProvider.GetRequiredService<IRecurringJobManager>();

            recurringJobManager.AddOrUpdate<IProviderAvailabilityService>(
                "reset-provider-availability",
                job => job.ResetAllProviders(),
                Cron.Daily(0), // Runs at 00:00
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.Local,
                    QueueName = EnqueuedState.DefaultQueue
                }
            );

            recurringJobManager.AddOrUpdate<ITodaysScheduleService>(
                "reset-provider-breaks",
                job => job.ResetAllBreaks(),
                Cron.Daily(0), // Runs at 00:00
                new RecurringJobOptions
                {
                    TimeZone = TimeZoneInfo.Local,
                    QueueName = EnqueuedState.DefaultQueue
                }
            );
        }
    }
}