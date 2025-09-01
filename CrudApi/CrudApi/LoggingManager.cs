namespace CrudApi
{
    #region Using Directives

    using CrudApi.Data;
    using Microsoft.Extensions.Options;
    using NKit.Settings.Default;
    using NKit.Utilities.Logging;

    #endregion //Using Directives

    public class LoggingManager : NKitLoggingManager<DbRepo, EmailSender>
    {
        #region Constructors

        public LoggingManager(
            IServiceProvider serviceProvider, 
            IOptions<NKitLoggingSettings> loggingOptions, 
            EmailSender emailClientService) : base(serviceProvider, loggingOptions, emailClientService)
        {
        }

        #endregion //Constructors
    }
}
