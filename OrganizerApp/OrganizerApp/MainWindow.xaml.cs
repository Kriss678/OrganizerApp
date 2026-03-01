using OrganizerApp.Models;
using OrganizerApp.Services;
using OrganizerApp.Views;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;

namespace OrganizerApp
{
    public partial class MainWindow : Window
    {
        private ObservableCollection<TaskModel> _allTasks;
        private List<TaskModel> _filteredTasks;
        private DataStorage _storage;
        private DispatcherTimer _notificationTimer;

        public MainWindow()
        {
            InitializeComponent();

            _storage = new DataStorage();
            _allTasks = new ObservableCollection<TaskModel>();
            _filteredTasks = new List<TaskModel>();

            LoadTasks();

            // Устанавливаем начальные значения
            DateFilterPicker.SelectedDate = DateTime.Today;
            PriorityFilterComboBox.SelectedIndex = 1; // Средний

            StartNotificationTimer();

            // Обновляем отображение
            UpdateTasksView();
            UpdateStatistics();
        }

        private void LoadTasks()
        {
            List<TaskModel> tasks = _storage.LoadTasks();
            _allTasks.Clear();
            foreach (TaskModel task in tasks)
            {
                _allTasks.Add(task);
            }
        }

        private void SaveTasks()
        {
            List<TaskModel> tasksList = new List<TaskModel>();
            foreach (TaskModel task in _allTasks)
            {
                tasksList.Add(task);
            }
            _storage.SaveTasks(tasksList);
        }

        private void UpdateTasksView()
        {
            // Применяем фильтры
            IEnumerable<TaskModel> filtered = _allTasks;

            if (FilterByDateCheckBox.IsChecked == true && DateFilterPicker.SelectedDate.HasValue)
            {
                DateTime selectedDate = DateFilterPicker.SelectedDate.Value.Date;
                filtered = filtered.Where(t => t.StartTime.Date == selectedDate);
            }

            if (FilterByPriorityCheckBox.IsChecked == true && PriorityFilterComboBox.SelectedItem != null)
            {
                ComboBoxItem selectedItem = PriorityFilterComboBox.SelectedItem as ComboBoxItem;
                if (selectedItem != null)
                {
                    string priority = selectedItem.Content.ToString();
                    filtered = filtered.Where(t => t.Priority.ToString() == priority);
                }
            }

            // Сортируем по времени начала
            filtered = filtered.OrderBy(t => t.StartTime);

            _filteredTasks = filtered.ToList();
            TasksListView.ItemsSource = _filteredTasks;

            UpdateStatistics();
        }

        private void UpdateStatistics()
        {
            TotalTasksText.Text = "Всего задач: " + _allTasks.Count;
            FilteredTasksText.Text = "Отфильтровано: " + _filteredTasks.Count;
        }

        private void FilterChanged(object sender, EventArgs e)
        {
            UpdateTasksView();
        }

        private void ClearFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            FilterByDateCheckBox.IsChecked = false;
            FilterByPriorityCheckBox.IsChecked = false;
            UpdateTasksView();
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            // Создаем новую задачу
            TaskModel newTask = new TaskModel();

            // Генерируем ID
            int maxId = 0;
            foreach (TaskModel task in _allTasks)
            {
                if (task.Id > maxId)
                    maxId = task.Id;
            }
            newTask.Id = maxId + 1;

            newTask.Title = "Новая задача";
            newTask.Description = "";
            newTask.StartTime = DateTime.Now;
            newTask.EndTime = DateTime.Now.AddHours(1);
            newTask.Priority = Priority.Средний;
            newTask.NotificationEnabled = true;

            TaskEditWindow editWindow = new TaskEditWindow(newTask);
            if (editWindow.ShowDialog() == true)
            {
                _allTasks.Add(newTask);
                SaveTasks();
                UpdateTasksView();
            }
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            EditSelectedTask();
        }

        private void TasksListView_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            EditSelectedTask();
        }

        private void EditSelectedTask()
        {
            if (TasksListView.SelectedItem == null)
            {
                MessageBox.Show("Выберите задачу для редактирования", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            TaskModel selectedTask = TasksListView.SelectedItem as TaskModel;

            // Создаем копию задачи
            TaskModel taskCopy = new TaskModel();
            taskCopy.Id = selectedTask.Id;
            taskCopy.Title = selectedTask.Title;
            taskCopy.Description = selectedTask.Description;
            taskCopy.StartTime = selectedTask.StartTime;
            taskCopy.EndTime = selectedTask.EndTime;
            taskCopy.Priority = selectedTask.Priority;
            taskCopy.NotificationEnabled = selectedTask.NotificationEnabled;

            TaskEditWindow editWindow = new TaskEditWindow(taskCopy);
            if (editWindow.ShowDialog() == true)
            {
                // Находим индекс оригинальной задачи
                int index = -1;
                for (int i = 0; i < _allTasks.Count; i++)
                {
                    if (_allTasks[i].Id == taskCopy.Id)
                    {
                        index = i;
                        break;
                    }
                }

                if (index >= 0)
                {
                    _allTasks[index] = taskCopy;
                    SaveTasks();
                    UpdateTasksView();
                }
            }
        }

        private void DeleteButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListView.SelectedItem == null)
            {
                MessageBox.Show("Выберите задачу для удаления", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            TaskModel selectedTask = TasksListView.SelectedItem as TaskModel;
            MessageBoxResult result = MessageBox.Show("Удалить задачу '" + selectedTask.Title + "'?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _allTasks.Remove(selectedTask);
                SaveTasks();
                UpdateTasksView();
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
            DateTime now = DateTime.Now;

            foreach (TaskModel task in _allTasks)
            {
                if (task.NotificationEnabled)
                {
                    // Проверяем, что задача начнется в ближайшие 15 минут
                    if (task.StartTime > now && task.StartTime <= now.AddMinutes(15))
                    {
                        // Чтобы не показывать уведомление каждую минуту
                        if (task.StartTime > now.AddMinutes(-1))
                        {
                            ShowNotification(task);
                        }
                    }
                }
            }
        }

        private void ShowNotification(TaskModel task)
        {
            Dispatcher.Invoke(() =>
            {
                MessageBox.Show(
                    "Скоро начнется: " + task.Title + "\nВремя: " + task.StartTime.ToString("HH:mm"),
                    "Напоминание",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            });
        }

        protected override void OnClosed(EventArgs e)
        {
            if (_notificationTimer != null)
            {
                _notificationTimer.Stop();
            }
            base.OnClosed(e);
        }
    }
}