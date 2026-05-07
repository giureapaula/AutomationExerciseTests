using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using NUnit.Framework.Legacy;
using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace AutomationExerciseTests
{
    [Parallelizable(ParallelScope.Self)]
    [TestFixture]
    public class Tests : PageTest
    {
        // Email unic pentru a evita eroarea "Email already exists"
        private string emailTest = $"alexandra.qa.{DateTime.Now.Ticks}@exemplu.com";

        // Metodă pentru a închide cookies rapid
        private async Task HandleCookies()
        {
            var cookieButton = Page.Locator(".fc-button.fc-cta-consent.fc-primary-button");
            if (await cookieButton.IsVisibleAsync()) await cookieButton.ClickAsync();
        }

        [Test]
        public async Task Test1_RegisterUser()
        {
            await Page.GotoAsync("https://automationexercise.com/");
            await HandleCookies();
            await Page.Locator("a[href='/login']").ClickAsync();
            await Page.Locator("input[data-qa='signup-name']").FillAsync("Alexandra Test");
            await Page.Locator("input[data-qa='signup-email']").FillAsync(emailTest);
            await Page.Locator("button[data-qa='signup-button']").ClickAsync();
            await Expect(Page.Locator("#id_gender2")).ToBeVisibleAsync();
            await Page.Locator("#id_gender2").CheckAsync();
            await Page.Locator("input[data-qa='password']").FillAsync("Parola123!");
            await Page.Locator("input[data-qa='first_name']").FillAsync("Alexandra");
            await Page.Locator("input[data-qa='last_name']").FillAsync("Test");
            await Page.Locator("input[data-qa='address']").FillAsync("Strada Test nr 1");
            await Page.Locator("select[data-qa='country']").SelectOptionAsync(new[] { "United States" });
            await Page.Locator("input[data-qa='state']").FillAsync("New York");
            await Page.Locator("input[data-qa='city']").FillAsync("NYC");
            await Page.Locator("input[data-qa='zipcode']").FillAsync("10001");
            await Page.Locator("input[data-qa='mobile_number']").FillAsync("0712345678");
            await Page.Locator("button[data-qa='create-account']").ClickAsync();
            await Expect(Page.Locator("b:has-text('Account Created!')")).ToBeVisibleAsync();
            await Page.Locator("[data-qa='continue-button']").ClickAsync();
        }

        [Test]
        public async Task Test2_LoginUserWithCorrectEmail()
        {
            await Page.GotoAsync("https://automationexercise.com/");
            await HandleCookies();
            await Page.Locator("a[href='/login']").ClickAsync();
            await Page.Locator("[data-qa='login-email']").FillAsync(emailTest);
            await Page.Locator("[data-qa='login-password']").FillAsync("Parola123!");
            await Page.Locator("[data-qa='login-button']").ClickAsync();
            await Expect(Page.Locator("text=Logged in as")).ToBeVisibleAsync();
        }

        [Test]
        public async Task Test3_LoginWithIncorrectCredentials()
        {
            await Page.GotoAsync("https://automationexercise.com/");
            await HandleCookies();
            await Page.Locator("a[href='/login']").ClickAsync();
            await Page.Locator("[data-qa='login-email']").FillAsync("nu_exist_cont_999@test.com");
            await Page.Locator("[data-qa='login-password']").FillAsync("parola_gresita");
            await Page.Locator("[data-qa='login-button']").ClickAsync();
            await Expect(Page.Locator("text=your email or password is incorrect!")).ToBeVisibleAsync();
        }

        [Test]
        public async Task Test6_ContactUsForm()
        {
            await Page.GotoAsync("https://automationexercise.com/contact_us");
            await HandleCookies();
            await Page.Locator("[data-qa='name']").FillAsync("Alexandra Test");
            await Page.Locator("[data-qa='email']").FillAsync(emailTest);
            await Page.Locator("[data-qa='subject']").FillAsync("Test");
            await Page.Locator("[data-qa='message']").FillAsync("Mesaj de test.");
            Page.Dialog += (_, dialog) => dialog.AcceptAsync();
            await Page.Locator("[data-qa='submit-button']").ClickAsync(new LocatorClickOptions { Force = true });
            await Expect(Page.Locator(".status.alert.alert-success")).ToBeVisibleAsync();
        }

        [Test]
        public async Task Test8_VerifyProductDetailPage()
        {
            await Page.GotoAsync("https://automationexercise.com/products");
            await HandleCookies();
            await Page.Locator(".choose a").First.ClickAsync();
            await Expect(Page).ToHaveURLAsync(new Regex("/product_details"));
            await Expect(Page.Locator(".product-information h2").First).ToBeVisibleAsync();
            await Expect(Page.Locator("text=Category:").First).ToBeVisibleAsync();
            await Expect(Page.Locator("span:has-text('Rs.')").First).ToBeVisibleAsync();
            await Expect(Page.Locator("text=Availability:").First).ToBeVisibleAsync();
        }

        [Test]
        public async Task Test9_SearchProduct()
        {
            await Page.GotoAsync("https://automationexercise.com/products");
            await HandleCookies();
            await Page.Locator("#search_product").FillAsync("tshirt");
            await Page.Locator("#submit_search").ClickAsync();
            await Expect(Page.Locator("text=SEARCHED PRODUCTS")).ToBeVisibleAsync();
            var productCount = await Page.Locator(".single-products").CountAsync();
            ClassicAssert.IsTrue(productCount > 0);
        }

        [Test]
        public async Task Test12_AddProductsInCart()
        {
            await Page.GotoAsync("https://automationexercise.com/products");
            await HandleCookies();
            await Page.Locator(".productinfo .add-to-cart").First.ClickAsync();
            await Page.Locator("button:has-text('Continue Shopping')").ClickAsync();
            await Page.Locator(".productinfo .add-to-cart").Nth(1).ClickAsync();
            await Page.Locator("u:has-text('View Cart')").ClickAsync();
            await Expect(Page.Locator("tbody tr")).ToHaveCountAsync(2);
        }

        [Test]
        public async Task Test17_RemoveProductsFromCart()
        {
            await Page.GotoAsync("https://automationexercise.com/");
            await HandleCookies();
            await Page.Locator(".productinfo .add-to-cart").First.ClickAsync();
            await Page.Locator("u:has-text('View Cart')").ClickAsync();
            await Expect(Page).ToHaveURLAsync(new Regex("/view_cart"));
            await Page.Locator(".cart_quantity_delete").ClickAsync();
            await Expect(Page.Locator("text=Cart is empty!")).ToBeVisibleAsync();
        }

        [Test]
        public async Task Test21_AddReviewOnProduct()
        {
            await Page.GotoAsync("https://automationexercise.com/products");
            await HandleCookies();

            // 1. Mergem la detalii produs
            await Page.Locator(".choose a").First.ClickAsync();

            // 2. Scroll până la formular (asigură interacțiunea)
            await Page.Locator("#name").ScrollIntoViewIfNeededAsync();

            // 3. Completăm datele
            await Page.Locator("#name").FillAsync("Alexandra QA");
            await Page.Locator("#email").FillAsync(emailTest);
            await Page.Locator("#review").FillAsync("Produs excelent, testat automatizat!");

            // 4. Force Click pe Submit (evită blocarea de către reclame)
            await Page.Locator("#button-review").ClickAsync(new LocatorClickOptions { Force = true });

            // 5. Verificăm mesajul de succes stabil
            await Expect(Page.Locator("text=Thank you for your review.")).ToBeVisibleAsync();
        }

        [Test]
        public async Task Test25_VerifyScrollUpUsingArrowButton()
        {
            await Page.GotoAsync("https://automationexercise.com/");
            await HandleCookies();
            await Page.EvaluateAsync("window.scrollTo(0, document.body.scrollHeight)");
            await Expect(Page.Locator("text=SUBSCRIPTION")).ToBeVisibleAsync();
            await Page.Locator("#scrollUp").ClickAsync();
            var topText = Page.Locator("text=Full-Fledged practice website for automation engineers").First;
            await Expect(topText).ToBeVisibleAsync();
        }
    }
}