namespace CrudApi
{
    public class ConsoleAppLauncher
    {
        #region Fields

        private readonly ConsoleApp _consoleApp;

        #endregion //Fields

        #region Constructors

        public ConsoleAppLauncher(ConsoleApp consoleApp)
        {
            _consoleApp = consoleApp;
        }

        #endregion //Constructors

        #region Methods

        public void Launch(string[] args)
        {
            _consoleApp.Process(args);
        }

        #endregion //Methods
    }
}
