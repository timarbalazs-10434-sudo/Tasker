using MauiJegyzet13c12025.mvvm.model;
using MauiJegyzet13c12025.mvvm.view;
using MauiJegyzet13c12025.repository;

namespace MauiJegyzet13c12025
{
    public partial class App : Application
    {
        public static BaseRepository<MauiJegyzet13c12025.mvvm.model.Jegyzet> TaskRepo { get; private set; }
        public App(BaseRepository<MauiJegyzet13c12025.mvvm.model.Jegyzet> repo)
        {
            InitializeComponent();
            TaskRepo = repo;
            MainPage = new NavigationPage(new JegyzetView());
        }
    }
}
