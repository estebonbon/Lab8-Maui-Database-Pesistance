using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Lab8.Models;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Lab8.Services;

namespace Lab8.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {

        [ObservableProperty]
        private Employee? foundEmployee;

        [ObservableProperty]
        private ObservableCollection<Employee> employees; //Remember this creates the public feild Employees, becuase of the Observalle Property attribute. It also creates the OnPropertyChanged event for Employees, so that the UI can update when the collection changes.


        private readonly DatabaseService _databaseService; //This will hold the instance of the databaseService, will use dependency injection to get the instance of the databaseService
        private readonly Task _loadData;
        public MainViewModel()
        {
            _loadData = LoadData(); //We cant call awaits inside a constructor
        }

        public MainViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            _loadData = LoadData();
        }
        private async Task LoadData()
        {
            //assign your Employees collection to display the list of all employees. Ask your database access for the list!
            List<Employee> tempEmployees = await _databaseService.GetItems(); //GetItems() is a method in the databaseService that returns a list of all employees in the database

            Employees = new ObservableCollection<Employee>(tempEmployees); //Assign the list of employees to the Employees property, which is an ObservableCollection that will be used to display the list of employees in the UI
            //Converts the list into an observable collectionnext

        }

        [ObservableProperty]
        private string searchSin = string.Empty;

        //[RelayCommand]
        //void Search(string sin)
        [RelayCommand]
        async Task Search(string sin) //We need to use await to retrieve the employee from another method inside the employee model that is async.
        {
            //first, validate the SIN, make sure it is a 9-digit number.
            //then, ask the database to find a matching record given the incoming SIN value
            //place the returned Employee record into the FoundEmployee property.

            //Vaidate the SIN number, make sure it is a 9-digit number
            if (string.IsNullOrWhiteSpace(sin) || sin.Length != 9 || !sin.All(char.IsDigit)) //Check iif its empty, if its not 9 digits, and if it contains any non-digit characters
            {
                FoundEmployee = null; //If the SIN is invalid, set FoundEmployee to null

                await Shell.Current.DisplayAlertAsync(
                    "Invalid Input",
                    "Please enter a numeric SIN.",
                    "OK");

                return; //Exit the method
            }

            await _loadData; //Wait for the data to load before searching for the employee

            FoundEmployee = await _databaseService.Search(sin); //Search for the employee in the database, and assign the result to FoundEmployee

            SearchSin = string.Empty;

            if (FoundEmployee is null)
            {
                await Shell.Current.DisplayAlertAsync(
                    "No Results",
                    "No matching employee was found.",
                    "OK");
            }
        }

    }
}


//Task represents the work being performed.

//Task<T> represents the work being performed and the type of result it will produce.