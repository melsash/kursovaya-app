using KursovayaApp.Models;
using KursovayaApp.Services;

namespace KursovayaApp;

public partial class MainPage : ContentPage
{
    private EmployeeService _service = new();

    public MainPage()
    {
        InitializeComponent();
    }

    private async void OnAddEmployeeClicked(object sender, EventArgs e)
    {
        var checkIn = checkInPicker.Date + checkInTime.Time;
        var checkOut = checkOutPicker.Date + checkOutTime.Time;

        if (checkOut <= checkIn)
        {
            await DisplayAlert("Ошибка", "Время ухода должно быть позже времени прихода", "OK");
            return;
        }

        if (string.IsNullOrWhiteSpace(nameEntry.Text))
        {
            await DisplayAlert("Ошибка", "Введите имя сотрудника", "OK");
            return;
        }

        double rate = 0;

        if (!double.TryParse(rateEntry.Text, out rate))
        {
            await DisplayAlert("Ошибка", "Введите корректную почасовую ставку", "OK");
            return;
        }

        if (rate <= 0)
        {
            await DisplayAlert("Ошибка", "Ставка должна быть больше 0", "OK");
            return;
        }

        var employee = new Employee
        {
            Name = nameEntry.Text,
            CheckIn = checkIn,
            CheckOut = checkOut,
            HourlyRate = rate
        };

        _service.AddEmployee(employee);

        employeeList.ItemsSource = null;
        employeeList.ItemsSource = _service.Employees;

        nameEntry.Text = string.Empty;
        rateEntry.Text = string.Empty;

        totalHoursLabel.Text =
            $"Общее количество часов: {_service.GetTotalWorkedHours():F2}";

        totalSalaryLabel.Text =
            $"Общая сумма выплат: {_service.GetTotalSalary():F2} ₸";
    }

    
    private void OnDeleteEmployeeClicked(object sender, EventArgs e)
    {
        var button = sender as Button;
        var employee = button?.CommandParameter as Employee;

        if (employee != null)
        {
            _service.Employees.Remove(employee);

            employeeList.ItemsSource = null;
            employeeList.ItemsSource = _service.Employees;

            totalHoursLabel.Text =
                $"Общее количество часов: {_service.GetTotalWorkedHours():F2}";

            totalSalaryLabel.Text =
                $"Общая сумма выплат: {_service.GetTotalSalary():F2} ₸";
        }
    }
}