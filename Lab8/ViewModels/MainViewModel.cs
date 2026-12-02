using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab8.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace Lab8.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {

        [ObservableProperty]
        private Employee? foundEmployee;

        [ObservableProperty]
        private ObservableCollection<Employee> employees;

        private readonly Task _loadData;
        public MainViewModel()
        {
            _loadData = LoadData();
        }
        private async Task LoadData()
        {
            //assign your Employees collection to display the list of all employees. Ask your database access for the list!
        }

        [RelayCommand]
        void Search(string sin)
        {
            //first, validate the SIN, make sure it is a 9-digit number.
            //then, ask the database to find a matching record given the incoming SIN value
            //place the returned Employee record into the FoundEmployee property.
        }

    }
}
