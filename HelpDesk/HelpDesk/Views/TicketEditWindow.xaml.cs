using HelpDesk.Models;
using System.Windows;
using System.Windows.Controls;

namespace HelpDesk.Views
{
    /// <summary>
    /// Логика взаимодействия для TicketEditWindow.xaml
    /// </summary>
    public partial class TicketEditWindow : Window
    {
        private Ticket ticket;

        public TicketEditWindow(Ticket selectedTicket)
        {
            InitializeComponent();

            ticket = selectedTicket;

            TicketNumberTextBlock.Text = "Заявка №: " + ticket.Id;
            DescriptionTextBox.Text = ticket.Description;

            SelectItem(CategoryComboBox, ticket.Category);
            SelectItem(PriorityComboBox, ticket.Priority);
            SelectItem(StatusComboBox, ticket.Status);
        }

        // Выбирает в списке пункт с нужным текстом
        private void SelectItem(ComboBox comboBox, string text)
        {
            foreach (ComboBoxItem item in comboBox.Items)
            {
                if (item.Content.ToString() == text)
                {
                    comboBox.SelectedItem = item;
                    return;
                }
            }
        }

        private void SaveChangesButton_Click(object sender, RoutedEventArgs e)
        {
            if (CategoryComboBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите категорию заявки.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (string.IsNullOrWhiteSpace(DescriptionTextBox.Text))
            {
                MessageBox.Show(
                    "Введите описание проблемы.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (PriorityComboBox.SelectedItem == null || StatusComboBox.SelectedItem == null)
            {
                MessageBox.Show(
                    "Выберите приоритет и статус заявки.",
                    "Проверка данных",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // Пока изменения сохраняются только в памяти программы
            ticket.Category = (CategoryComboBox.SelectedItem as ComboBoxItem).Content.ToString();
            ticket.Description = DescriptionTextBox.Text.Trim();
            ticket.Priority = (PriorityComboBox.SelectedItem as ComboBoxItem).Content.ToString();
            ticket.Status = (StatusComboBox.SelectedItem as ComboBoxItem).Content.ToString();

            DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
