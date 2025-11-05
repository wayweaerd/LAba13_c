using System.Windows;
using System.Windows.Controls;

namespace TodoApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();


            TodoInput.Focus();
        }
        private void AddTodoButton_Click(object sender, RoutedEventArgs e)
        {
            AddTodoItem();
        }

        private void AddTodoItem()
        {
            string todoText = TodoInput.Text.Trim();


            if (!string.IsNullOrEmpty(todoText))
            {

                TextBlock todoItem = new TextBlock()
                {
                    Text = todoText,
                    Margin = new Thickness(10),
                    FontSize = 16,
                    TextWrapping = System.Windows.TextWrapping.Wrap
                };

                TodoList.Children.Add(todoItem);


                TodoInput.Clear();


                TodoInput.Focus();
            }
            else
            {
                MessageBox.Show("Пожалуйста, введите задачу!", "Пустой ввод", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


        private void TodoInput_KeyDown(object sender, System.Windows.Input.KeyEventArgs e)
        {
            if (e.Key == System.Windows.Input.Key.Enter)
            {
                AddTodoItem();
            }
        }
    }
}