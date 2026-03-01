using OrganizerApp.Models;
using System;
using System.Windows;
using System.Windows.Controls;

namespace OrganizerApp.Views
{
    public partial class TaskEditWindow : Window
    {
        private TaskModel _task;
        private bool _isNewTask;

        public TaskEditWindow(TaskModel task)
        {
            InitializeComponent();

            _task = task;
            TitleTextBox.Text = _task.Title;
            DescriptionTextBox.Text = _task.Description;

            StartDatePicker.SelectedDate = _task.StartTime.Date;
            StartTimeTextBox.Text = _task.StartTime.ToString("HH:mm");

            EndDatePicker.SelectedDate = _task.EndTime.Date;
            EndTimeTextBox.Text = _task.EndTime.ToString("HH:mm");

            foreach (ComboBoxItem item in PriorityComboBox.Items)
            {
                if (item.Content.ToString() == _task.Priority.ToString())
                {
                    PriorityComboBox.SelectedItem = item;
                    break;
                }
            }

            NotificationCheckBox.IsChecked = _task.NotificationEnabled;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TitleTextBox.Text))
            {
                MessageBox.Show("Введите название задачи", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime startDate = StartDatePicker.SelectedDate ?? DateTime.Today;
            DateTime endDate = EndDatePicker.SelectedDate ?? DateTime.Today;

            DateTime startTime;
            DateTime endTime;

            if (!DateTime.TryParse(StartTimeTextBox.Text, out startTime))
            {
                startTime = DateTime.Today.AddHours(12);
            }

            if (!DateTime.TryParse(EndTimeTextBox.Text, out endTime))
            {
                endTime = DateTime.Today.AddHours(13);
            }

            DateTime fullStartTime = new DateTime(
                startDate.Year, startDate.Month, startDate.Day,
                startTime.Hour, startTime.Minute, 0);

            DateTime fullEndTime = new DateTime(
                endDate.Year, endDate.Month, endDate.Day,
                endTime.Hour, endTime.Minute, 0);

            if (fullEndTime < fullStartTime)
            {
                MessageBox.Show("Время окончания не может быть раньше времени начала",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _task.Title = TitleTextBox.Text;
            _task.Description = DescriptionTextBox.Text;
            _task.StartTime = fullStartTime;
            _task.EndTime = fullEndTime;

            if (PriorityComboBox.SelectedItem is ComboBoxItem selectedItem)
            {
                switch (selectedItem.Content.ToString())
                {
                    case "Низкий":
                        _task.Priority = Priority.Низкий;
                        break;
                    case "Средний":
                        _task.Priority = Priority.Средний;
                        break;
                    case "Высокий":
                        _task.Priority = Priority.Высокий;
                        break;
                }
            }

            _task.NotificationEnabled = NotificationCheckBox.IsChecked == true;

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}