namespace CrudApi
{
    #region Using Directives

    using Microsoft.Extensions.Options;
    using NKit.Settings.Default;
    using NKit.Utilities.Email;

    #endregion //Using Directives

    public class EmailSender : NKitEmailClientService
    {
        #region Constructors

        public EmailSender(
            IHttpContextAccessor httpContextAccessor,
            IOptions<NKitGeneralSettings> generalOptions,
            IOptions<NKitWebApiControllerSettings> webApiControllerOptions,
            IOptions<NKitDbContextSettings> databaseOptions,
            IOptions<NKitEmailClientServiceSettings> emailOptions,
            IOptions<NKitLoggingSettings> loggingOptions,
            IOptions<NKitWebApiClientSettings> webApiClientOptions,
            ILogger<EmailSender> logger) : base(httpContextAccessor, generalOptions, webApiControllerOptions, databaseOptions, emailOptions, loggingOptions, webApiClientOptions, logger)
        {
        }

        #endregion //Constructors
    }
}
