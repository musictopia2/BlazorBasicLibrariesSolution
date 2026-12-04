namespace BasicBlazorLibrary.Components.NavigationMenus;
public partial class MenuModal
{
    [Parameter]
    public string BackgroundColor { get; set; } = cc1.Black.ToWebColor;
    [Parameter]
    public string TextColor { get; set; } = cc1.White.ToWebColor;
    [Parameter]
    public string FontSize { get; set; } = "1.5rem";
    [Parameter]
    public string ItemHeight { get; set; } = ""; //needed to help me make sure i click correct one on phone.
    [Parameter]
    public string Height { get; set; } = "300px";
    [Parameter]
    public string Width { get; set; } = "50vmin";
    [Parameter]
    public BasicList<MenuItem> MenuList { get; set; } = new();
    private async Task ClickMenuAsync(MenuItem menu)
    {
        await ClosePopupAsync();
        menu.Clicked.Invoke();
    }
    private string GetMainStyle()
    {
        // Allow for the popup's 10px margins and 2px padding on each edge.
        return $"font-size: {FontSize}; color: {TextColor}; justify-content: center; white-space: nowrap; "
            + "max-height: calc(100vh - 24px); max-height: calc(100dvh - 24px); "
            + "overflow-y: auto; overscroll-behavior-y: contain; touch-action: pan-y pinch-zoom;";
    }
}