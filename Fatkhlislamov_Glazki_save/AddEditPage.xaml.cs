using Microsoft.Win32;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace Fatkhlislamov_Glazki_save
{
    public partial class AddEditPage : Page
    {
        private Agent currentAgent = new Agent();

        public AddEditPage(Agent selectedAgent)
        {
            InitializeComponent();

            if (selectedAgent != null)
            {
                currentAgent = selectedAgent;
                ComboType.SelectedIndex = currentAgent.AgentTypeID - 1;
            }
            else
            {
                // Скрываем кнопку "Удалить" и "История продаж" при добавлении нового
                DeleteBtn.Visibility = Visibility.Hidden;
                SalesHistory.Visibility = Visibility.Hidden;
            }

            DataContext = currentAgent;
        }

        private void ChangePictureBtn_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog myOpenFileDialog = new OpenFileDialog();
            if (myOpenFileDialog.ShowDialog() == true)
            {
                currentAgent.Logo = myOpenFileDialog.FileName;
                LogoImage.Source = new BitmapImage(new Uri(myOpenFileDialog.FileName));
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            StringBuilder errors = new StringBuilder();

            if (string.IsNullOrWhiteSpace(currentAgent.Title))
                errors.AppendLine("Укажите наименование агента");
            if (string.IsNullOrWhiteSpace(currentAgent.Address))
                errors.AppendLine("Укажите адрес агента");
            if (string.IsNullOrWhiteSpace(currentAgent.DirectorName))
                errors.AppendLine("Укажите ФИО директора");
            if (ComboType.SelectedItem == null)
                errors.AppendLine("Укажите тип агента");
            if (string.IsNullOrWhiteSpace(currentAgent.Priority.ToString()))
                errors.AppendLine("Укажите приоритет агента");
            if (currentAgent.Priority <= 0)
                errors.AppendLine("Укажите положительный приоритет агента");
            if (string.IsNullOrWhiteSpace(currentAgent.INN))
                errors.AppendLine("Укажите ИНН агента");
            if (string.IsNullOrWhiteSpace(currentAgent.KPP))
                errors.AppendLine("Укажите КПП агента");
            if (string.IsNullOrWhiteSpace(currentAgent.Phone))
                errors.AppendLine("Укажите телефон агента");
            else
            {
                string ph = currentAgent.Phone.Replace("(", "").Replace("-", "").Replace("+", "");
                if (((ph[1] == '9' || ph[1] == '4' || ph[1] == '8') && ph.Length != 11)
                    || (ph[1] == '3' && ph.Length != 12))
                    errors.AppendLine("Укажите правильно телефон агента");
            }
            if (string.IsNullOrWhiteSpace(currentAgent.Email))
                errors.AppendLine("Укажите почту агента");

            if (errors.Length > 0)
            {
                MessageBox.Show(errors.ToString());
                return;
            }

            currentAgent.AgentTypeID = ComboType.SelectedIndex + 1;

            if (currentAgent.ID == 0)
                FatkhlislamovEntities.GetContext().Agent.Add(currentAgent);

            try
            {
                FatkhlislamovEntities.GetContext().SaveChanges();
                MessageBox.Show("информация сохранена");
                Manager.MainFrame.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message.ToString());
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            if (currentAgent.ProductSale.Any())
            {
                MessageBox.Show("Невозможно удалить: есть информация о реализации продукции.");
                return;
            }

            if (MessageBox.Show("Вы точно хотите удалить агента?", "Внимание", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    var shops = FatkhlislamovEntities.GetContext().Shop.Where(s => s.AgentID == currentAgent.ID).ToList();
                    FatkhlislamovEntities.GetContext().Shop.RemoveRange(shops);

                    var histories = FatkhlislamovEntities.GetContext().AgentPriorityHistory.Where(h => h.AgentID == currentAgent.ID).ToList();
                    FatkhlislamovEntities.GetContext().AgentPriorityHistory.RemoveRange(histories);

                    FatkhlislamovEntities.GetContext().Agent.Remove(currentAgent);
                    FatkhlislamovEntities.GetContext().SaveChanges();

                    MessageBox.Show("Агент удален!");
                    Manager.MainFrame.GoBack();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }
        private void SalesHistory_Click(object sender, RoutedEventArgs e)
        {
            // Открываем окно и передаем ID текущего агента
            SalesHistoryWindow window = new SalesHistoryWindow(currentAgent.ID);
            window.ShowDialog();
        }
    }
}
