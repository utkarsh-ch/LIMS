using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Hosting;
using NCLims.Data;

namespace NCLims.App.Shared
{
    public partial class AppBar
    {
        [Inject] public IWebHostEnvironment WebHostEnvironment { get; set; }

        [CascadingParameter] private Task<AuthenticationState> AuthenticationStateTask { get; set; }
        [Parameter] public EventCallback OnMenuToggleEventCallback { get; set; }
        [Parameter] public string PageBreadCrumb { get; set; } = "Home";
        [Parameter] public string PageTitle { get; set; } = "Page Title";

        public List<string> Breadcrumbs { get; set; }

        public void UpdateLayoutBreadcrumb(List<string> breadcrumbs)
        {
            Breadcrumbs = breadcrumbs;
            StateHasChanged();
        }

        private string GetDatabaseClass => $"{_env.EnvironmentName.ToLower()} title";

        private string GetUserName()
        {
            var authState = AuthenticationStateTask.Result;
            var user = authState.User;

            return user.Identity?.Name;
        }

        private string GetUserProfileTitle()
        {
            return $@"Manage your account...{Environment.NewLine}{GetUserName()}";
        }

        private RenderFragment RenderHostEnvironmentDisplay => builder =>
        {
            if (_env.EnvironmentName == "Production") return;
            builder.OpenElement(0, "span");
            builder.AddAttribute(1, "class", GetDatabaseClass);
            builder.AddContent(2, $"{_env.EnvironmentName}-{_ctxFactory.DatabaseName}");
            builder.CloseElement();
        };
        private void OnIdentityClick(MouseEventArgs args)
        {
            NavigationManager.NavigateTo("Identity/Account/Manage", true);
        }
        private void OnLogout()
        {
            NavigationManager.NavigateTo("Identity/Account/Login", true);
        }
        private async Task RaiseMenuToggleEventAsync(MouseEventArgs args)
        {
            if (OnMenuToggleEventCallback.HasDelegate)
            {
                await OnMenuToggleEventCallback.InvokeAsync(null);
            }
        }
    }
}
