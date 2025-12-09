using CommunityToolkit.Mvvm.Input;
using HeatMapTracker.Models;

namespace HeatMapTracker.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}