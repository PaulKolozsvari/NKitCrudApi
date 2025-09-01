namespace CrudApi
{
    #region Using Directives

    using CrudApi.Data;
    using Microsoft.Extensions.Options;
    using NKit.Data;
    using NKit.Settings.Default;
    using System.Text;

    #endregion //Using Directives

    public class ConsoleApp
    {
        #region Constructors

        public ConsoleApp(
            IOptions<NKitGeneralSettings> generalOptions,
            DbRepo dbRepo,
            EmailSender emailSender,
            ILogger<ConsoleApp> logger,
            LoggingManager loggingManager)
        {
            DataValidator.ValidateObjectNotNull(generalOptions, nameof(generalOptions), this.GetType().Name);
            DataValidator.ValidateObjectNotNull(dbRepo, nameof(dbRepo), this.GetType().Name);
            DataValidator.ValidateObjectNotNull(emailSender, nameof(emailSender), this.GetType().Name);
            DataValidator.ValidateObjectNotNull(logger, nameof(logger), this.GetType().Name);
            DataValidator.ValidateObjectNotNull(loggingManager, nameof(loggingManager), this.GetType().Name);
            _generalSettings = generalOptions.Value;
            _dbContext = dbRepo;
            _emailSender = emailSender;
            _logger = logger;
            _loggingManager = loggingManager;
        }

        #endregion //Constructors

        #region Constants

        private const int CATEGORY_SEPARATOR_LENGTH = 100;

        private const string HELP_ARGUMENT = "/help";
        private const string HELP_QUESTION_MARK_ARGUMENT = "/?";
        private const string RESET_SETTINGS_ARGUMENT = "/reset_settings";
        private const string COMMAND_LINE_MODE_ARGUMENT = "<NO PARAMETERS>";
        private const string DEBUG = "/debug";

        #endregion //Constants

        #region Fields

        private NKitGeneralSettings _generalSettings;
        private DbRepo _dbContext;
        private EmailSender _emailSender;
        private ILogger<ConsoleApp> _logger;
        private LoggingManager _loggingManager;

        #endregion //Fields

        #region Methods

        public void Process(string[] args)
        {
            ParseArguments(args);
        }

        private void ParseArguments(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
            {
                string argument = args[i].ToLower();
                switch (argument)
                {
                    case HELP_ARGUMENT:
                        DisplayHelp();
                        break;
                    case HELP_QUESTION_MARK_ARGUMENT:
                        DisplayHelp();
                        break;
                    case COMMAND_LINE_MODE_ARGUMENT:
                        break;
                    case DEBUG:
                        Debug();
                        break;
                    default:
                        throw new ArgumentException(string.Format("Invalid argument '{0}'.", argument));
                }
            }
        }

        private void DisplayHelp()
        {
            StringBuilder categorySeparatorBuilder = new StringBuilder();
            for (int i = 0; i < CATEGORY_SEPARATOR_LENGTH; i++)
            {
                categorySeparatorBuilder.Append('-');
            }
            string categorySeperator = categorySeparatorBuilder.ToString();

            Console.WriteLine("*** Crud API Service ***");
            Console.WriteLine();
            Console.WriteLine($"{COMMAND_LINE_MODE_ARGUMENT} : Running this exe without any parameters starts the Web Server hosted in a console application instead of in a Windows Service.");
            Console.WriteLine($"{HELP_ARGUMENT} or {HELP_QUESTION_MARK_ARGUMENT} : Display usage (service is not started).");
            Console.WriteLine($"{RESET_SETTINGS_ARGUMENT} : Resets the service's settings file with the default settings (server is not started).");
            Console.WriteLine(categorySeperator);
            Console.WriteLine("N.B. Executing without any parameters runs the server as a windows service.");
        }

        private void Debug()
        {
        }

        #endregion //Methods
    }
}
