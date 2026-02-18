using Microsoft.AspNetCore.Components;
using MudBlazor;
using MudBlazor.Utilities;
using System.Text.Json.Nodes;

namespace G2DH.UI.Services
{
    /// <summary>
    /// Represents a manager used to change the theme selection within
    /// a Blazor application.
    /// </summary>
    public class ThemeManager
    {

        #region Properties

        /// <summary>
        /// The current theme.
        /// </summary>
        public MudTheme Theme { get; }

        /// <summary>
        /// The current color palettes available.
        /// </summary>
        public PaletteLight[] Palettes { get; }

        /// <summary>
        /// The cascading value source.
        /// This handle is responsible for notifying components when the <see cref="MudTheme"/> changes.
        /// See: https://learn.microsoft.com/en-us/aspnet/core/blazor/components/cascading-values-and-parameters?view=aspnetcore-8.0
        /// </summary>
        public CascadingValueSource<MudTheme> CascadingValueSource { get; }

        #endregion

        #region Events

        /// <summary>
        /// Event fired when the <see cref="Theme"/> property changes.
        /// </summary>
        public event EventHandler<MudTheme> ThemeChanged;

        #endregion

        #region Constructors

        /// <summary>
        /// Constructs a <see cref="ThemeManager"/> with the given <see cref="ColorPalette"/>(s).
        /// </summary>
        /// <param name="palettes">The set of color palettes.</param>
        /// <exception cref="ArgumentException"></exception>
        public ThemeManager(PaletteLight[] palettes)
            : this(palettes, themeIndex: 0)
        {
        }

        /// <summary>
        /// Constructs a <see cref="ThemeManager"/> with the given <see cref="ColorPalette"/>(s)
        /// and the default theme index.
        /// </summary>
        /// <param name="palettes">The set of color palettes.</param>
        /// <param name="themeIndex">The default theme index.</param>
        /// <exception cref="ArgumentException"></exception>
        public ThemeManager(PaletteLight[] palettes, int themeIndex)
        {
            ArgumentNullException.ThrowIfNull(palettes, nameof(palettes));

            if (themeIndex < 0 || themeIndex >= palettes.Length)
            {
                throw new ArgumentException("Palette index out of range.");
            }

            Palettes = palettes;

            Theme = new MudTheme()
            {
                PaletteLight = Palettes[themeIndex]
            };

            CascadingValueSource = new CascadingValueSource<MudTheme>(value: Theme, isFixed: false);
        }

        #endregion

        #region Actions

        /// <summary>
        /// Sets the current <see cref="ColorPalette"/>.
        /// </summary>
        /// <param name="palette">The color palette requested.</param>
        /// <returns>The asynchronous operation.</returns>
        public async Task SetPaletteAsync(PaletteLight palette)
        {
            var index = Array.IndexOf(Palettes, palette);

            await SetPaletteAsync(index);
        }

        /// <summary>
        /// Sets the current <see cref="ColorPalette"/>.
        /// </summary>
        /// <param name="index">The color palette index requested.</param>
        /// <returns>The asynchronous operation.</returns>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public async Task SetPaletteAsync(int index)
        {
            if (index < 0 || index >= Palettes.Length)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            Theme.PaletteLight = Palettes[index];
            ThemeChanged?.Invoke(this, Theme);

            await CascadingValueSource.NotifyChangedAsync(Theme);
        }

        #endregion

        public static PaletteLight[] GetPalettes()
        {
            var filePath = Path.Combine(AppContext.BaseDirectory, "Resources", "G2Theme.json");
            JsonNode themes = GetThemeFromFile(filePath);

            var paletteProps = typeof(PaletteLight).GetProperties();
            var palettes = themes["palettes"].AsArray().Select(p =>
            {
                var palette = new PaletteLight();

                foreach (var prop in paletteProps)
                {
                    var value = p[prop.Name]?.GetValue<string>();

                    if (value is not null)
                    {
                        if (prop.PropertyType == typeof(MudColor))
                        {
                            prop.SetValue(palette, new MudColor(value));
                        }
                        else
                        {
                            prop.SetValue(palette, value);
                        }
                    }
                }

                return palette;
            }).ToArray();

            return palettes;
        }

        private static JsonNode GetThemeFromFile(string filePath)
        {
            using var stream = File.OpenRead(filePath);
            return JsonNode.Parse(stream);
        }
    }
}
