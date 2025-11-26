using Microsoft.Playwright;
using Reqnroll;

namespace ReqnrollExercises.Support;

[Binding]
public class BrowserContext
{
    private readonly ScenarioContext _scenarioContext;
    private readonly IReqnrollOutputHelper _outputHelper;
    
    public BrowserContext(
        ScenarioContext scenarioContext, 
        IReqnrollOutputHelper outputHelper)
    {
        _scenarioContext = scenarioContext;
        _outputHelper = outputHelper;
    }
    
    public IPage Page
    {
        get => _scenarioContext.Get<IPage>("Page");
        private set => _scenarioContext.Set(value, "Page");
    }
    
    [BeforeScenario]
    public async Task BeforeScenario()
    {
        var context = await Hooks.Browser.NewContextAsync();
        Page = await context.NewPageAsync();
    }
    
    [AfterScenario]
    public async Task AfterScenario()
    {
        if (_scenarioContext.ContainsKey("Page"))
        {
            await Page.Context.CloseAsync();
        }
    }
}