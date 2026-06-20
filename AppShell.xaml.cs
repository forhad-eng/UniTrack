using Microsoft.Maui.Controls;
using UniTrack.View;

namespace UniTrack
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("AssignmentDetail", typeof(AssignmentDetailPage));
        }
    }
}