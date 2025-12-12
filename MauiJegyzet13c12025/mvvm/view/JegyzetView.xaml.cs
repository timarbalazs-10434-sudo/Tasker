using MauiJegyzet13c12025.mvvm.viewmodel;
using Microsoft.Maui.Controls;

namespace MauiJegyzet13c12025.mvvm.view;

public partial class JegyzetView : ContentPage
{
    public JegyzetView()
    {
        InitializeComponent();
        BindingContext = new TaskViewModel();
    }

    private void newTask_Clicked(object sender, EventArgs e)
    {
        var vm = BindingContext as TaskViewModel;
        Navigation.PushAsync(new JegyzetInput { BindingContext = vm });
    }

    private void updateTask_Clicked(object sender, EventArgs e)
    {
        var vm = BindingContext as TaskViewModel;
        Navigation.PushAsync(new JegyzetInput(true, vm));
    }

    private void deleteTask_Clicked(object sender, EventArgs e)
    {

    }

}