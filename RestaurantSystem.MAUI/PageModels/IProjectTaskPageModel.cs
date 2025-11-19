using CommunityToolkit.Mvvm.Input;
using RestaurantSystem.MAUI.Models;

namespace RestaurantSystem.MAUI.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}