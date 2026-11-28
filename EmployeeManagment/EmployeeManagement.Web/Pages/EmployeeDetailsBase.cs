using EmployeeManagement.Models;
using EmployeeManagement.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;

namespace EmployeeManagement.Web.Pages
{
    public class EmployeeDetailsBase : ComponentBase
    {
        public Employee? Employee { get; set; }

        [Inject]
        public IEmployeeService EmployeeService { get; set; } = default!;

        [Inject]
        public IJSRuntime JSRuntime { get; set; } = default!;

        [Inject]
        public NavigationManager NavigationManager { get; set; } = default!;

        [Parameter]
        public string Id { get; set; } = string.Empty;

        public bool IsLoading { get; set; } = true;

        public string? ErrorMessage { get; set; }

        protected override async Task OnInitializedAsync()
        {
            try
            {
                var idValue = string.IsNullOrWhiteSpace(Id) ? "1" : Id;

                if (!int.TryParse(idValue, out var employeeId))
                {
                    ErrorMessage = "Identifiant d'employé invalide.";
                    return;
                }

                Employee = await EmployeeService.GetEmployee(employeeId);
            }
            catch (Exception exception)
            {
                ErrorMessage = exception.Message;
            }
            finally
            {
                IsLoading = false;
            }
        }

        public async Task DeleteEmployeeAsync()
        {
            if (Employee == null)
            {
                return;
            }

            ErrorMessage = null;

            var confirmed = await JSRuntime.InvokeAsync<bool>("confirm",
                $"Supprimer {Employee.FirstName} {Employee.LastName} ?");

            if (!confirmed)
            {
                return;
            }

            try
            {
                await EmployeeService.DeleteEmployee(Employee.EmployeeId);
                NavigationManager.NavigateTo(
                    $"/EmployeeList?message={Uri.EscapeDataString("Employé supprimé")}");
            }
            catch (Exception exception)
            {
                ErrorMessage = exception.Message;
            }
        }
    }
}
