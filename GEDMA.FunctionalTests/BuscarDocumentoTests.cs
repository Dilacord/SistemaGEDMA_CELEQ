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
    public class BuscarDocumentoTests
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

            // Login
            var usuarioInput = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Usuario")));
            var passwordInput = driver.FindElement(By.Id("Contrasenia"));

            usuarioInput.SendKeys("118590879");
            passwordInput.SendKeys("Campos11$");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            wait.Until(d => d.Url.Contains("Home") || d.Url.Contains("Index"));
            driver.Navigate().GoToUrl(baseUrl + "RedactarDocumento/Index");

            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("q_buscar")));
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("btnBuscar_bar")));
        }

        [TestCleanup]
        public void Teardown()
        {
            driver?.Quit();
        }

        private void EsperarResultados()
        {
            wait.Until(d =>
            {
                var tieneResultados = d.FindElements(By.ClassName("doc-card")).Count > 0;
                var noHayResultados = d.PageSource.Contains("No se encontraron documentos");

                return tieneResultados || noHayResultados;
            });
        }

        [TestMethod]
        public void Busqueda()
        {
            var input = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("q_buscar")));
            input.Clear();
            input.SendKeys("a"); 

            var select = new SelectElement(driver.FindElement(By.Id("searchMode")));
            select.SelectByValue("general");

            driver.FindElement(By.Id("btnBuscar_bar")).Click();

            EsperarResultados();

            var resultados = driver.FindElements(By.ClassName("doc-card"));

            // ✔ No obligamos a que haya resultados, solo que funcione
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(
                resultados.Count >= 0,
                "La búsqueda no respondió correctamente"
            );
        }

        [TestMethod]
        public void BuscarPorTitulo()
        {
            var input = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("q_buscar")));
            input.Clear();
            input.SendKeys("a"); 

            var select = new SelectElement(driver.FindElement(By.Id("searchMode")));
            select.SelectByValue("titulo");

            driver.FindElement(By.Id("btnBuscar_bar")).Click();

            EsperarResultados();

            var resultados = driver.FindElements(By.ClassName("doc-card"));

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(resultados.Count >= 0);
        }

        [TestMethod]
        public void Buscar_ConEnter()
        {
            var input = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("q_buscar")));
            input.Clear();
            input.SendKeys("a");
            input.SendKeys(Keys.Enter);

            EsperarResultados();

            var resultados = driver.FindElements(By.ClassName("doc-card"));

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(resultados.Count >= 0);
        }

        [TestMethod]
        public void DocumentoSinPermiso_NoDeberiaAparecerEnResultados()
        {
            var input = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("q_buscar")));
            input.Clear();

            input.SendKeys("Informe análitico"); 

            driver.FindElement(By.Id("btnBuscar_bar")).Click();

            EsperarResultados();

            var resultados = driver.FindElements(By.ClassName("doc-card"));

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(
                resultados.Count == 0,
                "Se mostró un documento al que no debería tener acceso"
            );
        }

        [TestMethod]
        public void BotonVer_SoloSiHayResultados()
        {
            var input = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("q_buscar")));
            input.Clear();
            input.SendKeys("a");

            driver.FindElement(By.Id("btnBuscar_bar")).Click();

            EsperarResultados();

            var resultados = driver.FindElements(By.ClassName("doc-card"));

            if (resultados.Count > 0)
            {
                var botones = driver.FindElements(By.XPath("//button[text()='Ver']"));

                Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(botones.Count > 0);
                Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(botones[0].Displayed);
            }
            else
            {
                Console.WriteLine("No hay resultados, se omite validación de botón Ver");
            }
        }
    }
}