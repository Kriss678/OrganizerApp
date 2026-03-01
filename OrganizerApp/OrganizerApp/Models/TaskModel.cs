using System;
using System.ComponentModel;

namespace OrganizerApp.Models
{
    public class TaskModel : INotifyPropertyChanged
    {
        private int _id;
        private string _title;
        private string _description;
        private DateTime _startTime;
        private DateTime _endTime;
        private Priority _priority;
        private bool _notificationEnabled;

        public int Id
        {
            get { return _id; }
            set
            {
                _id = value;
                OnPropertyChanged("Id");
            }
        }

        public string Title
        {
            get { return _title; }
            set
            {
                _title = value;
                OnPropertyChanged("Title");
            }
        }

        public string Description
        {
            get { return _description; }
            set
            {
                _description = value;
                OnPropertyChanged("Description");
            }
        }

        public DateTime StartTime
        {
            get { return _startTime; }
            set
            {
                _startTime = value;
                OnPropertyChanged("StartTime");
                OnPropertyChanged("StartDate");
                OnPropertyChanged("StartTimeString");
            }
        }

        public DateTime EndTime
        {
            get { return _endTime; }
            set
            {
                _endTime = value;
                OnPropertyChanged("EndTime");
                OnPropertyChanged("EndDate");
                OnPropertyChanged("EndTimeString");
            }
        }

        public Priority Priority
        {
            get { return _priority; }
            set
            {
                _priority = value;
                OnPropertyChanged("Priority");
                OnPropertyChanged("PriorityColor");
            }
        }

        public bool NotificationEnabled
        {
            get { return _notificationEnabled; }
            set
            {
                _notificationEnabled = value;
                OnPropertyChanged("NotificationEnabled");
            }
        }

        public string StartDate
        {
            get { return StartTime.ToString("dd.MM.yyyy"); }
        }

        public string StartTimeString
        {
            get { return StartTime.ToString("HH:mm"); }
        }

        public string EndDate
        {
            get { return EndTime.ToString("dd.MM.yyyy"); }
        }

        public string EndTimeString
        {
            get { return EndTime.ToString("HH:mm"); }
        }

        public string PriorityColor
        {
            get
            {
                if (Priority == Priority.Низкий)
                    return "Green";
                else if (Priority == Priority.Средний)
                    return "Orange";
                else if (Priority == Priority.Высокий)
                    return "Red";
                else
                    return "Black";
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        public TaskModel Clone()
        {
            TaskModel clone = new TaskModel();
            clone.Id = this.Id;
            clone.Title = this.Title;
            clone.Description = this.Description;
            clone.StartTime = this.StartTime;
            clone.EndTime = this.EndTime;
            clone.Priority = this.Priority;
            clone.NotificationEnabled = this.NotificationEnabled;
            return clone;
        }
    }
}