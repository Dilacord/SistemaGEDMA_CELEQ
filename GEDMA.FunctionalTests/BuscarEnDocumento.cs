using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Reflection;
using ExpectedConditions = SeleniumExtras.WaitHelpers.ExpectedConditions;

namespace GEDMA.FunctionalTests
{
    [TestClass]
    public class BuscarEnDocumento
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private string baseUrl = "https://localhost:44329/";

        [TestInitialize]
        public void Setup()
        {
            var options = new ChromeOptions();
            options.AddArgument("--ignore-certificate-errors");
            options.AddArgument("--allow-insecure-localhost");

            driver = new ChromeDriver(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), options);
            driver.Manage().Window.Maximize();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(30));

            driver.Navigate().GoToUrl(baseUrl);

            var usuarioInput = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Usuario")));
            var passwordInput = driver.FindElement(By.Id("Contrasenia"));

            usuarioInput.SendKeys("118590879");
            passwordInput.SendKeys("Campos11$");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            wait.Until(d => d.Url.Contains("Home") || d.Url.Contains("Index"));
            driver.Navigate().GoToUrl(baseUrl + "RedactarDocumento/Index");

            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentos")));
        }

        [TestCleanup]
        public void Teardown()
        {
            driver?.Quit();
        }

        [TestMethod]
        public void PrevisualizarParaBuscar()
        {
            wait.Until(d => d.FindElements(By.XPath("//a[normalize-space()='Previsualizar']")).Count > 0);

            var botonPreview = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("//a[normalize-space()='Previsualizar']")));

            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].scrollIntoView(true);", botonPreview);
            ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", botonPreview);

            wait.Until(d =>
            {
                var modal = d.FindElements(By.Id("documentPreviewModal")).FirstOrDefault();
                var modalVisible = modal != null && modal.Displayed;
                var openedTab = d.WindowHandles.Count > 1;
                return modalVisible || openedTab;
            });

            var handles = driver.WindowHandles;
            if (handles.Count > 1)
            {
                driver.SwitchTo().Window(handles[handles.Count - 1]);
                Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(
                    driver.Url.Contains("/DocumentoPreview/PreviewFile/"),
                    "La nueva pestaña no cargó la previsualización del documento."
                );
                driver.Close();
                driver.SwitchTo().Window(handles[0]);
                return;
            }

            var iframe = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("documentPreviewIframe")));
            var waitPreview = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
            waitPreview.Until(d =>
            {
                var src = iframe.GetAttribute("src");
                return !string.IsNullOrWhiteSpace(src) && src.Contains("/DocumentoPreview/PreviewFile/");
            });

            var iframeSrc = iframe.GetAttribute("src");
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(
                !string.IsNullOrWhiteSpace(iframeSrc) && iframeSrc.Contains("/DocumentoPreview/PreviewFile/"),
                "El iframe no cargó la previsualización del documento."
            );
        }
    }
}
