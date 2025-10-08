using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace TaskManagerApp
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<TaskItem> Tasks { get; set; }
        private int taskCounter = 1;

        public MainWindow()
        {
            InitializeComponent();
            Tasks = new ObservableCollection<TaskItem>();
            TasksListBox.ItemsSource = Tasks;
            UpdateStats();

            // Устанавливаем placeholder текст
            NewTaskTextBox.Text = "Введите новую задачу...";
            NewTaskTextBox.Foreground = System.Windows.Media.Brushes.Gray;
        }

        private void AddTaskButton_Click(object sender, RoutedEventArgs e)
        {
            AddNewTask();
        }

        private void DeleteTaskButton_Click(object sender, RoutedEventArgs e)
        {
            if (TasksListBox.SelectedItem is TaskItem selectedTask)
            {
                Tasks.Remove(selectedTask);
                UpdateStats();
            }
        }

        private void ClearCompletedButton_Click(object sender, RoutedEventArgs e)
        {
            var completedTasks = Tasks.Where(t => t.IsCompleted).ToList();
            foreach (var task in completedTasks)
            {
                Tasks.Remove(task);
            }
            UpdateStats();
        }

        private void MarkAllCompletedButton_Click(object sender, RoutedEventArgs e)
        {
            foreach (var task in Tasks)
            {
                task.IsCompleted = true;
            }
            UpdateStats();
        }

        private void TaskCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            UpdateStats();
        }

        private void TaskCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            UpdateStats();
        }

        private void TasksListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            DeleteTaskButton.IsEnabled = TasksListBox.SelectedItem != null;
        }

        private void NewTaskTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            AddTaskButton.IsEnabled = !string.IsNullOrWhiteSpace(NewTaskTextBox.Text) &&
                                     NewTaskTextBox.Text != "Введите новую задачу...";
        }

        private void NewTaskTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter && AddTaskButton.IsEnabled)
            {
                AddNewTask();
            }
        }

        private void AddNewTask()
        {
            if (!string.IsNullOrWhiteSpace(NewTaskTextBox.Text) &&
                NewTaskTextBox.Text != "Введите новую задачу...")
            {
                var newTask = new TaskItem
                {
                    Id = taskCounter++,
                    Description = NewTaskTextBox.Text.Trim(),
                    CreatedDate = DateTime.Now,
                    IsCompleted = false
                };

                Tasks.Add(newTask);
                NewTaskTextBox.Clear();
                UpdateStats();

                // Прокручиваем к новой задаче
                TasksListBox.ScrollIntoView(newTask);
            }
        }

        private void UpdateStats()
        {
            int totalTasks = Tasks.Count;
            int completedTasks = Tasks.Count(t => t.IsCompleted);
            int pendingTasks = totalTasks - completedTasks;

            StatsTextBlock.Text = $"Всего: {totalTasks} | Выполнено: {completedTasks} | Осталось: {pendingTasks}";
        }

        private void NewTaskTextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            if (NewTaskTextBox.Text == "Введите новую задачу...")
            {
                NewTaskTextBox.Text = "";
                NewTaskTextBox.Foreground = System.Windows.Media.Brushes.Black;
            }
        }

        private void NewTaskTextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NewTaskTextBox.Text))
            {
                NewTaskTextBox.Text = "Введите новую задачу...";
                NewTaskTextBox.Foreground = System.Windows.Media.Brushes.Gray;
            }
        }
    }

    // Класс для представления задачи
    public class TaskItem : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Description { get; set; }
        public DateTime CreatedDate { get; set; }

        private bool _isCompleted;
        public bool IsCompleted
        {
            get { return _isCompleted; }
            set
            {
                _isCompleted = value;
                OnPropertyChanged(nameof(IsCompleted));
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}