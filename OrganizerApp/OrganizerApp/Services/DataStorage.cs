using OrganizerApp.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;

namespace OrganizerApp.Services
{
    public class DataStorage
    {
        private readonly string _filePath;

        public DataStorage()
        {
            string documentsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            string appFolder = Path.Combine(documentsPath, "OrganizerApp");

            if (!Directory.Exists(appFolder))
            {
                Directory.CreateDirectory(appFolder);
            }

            _filePath = Path.Combine(appFolder, "tasks.txt"); 
        }

        public void SaveTasks(List<TaskModel> tasks)
        {
            try
            {
                using (StreamWriter writer = new StreamWriter(_filePath))
                {
                    foreach (var task in tasks)
                    {
                        string line = string.Format("{0}|{1}|{2}|{3}|{4}|{5}|{6}",
                            task.Id,
                            task.Title,
                            task.Description?.Replace("|", "/") ?? "",
                            task.StartTime.ToString("yyyy-MM-dd HH:mm"),
                            task.EndTime.ToString("yyyy-MM-dd HH:mm"),
                            (int)task.Priority,
                            task.NotificationEnabled);

                        writer.WriteLine(line);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public List<TaskModel> LoadTasks()
        {
            List<TaskModel> tasks = new List<TaskModel>();

            try
            {
                if (!File.Exists(_filePath))
                {
                    return tasks;
                }

                using (StreamReader reader = new StreamReader(_filePath))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        string[] parts = line.Split('|');
                        if (parts.Length >= 7)
                        {
                            TaskModel task = new TaskModel();
                            task.Id = int.Parse(parts[0]);
                            task.Title = parts[1];
                            task.Description = parts[2];
                            task.StartTime = DateTime.Parse(parts[3]);
                            task.EndTime = DateTime.Parse(parts[4]);
                            task.Priority = (Priority)int.Parse(parts[5]);
                            task.NotificationEnabled = bool.Parse(parts[6]);

                            tasks.Add(task);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }

            return tasks;
        }
    }
}