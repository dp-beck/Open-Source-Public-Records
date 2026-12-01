using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using MudBlazor;
using Shared.Dtos;
using WebClient.Services;

namespace WebClient.Pages
{
    public partial class Home()
    {
        private IEnumerable<ResourceDto>? Resources;
        private bool _isLoading = true;
        private bool _enableHeaderToggle = true;
        private string? _searchString;
        
        [Inject]
        public IResourcesService? ResourcesService { get; set; }
        [Inject]
        public NavigationManager? NavigationManager { get; set; }
        [Inject]
        public IJSRuntime? Js { get; set; }
        
        // quick filter - filter globally across multiple columns with the same input
        private Func<ResourceDto, bool> _quickFilter => x =>
        {
            if (string.IsNullOrWhiteSpace(_searchString))
                return true;

            if (x.Name.Contains(_searchString, StringComparison.OrdinalIgnoreCase))
                return true;
            
            if (x.CountryName.Contains(_searchString, StringComparison.OrdinalIgnoreCase))
                return true;
            
            if (x.StateName.Contains(_searchString, StringComparison.OrdinalIgnoreCase))
                return true;
            
            if (x.CountyName.Contains(_searchString, StringComparison.OrdinalIgnoreCase))
                return true;
            
             if (x.ResourceType.Contains(_searchString, StringComparison.OrdinalIgnoreCase))
                 return true;
             
            return false;
        };
        
        protected override async Task OnInitializedAsync()
        {
            Resources = await ResourcesService.GetAllResourcesAsync();
            _isLoading = false;
        }

        private void OnRowClickAsync(DataGridRowClickEventArgs<ResourceDto> args)
        {
            Js.InvokeVoidAsync("window.open", args.Item.Url);
        }
    }
}