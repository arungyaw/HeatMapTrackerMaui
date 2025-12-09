namespace HeatMapTracker
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        // Match the base signature: activationState can be null
        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}
