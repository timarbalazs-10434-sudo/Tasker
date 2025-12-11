

using MauiJegyzet13c12025.mvvm.model;
using MauiJegyzet13c12025.mvvm.viewmodel;

namespace MauiJegyzet13c12025.mvvm.view;

public partial class JegyzetInput : ContentPage
{
	bool modosit = false;
    public JegyzetInput()
    {
        InitializeComponent();
    }

    public JegyzetInput(bool modosit, TaskViewModel vm)
    {
        InitializeComponent();
        this.modosit = modosit;
        BindingContext = vm;
    }

    private async void buttinInput_Clicked(object sender, EventArgs e)
    {
        var vm = BindingContext as TaskViewModel;

        if (modosit)
        {
            labelCim.Text = "Update Task";
            var result = await DisplayAlert("You are about to update a task.", "Would you like to proceed?", "Yes", "No");
            if (result)
            {
                App.TaskRepo.UpdateItem(vm.AktualisTask);
                await DisplayAlert("Updated", App.TaskRepo.StatusMsg, "Ok");
                vm.GetTasks();
            }
        }
        else
        {
            labelCim.Text = "New Task";
            var newTask = new MauiJegyzet13c12025.mvvm.model.Jegyzet { Title = entryTitle.Text, Description = entryDescription.Text, Status = entryStatus.Text, Priority = entryPriority.Text, DueDate = entryDueDate.Date, UpdatedAt = DateTime.Now, CreatedAt = DateTime.Now, People = entryPeople.Text };
            App.TaskRepo.NewItem(newTask);
            await DisplayAlert("New task being added...", App.TaskRepo.StatusMsg, "Ok");
            vm.GetTasks();
        }
    }

    private async void buttonInput_Clicked(object sender, EventArgs e)
    {
        var vm = BindingContext as TaskViewModel;

        if (modosit)
        {
            labelCim.Text = "Update Task";
            var result = await DisplayAlert("You are about to update a task.", "Would you like to proceed?", "Yes", "No");
            if (result)
            {
                App.TaskRepo.UpdateItem(vm.AktualisTask);
                await DisplayAlert("Updated", App.TaskRepo.StatusMsg, "Ok");
                vm.GetTasks();
            }
        }
        else
        {
            labelCim.Text = "New Task";
            var newTask = new MauiJegyzet13c12025.mvvm.model.Jegyzet { Title = entryTitle.Text, Description = entryDescription.Text, Status = entryStatus.Text, Priority = entryPriority.Text, DueDate = entryDueDate.Date, UpdatedAt = DateTime.Now, People = entryPeople.Text };
            App.TaskRepo.NewItem(newTask);
            await DisplayAlert("New task being added...", App.TaskRepo.StatusMsg, "Ok");
            vm.GetTasks();
        }
    }
}