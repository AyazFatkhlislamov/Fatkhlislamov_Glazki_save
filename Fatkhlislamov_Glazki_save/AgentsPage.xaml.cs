using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Fatkhlislamov_Glazki_save
{
    public partial class AgentsPage : Page
    {
        private List<Agent> _allAgents = new List<Agent>();

        public AgentsPage()
        {
            InitializeComponent();
            CBSort.SelectedIndex = 0;   
            LoadAgentTypesFilter();    
            UpdateAgentList();        
        }

        private void LoadAgentTypesFilter()
        {
            try
            {
                var types = FatkhlislamovEntities.GetContext().AgentType.OrderBy(t => t.Title).ToList();

                CBFiltr.Items.Clear();
                CBFiltr.Items.Add(new ComboBoxItem { Content = "Все типы" });

                foreach (var type in types)
                {
                    CBFiltr.Items.Add(new ComboBoxItem { Content = type.Title });
                }

                CBFiltr.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки типов агентов:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void UpdateAgentList()
        {
            try
            {
                _allAgents = FatkhlislamovEntities.GetContext().Agent.Include(a => a.AgentType).Include(a => a.ProductSale).ToList();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки агентов:\n" + ex.Message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void ApplyFilters()
        {
            if (_allAgents == null) return;
            IEnumerable<Agent> agents = _allAgents;
            string searchText = TBSearch?.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(searchText))
            {
                agents = agents.Where(a =>
                    (!string.IsNullOrWhiteSpace(a.Title) && a.Title.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrWhiteSpace(a.Email) && a.Email.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrWhiteSpace(a.Phone) && a.Phone.ToLower().Contains(searchText))
                );
            }

            if (CBFiltr?.SelectedIndex > 0 && CBFiltr.SelectedItem is ComboBoxItem selectedType)
            {
                string typeName = selectedType.Content?.ToString() ?? "";
                if (!string.IsNullOrEmpty(typeName))
                {
                    agents = agents.Where(a => a.AgentType != null && a.AgentType.Title == typeName);
                }
            }

            string sortValue = (CBSort?.SelectedItem as TextBlock)?.Text ?? "";

            switch (sortValue)
            {
                case "наименование по возрастанию":
                    agents = agents.OrderBy(a => a.Title);
                    break;
                case "наименование по убыванию":
                    agents = agents.OrderByDescending(a => a.Title);
                    break;
                case "скидка по возрастанию":
                    agents = agents.OrderBy(a => a.Discount);
                    break;
                case "скидка по убыванию":
                    agents = agents.OrderByDescending(a => a.Discount);
                    break;
                case "приоритет по возрастанию":
                    agents = agents.OrderBy(a => a.Priority);
                    break;
                case "приоритет по убыванию":
                    agents = agents.OrderByDescending(a => a.Priority);
                    break;
            }

            var resultList = agents.ToList();
            AgentListView.ItemsSource = resultList;

        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CBSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void CBFiltr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }
    }
}