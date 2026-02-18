using G2DH.UI.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;

namespace G2DH.UI.Components
{
    public abstract class MainLayoutShellBase : LayoutComponentBase
    {
        [Inject]
        protected IStringLocalizer<MainLayoutShell> StringLocalizer { get; set; }

        [Inject]
        protected ThemeManager ThemeManager { get; set; }

        protected string LogoSrc = "_content/G2DH.UI.Components/img/layout/logo_G2.svg";
        protected string test = typeof(MainLayoutShell).FullName;
    }
}
