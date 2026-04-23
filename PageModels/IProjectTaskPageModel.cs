using CommunityToolkit.Mvvm.Input;
using Semana3.Models;

namespace Semana3.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}