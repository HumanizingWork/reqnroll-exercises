using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Playwright;
using ReqnrollExercises.Pages;
using ReqnrollExercises.Support;
using Reqnroll;
using Reqnroll.Assist;

namespace ReqnrollExercises.StepDefinitions
{
    [Binding]
    public class OpenLibrarySteps
    {
        private readonly IReqnrollOutputHelper _outputHelper;
        private readonly BrowserContext _browserContext;
        private readonly AdvancedSearchPage _advancedSearchPage;
        private readonly ResultsPage _resultsPage;

        public OpenLibrarySteps(IReqnrollOutputHelper outputHelper, BrowserContext browserContext)
        {
            _outputHelper = outputHelper;
            _browserContext = browserContext;
            _advancedSearchPage = new AdvancedSearchPage(_browserContext.Page);
            _resultsPage = new ResultsPage(_browserContext.Page);
        }

        [When(@"I do an advanced search with Title ""(.*)""")]
        public async Task WhenIDoAnAdvancedSearchWithTitle(string query)
        {
            await _advancedSearchPage.OpenAsync();
            await _advancedSearchPage.TitleField.FillAsync(query);
            await _advancedSearchPage.SearchButton.ClickAsync();
        }

        [Then(@"the only result should be:")]
        public async Task ThenTheOnlyResultShouldBe(Table table)
        {
            var count = await _resultsPage.GetNumberOfResultsAsync();
            count.Should().Be(1);
    
            var expectedBook = table.CreateInstance<ResultsPage.Book>();
            var actualBook = await _resultsPage.GetFirstResultAsync();
    
            // Don't worry about case or subtitle when matching the title
            actualBook.Title.Should().StartWithEquivalentOf(expectedBook.Title);
            actualBook.Author.Should().BeEquivalentTo(expectedBook.Author);
        }
    }
}