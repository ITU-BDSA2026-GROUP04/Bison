//Testing and ensuring that the UI works as intended (renders correctly accordingly)
//Using Playwright as mentioned in slides (click buttons, fill data, follow links etc.)
//Help guide to page from Medium.com (Guide to Playwright UI testing)
//OB used as alias for ObservationBox 

using System;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using System.Threading.Tasks;

namespace Bison.Web.UI.Test;

[TestFixture]
public class UITest : PageTest
{
   private const string baseUrl = "http://localhost:5273"; 

   [Test]
   public async Task OBVisibilityTest()//Hidden when logged out, and visible when logged in/authenticated
    {
        
        await Page.GotoAsync(baseUrl);
        var OB = Page.Locator(".observationbox"); //ObservationBox element

        //When logged out, the observationBox must be hidden
        await Page.GotoAsync(baseUrl);
        await Expect(OB).ToBeHiddenAsync();

        //Creating/registering and logging in a temporary user 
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