//C# source file
//Testing and ensuring that the UI works as intended (renders correctly, responds to user, etc.)
//Test: Window renders corresponding to whether the user is logged in or not (thereby ensuring authenticated users can post)
//Using Playwright as mentioned in slides (click buttons, fill data, follow links etc.)
//Help guide to page from Medium.com (Guide to Playwright UI testing)
//OB used as alias for ObservationBox :)

using System;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Bison.Web.UI.Test;

[TestFixture]
public class UITest : PageTest
{
   private const string baseUrl = "http://localhost:5273"; //Our localhost url hardcoded

    [Test]
   public async Task OBVisibilityTest()//Hidden when logged out, and visible when logged in/authenticated
    {
        
        await Page.GotoAsync(baseUrl);
        var OB = Page.Locator(".observationbox"); //ObservationBox element

        //When logged out, the observationBox must be hidden
        await Page.GotoAsync(baseUrl);
        await Expect(OB).ToBeHiddenAsync();

        //Creating a temporary  user (just for this test) and logging that one in; instead of using test user; issues due to seeding
        //Registering a new user
        var temporaryEmail = $"tempUser{Guid.NewGuid():N}@temp.com";
        const string temporaryPassword = "Temp!01";

        await Page.GotoAsync($"{baseUrl}/Identity/Account/Register");
        await Page.FillAsync("#Input_Email", temporaryEmail);
        await Page.FillAsync("#Input_Password", temporaryPassword);

        //Check confirm password input field -> then fill   
        var confirmPasswordInput = Page.Locator("#Input_ConfirmPassword");
        if (await confirmPasswordInput.CountAsync() > 0)
        {
            await confirmPasswordInput.FillAsync(temporaryPassword);
        }

        await Page.ClickAsync("button[type='submit']"); //Click the Log in button to log

        //When logged in, the observationBox must be visible
        await Page.GotoAsync(baseUrl);
        await Assertions.Expect(OB).ToBeVisibleAsync();

    }
    }

/* Issue with running inside VSCode; due to Dev Kit Tool extension injectcs own target file
instead: 

To run test:

running through local terminal:

cd ~/Bison-2/src/Bison.Web
dotnet run --urls "http://localhost:5273"

in other terminal: use dotnet test (when in Bison.UI.Test directory)

*/

//Installed chromium

/*With PLaywright
        using var playwright = await Playwright.CreateAsync(); 
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions 
        { 
            Headless = false //or true? not sure yet, but false atm now -> to see the browser window
         });

         var page = await browser.NewPageAsync();
         var OB = page.Locator(".observationbox"); //

        //When logged out, the observationBox must be hidden
        await page.GotoAsync(baseUrl);
        await Assertions.Expect(OB).ToBeHiddenAsync();

        //Able to log in and thereby be an authenticated user
        await page.GotoAsync(baseUrl + "/Identity/Account/Login");
        await page.FillAsync("#Input_Email", "test@test.com");
        await page.FillAsync("#Input_Password", "test01"); //Fill Log in form with test credentials
        await page.ClickAsync("button[type='Log in']"); //Click the Log in button to log

        //When logged in, the observationBox must be visible
        await page.GotoAsync(baseUrl);
        await Assertions.Expect(OB).ToBeVisibleAsync();
        */

        /*
        //Able to log in and thereby be an authenticated user
        await Page.GotoAsync($"{baseUrl} + /Identity/Account/Login");
        await Page.FillAsync("#Input_Email", "test@test.com");
        await Page.FillAsync("#Input_Password", "test01"); //Fill Log in form with test credentials
        await Page.ClickAsync("button[type='submit']"); //Click the Log in button to log

       
        //From login page to homepage
        await Page.WaitForURLAsync(url => !url.Contains("/Identity/Account/Login"));
        */
