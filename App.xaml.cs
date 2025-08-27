namespace MauiNavigationSample
{
    public partial class App : Application
    {
        public static bool UseAppShell { get; set; } = false;

        public App()
        {
            InitializeComponent();

            RegisterUnhandledExceptionHandler();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            if (UseAppShell)
                return new Window(new AppShell());

            return new Window(new NavigationPage(new MainPage()));
        }

        private static void RegisterUnhandledExceptionHandler()
        {
            AppDomain.CurrentDomain.UnhandledException += OnUnhandledException;
            TaskScheduler.UnobservedTaskException += OnUnobservedTaskException;
#if ANDROID
            AppDomain.CurrentDomain.FirstChanceException += CurrentDomain_FirstChanceException;
            Android.Runtime.AndroidEnvironment.UnhandledExceptionRaiser += OnAndroidEnvironment_UnhandledExceptionRaiser;
#endif
        }

        private static void CurrentDomain_FirstChanceException(object? sender, System.Runtime.ExceptionServices.FirstChanceExceptionEventArgs e)
        {
            Console.WriteLine(e.Exception.ToString());
        }

#if ANDROID
        private static void OnAndroidEnvironment_UnhandledExceptionRaiser(object? sender, Android.Runtime.RaiseThrowableEventArgs e)
        {
            Console.WriteLine(e.Exception.ToString());
        }
#endif

        private static void OnUnhandledException(object? sender, UnhandledExceptionEventArgs e)
        {
            Console.WriteLine(e.ExceptionObject.ToString());
        }

        private static void OnUnobservedTaskException(object? sender, UnobservedTaskExceptionEventArgs e)
        {
            Console.WriteLine(e.Exception.ToString());
        }
    }
}