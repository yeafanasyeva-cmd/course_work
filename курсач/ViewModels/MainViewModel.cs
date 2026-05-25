using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using курсач.Models;
using курсач.Services;

namespace курсач.ViewModels
{
    class MainViewModel : INotifyPropertyChanged
    {
        private DatabaseAdapter adapter;
        private User currentUser;

        private ObservableCollection<Warehouse> warehouses;
        private Warehouse selectedWarehouse;

        private ObservableCollection<Visit> visits;
        private Visit selectedVisit;

        private bool isAdmin;

        public ObservableCollection<Warehouse> Warehouses
        {
            get => warehouses;
            set { warehouses = value; OnPropertyChanged(); }
        }

        public Warehouse SelectedWarehouse
        {
            get => selectedWarehouse;
            set { selectedWarehouse = value; OnPropertyChanged(); OnSelectedWarehouseChanged(); }
        }

        public ObservableCollection<Visit> Visits
        {
            get => visits;
            set { visits = value; OnPropertyChanged(); }
        }

        public Visit SelectedVisit
        {
            get => selectedVisit;
            set { selectedVisit = value; OnPropertyChanged(); }
        }

        public bool IsAdmin
        {
            get => isAdmin;
            set { isAdmin = value; OnPropertyChanged(); }
        }

        public ICommand ApproveCommand { get; }
        public ICommand EditCommand { get; }
        public ICommand DeleteWarehouseCommand { get; }
        public ICommand AddVisitCommand { get; }
        public ICommand DeleteVisitCommand { get; }
        public ICommand LogoutCommand { get; }

        public MainViewModel(DatabaseAdapter adapter, User user)
        {
            this.adapter = adapter;
            this.currentUser = user;
            this.IsAdmin = user.Role == "admin";

            ApproveCommand = new RelayCommand(ApproveWarehouse, () => SelectedWarehouse != null && SelectedWarehouse.Status == "pending");
            EditCommand = new RelayCommand(EditWarehouse, () => SelectedWarehouse != null);
            DeleteWarehouseCommand = new RelayCommand(DeleteWarehouse, () => SelectedWarehouse != null);
            AddVisitCommand = new RelayCommand(AddVisit);
            DeleteVisitCommand = new RelayCommand(DeleteVisit, () => SelectedVisit != null);
            LogoutCommand = new RelayCommand(Logout);

            LoadData();
        }

        private void LoadData()
        {
            var allWarehouses = adapter.GetAllWarehouses();
            Warehouses = new ObservableCollection<Warehouse>(allWarehouses);
            Visits = new ObservableCollection<Visit>(adapter.GetAllVisits());
        }

        private void OnSelectedWarehouseChanged()
        {
            (ApproveCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (EditCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DeleteWarehouseCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        private void ApproveWarehouse()
        {
            if (SelectedWarehouse != null && SelectedWarehouse.Status == "pending")
            {
                adapter.ApproveWarehouse(SelectedWarehouse.Number);
                LoadData();
                MessageBox.Show("Помещение успешно одобрено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void EditWarehouse()
        {
            var dialog = new Views.WarehouseDialog(SelectedWarehouse, false);
            if (dialog.ShowDialog() == true)
            {
                adapter.UpdateWarehouse(dialog.ResultWarehouse);
                LoadData();
                MessageBox.Show("Информация о помещении успешно изменена", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteWarehouse()
        {
            if (MessageBox.Show("Удалить выбранное помещение?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                adapter.DeleteWarehouse(SelectedWarehouse.Number);
                LoadData();
                MessageBox.Show("Помещение успешно удалено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void AddVisit()
        {
            var dialog = new Views.VisitDialog();
            if (dialog.ShowDialog() == true)
            {
                adapter.AddVisit(dialog.ResultVisit);
                LoadData();
                MessageBox.Show("Посещение успешно добавлено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void DeleteVisit()
        {
            if (MessageBox.Show("Удалить выбранное посещение?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                adapter.DeleteVisit(SelectedVisit.VisitID);
                LoadData();
                MessageBox.Show("Посещение удалено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Logout()
        {
            Application.Current.Windows[0]?.Close();
            var loginWindow = new Views.LoginWindow();
            loginWindow.Show();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }

    public class RelayCommand : ICommand
    {
        private Action execute;
        private Func<bool> canExecute;

        public RelayCommand(Action execute, Func<bool> canExecute = null)
        {
            this.execute = execute;
            this.canExecute = canExecute;
        }

        public event EventHandler CanExecuteChanged;

        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }

        public bool CanExecute(object parameter)
        {
            return canExecute == null || canExecute();
        }

        public void Execute(object parameter)
        {
            execute();
        }
    }
}
