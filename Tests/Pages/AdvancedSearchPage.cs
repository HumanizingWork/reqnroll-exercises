using Microsoft.Playwright;

namespace ReqnrollExercises.Pages;

public class AdvancedSearchPage
{
    private readonly IPage _page;

    public AdvancedSearchPage(IPage page)
    {
        _page = page;
    }

    public async Task OpenAsync()
    {
        await _page.GotoAsync("https://openlibrary.org/advancedsearch");
    }

    public ILocator TitleField => _page.Locator("#qtop-title");

    public ILocator SearchButton => _page.Locator("#contentBody form button[type='submit']");
}