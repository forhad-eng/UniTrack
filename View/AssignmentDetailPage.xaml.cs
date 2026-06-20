using Microsoft.Maui.Controls;
using UniTrack.ViewModelsDir;

namespace UniTrack.View
{
    public partial class AssignmentDetailPage : ContentPage, IQueryAttributable
    {
        private readonly AssignmentDetailViewModel _viewModel;

        public AssignmentDetailPage(AssignmentDetailViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
        }

        public async void ApplyQueryAttributes(IDictionary<string, object> query)
        {
            if (query.TryGetValue("AssignmentId", out object? idObj))
            {
                if (int.TryParse(idObj?.ToString(), out int assignmentId))
                {
                    await _viewModel.LoadAssignment(assignmentId);
                }
            }
        }
    }
}