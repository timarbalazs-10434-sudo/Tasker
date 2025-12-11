using MauiJegyzet13c12025.mvvm.model;
using PropertyChanged;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace MauiJegyzet13c12025.mvvm.viewmodel
{
    [AddINotifyPropertyChangedInterface]
    public class TaskViewModel
    {
        public ObservableCollection<Jegyzet> TasksColl { get; set; }

        public List<Jegyzet> Tasks { get; set; } = new List<Jegyzet>();
        public Jegyzet AktualisTask { get; set; }

        public ICommand DeleteCommand { get; set; }

        public TaskViewModel()
        {
            GetTasks();

            DeleteCommand = new Command(async () =>
            {
                var result = await Application.Current.MainPage.DisplayAlert("You are about to delete a task.", "Would you like to proceed?", "Yes", "No");
                if (result)
                {
                    App.TaskRepo.DeleteItem(AktualisTask);
                    await Application.Current.MainPage.DisplayAlert("Deleting", App.TaskRepo.StatusMsg, "Ok");
                    GetTasks();
                }
            });
        }

        public void GetTasks()
        {
            Tasks = App.TaskRepo.GetItems();
            TasksColl = new ObservableCollection<Jegyzet>(Tasks);

        }
    }
}
