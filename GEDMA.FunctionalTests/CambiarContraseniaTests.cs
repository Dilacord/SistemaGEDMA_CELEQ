using Microsoft.VisualStudio.TestTools.UnitTesting;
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
    public class CambiarContraseniaTests
    {
        private IWebDriver driver;
        private WebDriverWait wait;
        private string baseUrl = "https://localhost:44329/";

        private const string Usuario = "106250644";
        private const string ContraseniaOriginal = "Vmc03lbh!";
        private const string ContraseniaTemporal = "Vmc04lbh!";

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

            usuarioInput.SendKeys(Usuario);
            passwordInput.SendKeys(ContraseniaOriginal);

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            wait.Until(d => d.Url.Contains("Home") || d.Url.Contains("Index"));
        }

        [TestCleanup]
        public void Teardown()
        {
            driver?.Quit();
        }

        private void CambiarPassword(string actual, string nueva)
        {
            driver.Navigate().GoToUrl(baseUrl + "PassRenov/Cambiar");

            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("ContraseniaActual"))).SendKeys(actual);
            driver.FindElement(By.Id("NuevaContrasenia")).SendKeys(nueva);
            driver.FindElement(By.Id("ConfirmarContrasenia")).SendKeys(nueva);
            driver.FindElement(By.CssSelector("input[type='submit']")).Click();

            wait.Until(d => d.Url.Contains("Confirmacion"));
        }

        [TestMethod]
        public void CambiarContrasenia_ConDatosValidos_DeberiaMostrarConfirmacion()
        {
            CambiarPassword(ContraseniaOriginal, ContraseniaTemporal);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(
                driver.FindElement(By.ClassName("alert-success")).Displayed,
                "No se mostró el mensaje de confirmación de cambio de contraseña"
            );

            // Restaurar para que el test sea repetible
            CambiarPassword(ContraseniaTemporal, ContraseniaOriginal);

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(
                driver.FindElement(By.ClassName("alert-success")).Displayed,
                "No se pudo restaurar la contraseña original"
            );
        }
    }
}
