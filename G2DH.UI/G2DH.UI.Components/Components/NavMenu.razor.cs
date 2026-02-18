using G2DH.UI.Services;
using Microsoft.AspNetCore.Components;

namespace G2DH.UI.Components
{
    public class NavMenuBase : ComponentBase
    {
        [Inject]
        protected NavManager NavManager { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await NavManager.LoadAsync();

            await base.OnInitializedAsync();
        }
    }
}
