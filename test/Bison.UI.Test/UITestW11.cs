//C# source file
//Testing and ensuring that the UI works as intended (renders correctly, responds to user, etc.)
//Test: Window renders corresponding to whether the user is logged in or not (thereby ensuring authenticated users can post)
//Using Playwright as mentioned in slides (click buttons, fill data, follow links etc.)
//Help guide to page from Medium.com (Guide to Playwright UI testing and another Medium source for understanding Axe Accessibility)
//OB used as alias for ObservationBox :)


using Microsoft.Playwright;
using Playwright.Axe;

public class UITestW11
{
   private const string baseUrl = "http://localhost:5273"; //Our localhost url hardcoded

    [Test]
   public async task OBVisibilityTest()//Hidden when logged out, and visible when logged in/authenticated
    {
        
        using var playwright = await Playwright.CreateAsync(); 
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions 
        { 
            Headless = false //or true? not sure yet, but false atm now -> to see the browser window
         });

         var page = await browser.NewPageAsync();
         var OB = page.Locator(".observationBox"); //

        //When logged out, the observationBox must be hidden
        await page.GotoAsync(baseUrl);
        await Assertions.Expect(OB).HiddenAsync();

        //Axe accessibility checks(do if necessary, but on hold atm)?


        //When logged in, the observationBox must be visible
        await page.GotoAsync(baseUrl);
        await Assertions.Expect(OB).VisibleAsync();

    }

}
