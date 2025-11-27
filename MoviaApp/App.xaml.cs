namespace MoviaApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            Microsoft.Maui.Controls.Application.Current?.Dispatcher.Dispatch(() =>
            {
                Application.Current!.UserAppTheme = AppTheme.Light;
            });
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}