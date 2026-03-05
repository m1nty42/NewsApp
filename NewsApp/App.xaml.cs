using NewsApp.Pages;

namespace NewsApp
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Use stack-based navigation across pages
            MainPage = new NavigationPage(new NewsHomePage());
        }
    }
}
