namespace ReciclaApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            // Las superficies GIRA de esta fase están diseñadas para modo claro.
            UserAppTheme = AppTheme.Light;
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}