using Microsoft.Maui.Controls;
using UniTrack.ViewModelsDir;

namespace UniTrack.View
{
    public partial class AddAssignmentPage : ContentPage
    {
        public AddAssignmentPage(AddAssignmentViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
        }
    }
}