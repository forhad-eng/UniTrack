using System.Collections.ObjectModel;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using UniTrack.UniData;
using UniTrack.Models;

namespace UniTrack.ViewModelsDir
{
    public class MainPageViewModel : BaseViewModel
    {
        private readonly AssignmentRepository _repository;

        private ObservableCollection<Assignment> _dueSoonAssignments = new();
        private ObservableCollection<Assignment> _upcomingAssignments = new();
        private ObservableCollection<Assignment> _completedAssignments = new();

        private bool _isLoading;
        private string _welcomeMessage = string.Empty;

        public MainPageViewModel(AssignmentRepository repository)
        {
            _repository = repository;

            LoadAssignmentsCommand = new Command(async () => await LoadAssignmentsAsync());
            AddAssignmentCommand = new Command(async () => await NavigateToAddAssignment());
            ToggleCompleteCommand = new Command<Assignment>(async (assignment) => await ToggleCompleteAsync(assignment));
            DeleteAssignmentCommand = new Command<Assignment>(async (assignment) => await DeleteAssignmentAsync(assignment));
            ViewAssignmentCommand = new Command<Assignment>(async (assignment) => await NavigateToDetail(assignment)); // ← ADD THIS

            LoadAssignmentsCommand.Execute(null);
        }

        public ObservableCollection<Assignment> DueSoonAssignments
        {
            get => _dueSoonAssignments;
            set => SetProperty(ref _dueSoonAssignments, value);
        }

        public ObservableCollection<Assignment> UpcomingAssignments
        {
            get => _upcomingAssignments;
            set => SetProperty(ref _upcomingAssignments, value);
        }

        public ObservableCollection<Assignment> CompletedAssignments
        {
            get => _completedAssignments;
            set => SetProperty(ref _completedAssignments, value);
        }

        public bool IsLoading
        {
            get => _isLoading;
            set => SetProperty(ref _isLoading, value);
        }

        public string WelcomeMessage
        {
            get => _welcomeMessage;
            set => SetProperty(ref _welcomeMessage, value);
        }

        public ICommand LoadAssignmentsCommand { get; }
        public ICommand AddAssignmentCommand { get; }
        public ICommand ToggleCompleteCommand { get; }
        public ICommand DeleteAssignmentCommand { get; }
        public ICommand ViewAssignmentCommand { get; } // ← ADD THIS

        private async Task LoadAssignmentsAsync()
        {
            IsLoading = true;
            try
            {
                var dueSoon = await _repository.GetAssignmentsDueSoonAsync(3);
                var upcoming = await _repository.GetUpcomingAssignmentsAsync(3);
                var completed = await _repository.GetCompletedAssignmentsAsync();

                DueSoonAssignments = new ObservableCollection<Assignment>(dueSoon);
                UpcomingAssignments = new ObservableCollection<Assignment>(upcoming);
                CompletedAssignments = new ObservableCollection<Assignment>(completed);

                UpdateWelcomeMessage();
            }
            finally
            {
                IsLoading = false;
            }
        }

        private void UpdateWelcomeMessage()
        {
            var totalActive = DueSoonAssignments.Count + UpcomingAssignments.Count;
            if (totalActive == 0)
            {
                WelcomeMessage = "All caught up!";
            }
            else if (DueSoonAssignments.Count > 0)
            {
                WelcomeMessage = $"{DueSoonAssignments.Count} assignment(s) due soon!";
            }
            else
            {
                WelcomeMessage = $"{totalActive} assignment(s) upcoming";
            }
        }

        private async Task NavigateToAddAssignment()
        {
            await Shell.Current.GoToAsync("//AddAssignment");
        }

        private async Task NavigateToDetail(Assignment? assignment) // ← ADD THIS METHOD
        {
            if (assignment == null) return;
            await Shell.Current.GoToAsync($"AssignmentDetail?AssignmentId={assignment.Id}");
        }

        private async Task ToggleCompleteAsync(Assignment? assignment)
        {
            if (assignment == null) return;

            if (assignment.IsCompleted)
                await _repository.MarkIncompleteAsync(assignment);
            else
                await _repository.MarkCompleteAsync(assignment);

            await LoadAssignmentsAsync();
        }

        private async Task DeleteAssignmentAsync(Assignment? assignment)
        {
            if (assignment == null) return;

            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Delete Assignment",
                $"Are you sure you want to delete '{assignment.Title}'?",
                "Yes",
                "No");

            if (confirm)
            {
                await _repository.DeleteAssignmentAsync(assignment);
                await LoadAssignmentsAsync();
            }
        }
    }
}