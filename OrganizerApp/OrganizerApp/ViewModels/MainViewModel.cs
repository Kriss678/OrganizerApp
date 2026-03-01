using OrganizerApp.Models;
using OrganizerApp.Services;
using OrganizerApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using System.Windows.Threading;

namespace OrganizerApp.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly DataStorage _storage;
        private ObservableCollection<TaskModel> _allTasks;
        private ObservableCollection<TaskModel> _filteredTasks;
        private TaskModel _selectedTask;
        private DateTime _selectedDate;
        private Priority _selectedPriority;
        private bool _isFilterByDate;
        private bool _isFilterByPriority;
        private DispatcherTimer _notificationTimer;

        public ObservableCollection<TaskModel> AllTasks
        {
            get => _allTasks;
            set
            {
                _allTasks = value;
                OnPropertyChanged(nameof(AllTasks));
            }
        }

        public ObservableCollection<TaskModel> FilteredTasks
        {
            get => _filteredTasks;
            set
            {
                _filteredTasks = value;
                OnPropertyChanged(nameof(FilteredTasks));
            }
        }

        public TaskModel SelectedTask
        {
            get => _selectedTask;
            set
            {
                _selectedTask = value;
                OnPropertyChanged(nameof(SelectedTask));
            }
        }

        public DateTime SelectedDate
        {
            get => _selectedDate;
            set
            {
                _selectedDate = value;
                OnPropertyChanged(nameof(SelectedDate));
                ApplyFilters();
            }
        }

        public Priority SelectedPriority
        {
            get => _selectedPriority;
            set
            {
                _selectedPriority = value;
                OnPropertyChanged(nameof(SelectedPriority));
                ApplyFilters();
            }
        }

        public bool IsFilterByDate
        {
            get => _isFilterByDate;
            set
            {
                _isFilterByDate = value;
                OnPropertyChanged(nameof(IsFilterByDate));
                ApplyFilters();
            }
        }

        public bool IsFilterByPriority
        {
            get => _isFilterByPriority;
            set
            {
                _isFilterByPriority = value;
                OnPropertyChanged(nameof(IsFilterByPriority));
                ApplyFilters();
            }
        }

        public ICommand AddTaskCommand { get; }
        public ICommand EditTaskCommand { get; }
        public ICommand DeleteTaskCommand { get; }
        public ICommand ClearFiltersCommand { get; }

        public MainViewModel()
        {
            _storage = new DataStorage();
            AllTasks = new ObservableCollection<TaskModel>();
            FilteredTasks = new ObservableCollection<TaskModel>();

            LoadTasks();

            AddTaskCommand = new RelayCommand(AddTask);
            EditTaskCommand = new RelayCommand(EditTask, CanEditDelete);
            DeleteTaskCommand = new RelayCommand(DeleteTask, CanEditDelete);
            ClearFiltersCommand = new RelayCommand(ClearFilters);

            SelectedDate = DateTime.Today;
            SelectedPriority = Priority.Средний;

            StartNotificationTimer();
        }

        private void LoadTasks()
        {
            var tasks = _storage.LoadTasks();
            AllTasks.Clear();
            foreach (var task in tasks)
            {
                AllTasks.Add(task);
            }
            ApplyFilters();
        }

        private void SaveTasks()
        {
            _storage.SaveTasks(AllTasks.ToList());
        }

        private void ApplyFilters()
        {
            var filtered = AllTasks.AsEnumerable();

            if (IsFilterByDate)
            {
                filtered = filtered.Where(t => t.StartTime.Date == SelectedDate.Date);
            }

            if (IsFilterByPriority)
            {
                filtered = filtered.Where(t => t.Priority == SelectedPriority);
            }

            FilteredTasks.Clear();
            foreach (var task in filtered.OrderBy(t => t.StartTime))
            {
                FilteredTasks.Add(task);
            }
        }

        private void ClearFilters(object parameter)
        {
            IsFilterByDate = false;
            IsFilterByPriority = false;
            ApplyFilters();
        }

        private bool CanEditDelete(object parameter)
        {
            return SelectedTask != null;
        }

        private void AddTask(object parameter)
        {
            var newTask = new TaskModel
            {
                Id = AllTasks.Count > 0 ? AllTasks.Max(t => t.Id) + 1 : 1,
                Title = "Новая задача",
                Description = "",
                StartTime = DateTime.Now,
                EndTime = DateTime.Now.AddHours(1),
                Priority = Priority.Средний,
                NotificationEnabled = true
            };

            var editWindow = new TaskEditWindow(newTask);
            if (editWindow.ShowDialog() == true)
            {
                AllTasks.Add(newTask);
                SaveTasks();
                ApplyFilters();
            }
        }

        private void EditTask(object parameter)
        {
            if (SelectedTask == null) return;

            var taskCopy = (TaskModel)SelectedTask.Clone();
            var editWindow = new TaskEditWindow(taskCopy);

            if (editWindow.ShowDialog() == true)
            {
                var index = AllTasks.IndexOf(SelectedTask);
                AllTasks[index] = taskCopy;
                SelectedTask = taskCopy;

                SaveTasks();
                ApplyFilters();
            }
        }

        private void DeleteTask(object parameter)
        {
            if (SelectedTask == null) return;

            var result = MessageBox.Show($"Удалить задачу '{SelectedTask.Title}'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                AllTasks.Remove(SelectedTask);
                SaveTasks();
                ApplyFilters();
            }
        }

        private void StartNotificationTimer()
        {
            _notificationTimer = new DispatcherTimer();
            _notificationTimer.Interval = TimeSpan.FromMinutes(1);
            _notificationTimer.Tick += CheckNotifications;
            _notificationTimer.Start();
        }

        private void CheckNotifications(object sender, EventArgs e)
        {
            var now = DateTime.Now;

            foreach (var task in AllTasks)
            {
                if (task.NotificationEnabled)
                {
                    if (task.StartTime > now &&
                        task.StartTime <= now.AddMinutes(15) &&
                        task.StartTime > now.AddMinutes(-1))
                    {
                        ShowNotification(task);
                    }
                }
            }
        }

        private void ShowNotification(TaskModel task)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                MessageBox.Show(
                    $"Скоро начнется: {task.Title}\nВремя: {task.StartTime:HH:mm}",
                    "Напоминание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            });
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}