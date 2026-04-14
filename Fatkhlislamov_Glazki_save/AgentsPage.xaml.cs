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
        private List<Agent> _filteredAgents;
        private int pageSize = 10;
        private int currentPage = 1;

        public AgentsPage()
        {
            InitializeComponent();
            CBSort.SelectedIndex = 0;
            CBFiltr.SelectedIndex = 0;
            UpdateAgents();
        }

        private void UpdateAgents()
        {
            var currentAgent = FatkhlislamovEntities.GetContext().Agent.ToList();

            if (CBSort.SelectedIndex == 1)
            {
                currentAgent = currentAgent.OrderBy(a => a.Title).ToList();
            }
            if (CBSort.SelectedIndex == 2)
            {
                currentAgent = currentAgent.OrderByDescending(a => a.Title).ToList();
            }
            if (CBSort.SelectedIndex == 3)
            {
                currentAgent = currentAgent.OrderBy(a => a.Discount).ToList();
            }
            if (CBSort.SelectedIndex == 4)
            {
                currentAgent = currentAgent.OrderByDescending(a => a.Discount).ToList();
            }
            if (CBSort.SelectedIndex == 5)
            {
                currentAgent = currentAgent.OrderBy(a => a.Priority).ToList();
            }
            if (CBSort.SelectedIndex == 6)
            {
                currentAgent = currentAgent.OrderByDescending(a => a.Priority).ToList();
            }

            if (CBFiltr.SelectedIndex == 1)
            {
                currentAgent = currentAgent.Where(a => a.AgentType.Title == "ЗАО").ToList();
            }
            if (CBFiltr.SelectedIndex == 2)
            {
                currentAgent = currentAgent.Where(a => a.AgentType.Title == "МКК").ToList();
            }
            if (CBFiltr.SelectedIndex == 3)
            {
                currentAgent = currentAgent.Where(a => a.AgentType.Title == "МФО").ToList();
            }
            if (CBFiltr.SelectedIndex == 4)
            {
                currentAgent = currentAgent.Where(a => a.AgentType.Title == "ОАО").ToList();
            }
            if (CBFiltr.SelectedIndex == 5)
            {
                currentAgent = currentAgent.Where(a => a.AgentType.Title == "ООО").ToList();
            }
            if (CBFiltr.SelectedIndex == 6)
            {
                currentAgent = currentAgent.Where(a => a.AgentType.Title == "ПАО").ToList();
            }

            string digits = new string(TBSearch.Text.Where(char.IsDigit).ToArray());

            currentAgent = currentAgent
            .Where(a =>
                a.Title.ToLower().Contains(TBSearch.Text.ToLower()) ||
                (!string.IsNullOrEmpty(digits) && new string(a.Phone.Where(char.IsDigit).ToArray()).Contains(digits)) ||
                (a.Email != null && a.Email.ToLower().Contains(TBSearch.Text.ToLower()))
                )
            .ToList();

            _filteredAgents = currentAgent;
            currentPage = 1;
            ChangePage();
        }

        private void ChangePage()
        {
            PageListBox.Items.Clear();

            int totalPages = (_filteredAgents.Count + pageSize - 1) / pageSize;
            if (totalPages == 0) totalPages = 1;

            for (int i = 1; i <= totalPages; i++)
            {
                PageListBox.Items.Add(i);
            }

            PageListBox.SelectedItem = currentPage;

            var agentsPage = _filteredAgents.Skip((currentPage - 1) * pageSize).Take(pageSize).ToList();

            AgentListView.ItemsSource = agentsPage;
        }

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

        private void TBSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateAgents();
        }

        private void CBSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAgents();
        }

        private void CBFiltr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateAgents();
        }

        private void EditButton_Click(object sender, RoutedEventArgs e)
        {
            Agent selected = (sender as Button).DataContext as Agent;

            if (selected != null)
            {
                Manager.MainFrame.Navigate(new AddEditPage(selected));
            }
        }

        private void AddButton_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                FatkhlislamovEntities.GetContext().ChangeTracker.Entries().ToList().ForEach(p => p.Reload());
                UpdateAgents();
            }
        }
        private void ChangePriorityButton_Click(object sender, RoutedEventArgs e)
        {
            var selectedAgents = AgentListView.SelectedItems.Cast<Agent>().ToList();
            int maxPriority = selectedAgents.Max(a => a.Priority);
            PriorityWindow window = new PriorityWindow(maxPriority);

            if (window.ShowDialog() == true)
            {
                int newPriority = window.NewPriority;
                foreach (Agent agent in selectedAgents)
                {
                    agent.Priority = newPriority;
                    AgentPriorityHistory history = new AgentPriorityHistory
                    {
                        AgentID = agent.ID,
                        ChangeDate = DateTime.Now,
                        PriorityValue = newPriority
                    };
                    FatkhlislamovEntities.GetContext().AgentPriorityHistory.Add(history);
                }
                FatkhlislamovEntities.GetContext().SaveChanges();
                UpdateAgents();
                MessageBox.Show("Приоритет изменен");
                AgentListView.SelectedItems.Clear();
            }
        }

        private void AgentsListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (AgentListView.SelectedItems.Count >= 2)
                ChangePriorityButton.Visibility = Visibility.Visible;
            else
                ChangePriorityButton.Visibility = Visibility.Collapsed;
        }
    }
}
