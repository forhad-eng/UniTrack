using System;
using System.Threading.Tasks;
using System.Windows.Input;
using Microsoft.Maui.Controls;
using UniTrack.UniData;  // ← Changed from Data to UniData
using UniTrack.Models;

namespace UniTrack.ViewModelsDir  // ← Changed from ViewModels to ViewModelsDir
{
    public class AssignmentDetailViewModel : BaseViewModel
    {
        private readonly AssignmentRepository _repository;

        private Assignment _assignment = new();
        private bool _isEditing;
        private string _editTitle = string.Empty;
        private string _editSubject = string.Empty;
        private DateTime _editDueDate;
        private PriorityLevel _editPriority;
        private string _editNotes = string.Empty;

        public AssignmentDetailViewModel(AssignmentRepository repository)
        {
            _repository = repository;

            EditCommand = new Command(() => StartEditing());
            SaveEditCommand = new Command(async () => await SaveEditAsync());
            CancelEditCommand = new Command(CancelEditing);
            MarkCompleteCommand = new Command(async () => await MarkCompleteAsync());
            DeleteCommand = new Command(async () => await DeleteAssignmentAsync());
            GoBackCommand = new Command(async () => await GoBackAsync());
        }

        public Assignment Assignment
        {
            get => _assignment;
            set => SetProperty(ref _assignment, value);
        }

        public bool IsEditing
        {
            get => _isEditing;
            set => SetProperty(ref _isEditing, value);
        }

        public string EditTitle
        {
            get => _editTitle;
            set => SetProperty(ref _editTitle, value);
        }

        public string EditSubject
        {
            get => _editSubject;
            set => SetProperty(ref _editSubject, value);
        }

        public DateTime EditDueDate
        {
            get => _editDueDate;
            set => SetProperty(ref _editDueDate, value);
        }

        public PriorityLevel EditPriority
        {
            get => _editPriority;
            set => SetProperty(ref _editPriority, value);
        }

        public string EditNotes
        {
            get => _editNotes;
            set => SetProperty(ref _editNotes, value);
        }

        public ICommand EditCommand { get; }
        public ICommand SaveEditCommand { get; }
        public ICommand CancelEditCommand { get; }
        public ICommand MarkCompleteCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand GoBackCommand { get; }

        public async Task LoadAssignment(int id)
        {
            var assignment = await _repository.GetAssignmentByIdAsync(id);
            if (assignment != null)
            {
                Assignment = assignment;
                ResetEditFields();
            }
        }

        private void StartEditing()
        {
            IsEditing = true;
            ResetEditFields();
        }

        private void ResetEditFields()
        {
            EditTitle = Assignment.Title;
            EditSubject = Assignment.Subject;
            EditDueDate = Assignment.DueDate;
            EditPriority = Assignment.Priority;
            EditNotes = Assignment.Notes ?? string.Empty;
        }

        private void CancelEditing()
        {
            IsEditing = false;
        }

        private async Task SaveEditAsync()
        {
            if (string.IsNullOrWhiteSpace(EditTitle))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please enter a title", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(EditSubject))
            {
                await Application.Current.MainPage.DisplayAlert("Error", "Please enter a subject", "OK");
                return;
            }

            Assignment.Title = EditTitle.Trim();
            Assignment.Subject = EditSubject.Trim();
            Assignment.DueDate = EditDueDate;
            Assignment.Priority = EditPriority;
            Assignment.Notes = string.IsNullOrWhiteSpace(EditNotes) ? null : EditNotes.Trim();

            await _repository.SaveAssignmentAsync(Assignment);
            IsEditing = false;

            // Force UI refresh
            var updated = Assignment;
            Assignment = null!;
            Assignment = updated;
            OnPropertyChanged(nameof(Assignment));

            await Application.Current.MainPage.DisplayAlert("Success", "Assignment updated!", "OK");
        }

        private async Task MarkCompleteAsync()
        {
            if (Assignment.IsCompleted)
            {
                await _repository.MarkIncompleteAsync(Assignment);
                Assignment.IsCompleted = false;
                Assignment.CompletedAt = null;
            }
            else
            {
                await _repository.MarkCompleteAsync(Assignment);
                Assignment.IsCompleted = true;
                Assignment.CompletedAt = DateTime.Now;
            }

            // Force UI refresh
            var updated = Assignment;
            Assignment = null!;
            Assignment = updated;
            OnPropertyChanged(nameof(Assignment));
        }
        private async Task DeleteAssignmentAsync()
        {
            bool confirm = await Application.Current.MainPage.DisplayAlert(
                "Delete Assignment",
                $"Are you sure you want to delete '{Assignment.Title}'?",
                "Yes",
                "No");

            if (confirm)
            {
                await _repository.DeleteAssignmentAsync(Assignment);
                await GoBackAsync();
            }
        }

        private async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}