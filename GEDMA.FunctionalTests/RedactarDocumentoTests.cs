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
    public class RedactarDocumentoTests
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
        public void AsignarDocumento_ConDatosValidos()
        {
            wait.Until(driver => driver.FindElements(By.XPath("//a[text()='Asignar documento']")).Count > 0);

            var botonAsignar = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("//a[text()='Asignar documento']")));
            botonAsignar.Click();

            var modal = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("modalAsignar")));
            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(modal.Displayed, "El modal de asignación no se abrió.");

            var ddlUsuarios = wait.Until(ExpectedConditions.ElementExists(By.Id("ddlUsuarios")));
            wait.Until(driver => new SelectElement(ddlUsuarios).Options.Count > 1);
            new SelectElement(ddlUsuarios).SelectByIndex(1);

            var ddlPermisos = driver.FindElement(By.Id("ddlPermisos"));
            wait.Until(driver => new SelectElement(ddlPermisos).Options.Count > 0);
            new SelectElement(ddlPermisos).SelectByIndex(0);

            wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("agregarUsuario"))).Click();

            var botonAceptarModal = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("//div[@class='modal-footer']//button[contains(text(), 'Aceptar')]")));
            botonAceptarModal.Click();

            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.Id("modalAsignar")));
            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));

            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.ClassName("swal2-popup")));
        }

        [TestMethod]
        public void AnularDocumento_ConDocumentoAnulable_DeberiaCambiarEstadoAAnulado()
        {
            wait.Until(driver => driver.FindElements(By.XPath("//a[text()='Anular']")).Count > 0);

            wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[text()='Anular']"))).Click();

            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();

            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));
            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();

            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.ClassName("swal2-popup")));

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(
                driver.FindElements(By.ClassName("swal2-popup")).Count == 0,
                "El documento no fue anulado correctamente"
            );
        }

        [TestMethod]
        public void EliminarDocumento_ConDocumentoEliminable_DeberiaMostrarMensajeExito()
        {
            wait.Until(driver => driver.FindElements(By.XPath("//a[text()='Eliminar']")).Count > 0);

            wait.Until(ExpectedConditions.ElementToBeClickable(By.XPath("//a[text()='Eliminar']"))).Click();

            var inputMotivo = wait.Until(ExpectedConditions.ElementExists(By.CssSelector(".swal2-input")));
            inputMotivo.SendKeys("Documento de prueba para eliminar");

            wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("//button[contains(text(), 'Eliminar')]"))).Click();

            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(
                driver.FindElement(By.ClassName("swal2-popup")).Displayed,
                "No se mostró el mensaje de éxito al eliminar"
            );

            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.ClassName("swal2-popup")));
        }

        [TestMethod]
        public void RedactarDocumento_ConDatosValidos_DeberiaCrearDocumentoExitosamente()
        {
            driver.Navigate().GoToUrl(baseUrl + "RedactarDocumento/Redactar");

            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("txtTitulo"))).SendKeys("Documento de prueba funcional");

            var ddlTipos = wait.Until(ExpectedConditions.ElementExists(By.Id("ddlTipos")));
            new SelectElement(ddlTipos).SelectByIndex(1);

            driver.FindElement(By.Id("txtDescripcion")).SendKeys("Descripción de prueba funcional");

            driver.FindElement(By.Id("btnAceptar")).Click();

            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));

            Microsoft.VisualStudio.TestTools.UnitTesting.Assert.IsTrue(
                driver.FindElement(By.ClassName("swal2-popup")).Displayed,
                "No se mostró confirmación de éxito al guardar el documento"
            );

            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();
        }
    }
}
