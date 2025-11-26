using Microsoft.Playwright;

namespace ReqnrollExercises.Pages;

public class ResultsPage
{
    private readonly IPage _page;

    public ResultsPage(IPage page)
    {
        _page = page;
    }

    public void Open()
    {
        throw new InvalidOperationException("The results page cannot be opened directly.");
    }

    public ILocator SearchResultItems => _page.Locator("#searchResults li.searchResultItem");

    public async Task<int> GetNumberOfResultsAsync() => await SearchResultItems.CountAsync();

    public async Task<Book> GetFirstResultAsync()
    {
        var count = await GetNumberOfResultsAsync();
        if (count == 0)
            throw new Exception("No search results found.");

        var firstResultItem = SearchResultItems.Nth(0);

        var book = new Book
        {
            Title = await firstResultItem.Locator("h3[itemprop='name'] a").TextContentAsync() ?? "",
            Author = await firstResultItem.Locator("span[itemprop='author'] a").TextContentAsync() ?? ""
        };

        return book;
    }

    public class Book
    {
        public string Title { get; set; } = "";
        public string Author { get; set; } = "";
    }
}