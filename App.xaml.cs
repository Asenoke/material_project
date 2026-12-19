using material_project.network;
using System.Configuration;
using System.Data;
using System.Windows;

namespace material_project
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        // статическое свойство ApiClient (чтобы в каждом окне не создавать)
        public static ApiClient GlobalApiClient { get; private set; }

        // Метод запуска приложения (переопределён, добавлено создание ApiClient)
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            GlobalApiClient = new ApiClient();
        }

    }

}
