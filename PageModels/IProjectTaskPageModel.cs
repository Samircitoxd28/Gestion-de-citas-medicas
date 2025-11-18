using CommunityToolkit.Mvvm.Input;
using Gestion_de_citas_medicas.Models;

namespace Gestion_de_citas_medicas.PageModels
{
    public interface IProjectTaskPageModel
    {
        IAsyncRelayCommand<ProjectTask> NavigateToTaskCommand { get; }
        bool IsBusy { get; }
    }
}