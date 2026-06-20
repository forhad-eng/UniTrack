using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using UniTrack.UniData;  // ← Changed from Data to UniData
using UniTrack.Models;

namespace UniTrack.ViewModelsDir  // ← Changed from ViewModels to ViewModelsDir
{
    public class AddAssignmentViewModel : BaseViewModel
    {
        private readonly AssignmentRepository _repository;

        private string _title = string.Empty;
        private string _subject = string.Empty;
        private DateTime _dueDate = DateTime.Today.AddDays(7);
        private PriorityLevel _selectedPriority = PriorityLevel.Medium;
        private string _notes = string.Empty;
        private bool _isSaving;

        public AddAssignmentViewModel(AssignmentRepository repository)
        {
            _repository = repository;
            SaveCommand = new Command(async () => await SaveAssignmentAsync());
            CancelCommand = new Command(async () => await GoBackAsync());
        }

        public string Title
        {
            get => _title;
            set => SetProperty(ref _title, value);
        }

        public string Subject
        {
            get => _subject;
            set => SetProperty(ref _subject, value);
        }

        public DateTime DueDate
        {
            get => _dueDate;
            set => SetProperty(ref _dueDate, value);
        }

        public PriorityLevel SelectedPriority
        {
            get => _selectedPriority;
            set => SetProperty(ref _selectedPriority, value);
        }

        public string Notes
        {
            get => _notes;
            set => SetProperty(ref _notes, value);
        }

        public bool IsSaving
        {
            get => _isSaving;
            set => SetProperty(ref _isSaving, value);
        }

        public ICommand SaveCommand { get; }
        public ICommand CancelCommand { get; }

        private async Task SaveAssignmentAsync()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please enter a title", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Subject))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please enter a subject", "OK");
                return;
            }

            IsSaving = true;
            try
            {
                var assignment = new Assignment
                {
                    Title = Title.Trim(),
                    Subject = Subject.Trim(),
                    DueDate = DueDate,
                    Priority = SelectedPriority,
                    Notes = string.IsNullOrWhiteSpace(Notes) ? null : Notes.Trim(),
                    IsCompleted = false
                };

                await _repository.SaveAssignmentAsync(assignment);
                await GoBackAsync();
            }
            catch (Exception ex)
            {
                await Application.Current.MainPage.DisplayAlert("Error", $"Failed to save: {ex.Message}", "OK");
            }
            finally
            {
                IsSaving = false;
            }
        }

        private async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("//MainPage");
        }
    }
}