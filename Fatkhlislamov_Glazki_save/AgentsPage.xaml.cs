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

        // Переменные точь-в-точь как у друга
        private List<Agent> _filteredAgents;
        private int pageSize = 10;
        private int currentPage = 1;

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

            //-ПОИСК
            string searchText = TBSearch?.Text?.Trim().ToLower() ?? "";
            if (!string.IsNullOrEmpty(searchText))
            {
                agents = agents.Where(a =>
                    (!string.IsNullOrWhiteSpace(a.Title) && a.Title.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrWhiteSpace(a.Email) && a.Email.ToLower().Contains(searchText)) ||
                    (!string.IsNullOrWhiteSpace(a.Phone) && a.Phone.ToLower().Contains(searchText))
                );
            }

            //-ФИЛЬТРАЦИЯ
            if (CBFiltr?.SelectedIndex > 0 && CBFiltr.SelectedItem is ComboBoxItem selectedType)
            {
                string typeName = selectedType.Content?.ToString() ?? "";
                if (!string.IsNullOrEmpty(typeName))
                {
                    agents = agents.Where(a => a.AgentType != null && a.AgentType.Title == typeName);
                }
            }

            //---
            // СОРТИРОВКА CBSort
            if (CBSort.SelectedIndex == 1) agents = agents.OrderBy(a => a.Title);
            if (CBSort.SelectedIndex == 2) agents = agents.OrderByDescending(a => a.Title);
            if (CBSort.SelectedIndex == 3) agents = agents.OrderBy(a => a.Discount);
            if (CBSort.SelectedIndex == 4) agents = agents.OrderByDescending(a => a.Discount);
            if (CBSort.SelectedIndex == 5) agents = agents.OrderBy(a => a.Priority);
            if (CBSort.SelectedIndex == 6) agents = agents.OrderByDescending(a => a.Priority);
            //---

            // Сохраняем в переменную друга и вызываем его метод
            _filteredAgents = agents.ToList();
            currentPage = 1;
            ChangePage();
        }

        // МЕТОД ДРУГА
        private void ChangePage()
        {
            if (_filteredAgents == null) return;

            PageListBox.Items.Clear();

            int totalPages = (_filteredAgents.Count + pageSize - 1) / pageSize;

            for (int i = 1; i <= totalPages; i++)
            {
                PageListBox.Items.Add(i);
            }

            PageListBox.SelectedItem = currentPage;

            var agentsPage = _filteredAgents.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();
            AgentListView.ItemsSource = agentsPage;
        }

        // КНОПКИ И СОБЫТИЯ ДРУГА
        private void LeftDirButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                ChangePage();
            }
        }

        private void RightDirButton_Click(object sender, RoutedEventArgs e)
        {
            int totalPages = (_filteredAgents.Count + pageSize - 1) / pageSize;
            if (currentPage < totalPages)
            {
                currentPage++;
                ChangePage();
            }
        }

        private void PageListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PageListBox.SelectedItem is int page && page != currentPage)
            {
                currentPage = page;
                ChangePage();
            }
        }

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e) => ApplyFilters();
        private void CBSort_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
        private void CBFiltr_SelectionChanged(object sender, SelectionChangedEventArgs e) => ApplyFilters();
    }
}
