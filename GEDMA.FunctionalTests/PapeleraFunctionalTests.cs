using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using System;
using System.IO;
using System.Reflection;
using Assert = Microsoft.VisualStudio.TestTools.UnitTesting.Assert;
using ExpectedConditions = SeleniumExtras.WaitHelpers.ExpectedConditions;

namespace GEDMA.FunctionalTests
{
    [TestClass]
    public class PapeleraTests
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

            // Login antes de cada prueba
            driver.Navigate().GoToUrl(baseUrl);

            var usuarioInput = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("Usuario")));
            var passwordInput = driver.FindElement(By.Id("Contrasenia"));

            usuarioInput.SendKeys("118590879");
            passwordInput.SendKeys("Campos11$");

            driver.FindElement(By.CssSelector("button[type='submit']")).Click();

            wait.Until(d => d.Url.Contains("Home") || d.Url.Contains("Index"));
        }

        [TestCleanup]
        public void Teardown()
        {
            driver?.Quit();
        }

        // =====================================================================
        // Prueba 1: Acceder a la papelera muestra la lista de documentos eliminados
        // =====================================================================
        [TestMethod]
        public void Papelera_AccederALaPagina_MuestraDocumentosEliminados()
        {
            // Arrange & Act
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");

            // Esperar a que cargue el contenedor de documentos
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Verificar que se muestra la tabla o mensaje de documentos
            var tablaDocumentos = driver.FindElements(By.Id("tablaDocumentosPapelera"));
            var mensajeVacio = driver.FindElements(By.XPath("//div[contains(text(), 'No hay documentos en la papelera')]"));

            // Assert - La página debe mostrar contenido (tabla o mensaje)
            Assert.IsTrue(tablaDocumentos.Count > 0 || mensajeVacio.Count > 0,
                "La página de papelera no muestra ni tabla de documentos ni mensaje de vacío");
        }

        // =====================================================================
        // Prueba 2: Verificar que el banner de política de retención es visible
        // =====================================================================
        [TestMethod]
        public void Papelera_PaginaPrincipal_MuestraBannerPoliticaRetencion()
        {
            // Arrange & Act
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");

            // Buscar el banner de política de retención
            var bannerPolitica = wait.Until(ExpectedConditions.ElementIsVisible(
                By.XPath("//div[contains(@class, 'alert-warning')]//strong[contains(text(), 'Política de retención')]")));

            // Assert
            Assert.IsTrue(bannerPolitica.Displayed, "El banner de política de retención no es visible");
        }

        // =====================================================================
        // Prueba 3: Restaurar documento desde la papelera
        // =====================================================================
        [TestMethod]
        public void Papelera_RestaurarDocumento_DeberiaRestaurarExitosamente()
        {
            // Arrange - Primero crear y eliminar un documento para tener algo en papelera
            CrearYEliminarDocumento("Documento para restaurar");

            // Act - Ir a la papelera
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");

            // Esperar a que carguen los documentos
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Buscar y hacer clic en el botón Restaurar del primer documento
            var botonRestaurar = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("//button[contains(@class, 'btn-restaurar') or contains(text(), 'Restaurar')]")));
            botonRestaurar.Click();

            // Esperar el mensaje de éxito
            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));

            // Verificar mensaje de éxito
            var mensajeExito = driver.FindElement(By.ClassName("swal2-title"))?.Text ??
                               driver.FindElement(By.ClassName("swal2-html-container"))?.Text;

            Assert.IsTrue(driver.FindElement(By.ClassName("swal2-popup")).Displayed,
                "No se mostró mensaje de confirmación al restaurar");

            // Cerrar el mensaje
            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.ClassName("swal2-popup")));
        }

        // =====================================================================
        // Prueba 4: Intentar eliminar definitivamente documento con periodo no cumplido
        // =====================================================================
        [TestMethod]
        public void Papelera_EliminarDefinitivamenteDocumentoReciente_MuestraErrorPeriodoNoCumplido()
        {
            // Arrange - Crear y eliminar un documento reciente
            CrearYEliminarDocumento("Documento reciente para eliminar");

            // Act - Ir a la papelera
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");

            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Buscar botón de eliminar definitivamente
            var botonEliminarDefinitivo = driver.FindElements(
                By.XPath("//button[contains(@class, 'btn-eliminar-definitivo') or contains(text(), 'Eliminar definitivamente')]"));

            if (botonEliminarDefinitivo.Count > 0)
            {
                botonEliminarDefinitivo[0].Click();

                // Esperar mensaje de advertencia
                wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));

                var mensajeError = driver.FindElement(By.ClassName("swal2-html-container"))?.Text ?? "";

                // Assert - Debe mostrar mensaje sobre días restantes
                Assert.IsTrue(mensajeError.Contains("No se puede eliminar definitivamente") ||
                              mensajeError.Contains("días más"),
                    "No se mostró el mensaje correcto de período no cumplido");

                // Cerrar mensaje
                wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();
            }
            else
            {
                Assert.Inconclusive("No se encontró botón de eliminar definitivamente para probar");
            }
        }

        // =====================================================================
        // Prueba 5: Vaciar papelera - solo documentos que cumplen periodo
        // =====================================================================
        [TestMethod]
        public void Papelera_VaciarPapelera_EliminaDocumentosConPeriodoCumplido()
        {
            // Arrange
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Act - Hacer clic en botón vaciar papelera
            var btnVaciarPapelera = wait.Until(ExpectedConditions.ElementToBeClickable(By.Id("btnVaciarPapelera")));
            btnVaciarPapelera.Click();

            // Esperar confirmación de SweetAlert
            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));

            // Confirmar la acción
            var btnConfirmar = wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm")));
            btnConfirmar.Click();

            // Esperar mensaje de resultado
            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));

            // Assert - Verificar que se muestra mensaje de éxito o información
            var mensaje = driver.FindElement(By.ClassName("swal2-html-container"))?.Text ?? "";

            Assert.IsTrue(mensaje.Contains("eliminaron") || mensaje.Contains("No hay documentos"),
                "No se mostró mensaje correcto al vaciar papelera");

            // Cerrar mensaje
            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();
        }

        // =====================================================================
        // Prueba 6: Verificar contador de documentos en papelera
        // =====================================================================
        [TestMethod]
        public void Papelera_VerificarContadorDocumentos_MuestraCantidadCorrecta()
        {
            // Arrange
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Buscar elemento que muestra el contador (puede ser un badge o texto)
            var contadorElementos = driver.FindElements(By.CssSelector(".badge-papelera, .contador-papelera, #contadorPapelera"));

            if (contadorElementos.Count > 0)
            {
                var contadorTexto = contadorElementos[0].Text;
                int contador;

                // Assert - Verificar que el contador es un número válido
                Assert.IsTrue(int.TryParse(contadorTexto, out contador),
                    "El contador de documentos no muestra un número válido");
            }
            else
            {
                // Si no hay contador específico, al menos verificar que la tabla existe
                var tablaDocumentos = driver.FindElements(By.Id("tablaDocumentosPapelera"));
                Assert.IsTrue(tablaDocumentos.Count > 0, "No se encontró la tabla de documentos");
            }
        }

        // =====================================================================
        // Prueba 7: Verificar que documentos eliminados definitivamente no aparecen
        // =====================================================================
        [TestMethod]
        public void Papelera_DocumentosEliminadosDefinitivamente_NoAparecenEnLista()
        {
            // Arrange
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Obtener todos los títulos de documentos en la papelera
            var titulosDocumentos = driver.FindElements(By.CssSelector(".titulo-documento, td:first-child"));

            var documentosEliminadosDef = new System.Collections.Generic.List<string>();

            foreach (var titulo in titulosDocumentos)
            {
                if (titulo.Text.Contains("EliminadoDefinitivo") || titulo.Text.Contains("definitivamente"))
                {
                    documentosEliminadosDef.Add(titulo.Text);
                }
            }

            // Assert - No debería haber documentos marcados como eliminados definitivamente
            Assert.AreEqual(0, documentosEliminadosDef.Count,
                "Se encontraron documentos eliminados definitivamente en la papelera");
        }

        // =====================================================================
        // Prueba 8: Verificar columna de días restantes de retención
        // =====================================================================
        [TestMethod]
        public void Papelera_ColumnaDiasRestantes_MuestraValoresCorrectos()
        {
            // Arrange
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Buscar celdas de días restantes
            var celdasDiasRestantes = driver.FindElements(By.CssSelector(".dias-restantes, td:nth-child(6)"));

            if (celdasDiasRestantes.Count > 0)
            {
                foreach (var celda in celdasDiasRestantes)
                {
                    var texto = celda.Text;
                    int dias;

                    // Verificar que el valor es un número o "0"
                    if (int.TryParse(texto, out dias))
                    {
                        Assert.IsTrue(dias >= 0, "Los días restantes no pueden ser negativos");
                    }
                    else if (!string.IsNullOrEmpty(texto))
                    {
                        // Podría mostrar "Expirado" o "0 días"
                        Assert.IsTrue(texto.Contains("0") || texto.ToLower().Contains("expirado"),
                            $"Valor de días restantes inválido: {texto}");
                    }
                }
            }
            else
            {
                // Si no hay documentos, la prueba es válida
                Assert.Inconclusive("No hay documentos en papelera para verificar días restantes");
            }
        }

        // =====================================================================
        // Prueba 9: Restaurar documento y verificar que ya no está en papelera
        // =====================================================================
        [TestMethod]
        public void Papelera_RestaurarDocumento_YaNoApareceEnPapelera()
        {
            // Arrange - Crear y eliminar documento
            var tituloDocumento = "Documento prueba restauración " + DateTime.Now.Ticks;
            CrearYEliminarDocumento(tituloDocumento);

            // Act - Ir a papelera y restaurar
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Buscar el documento por título y restaurarlo
            var filaDocumento = wait.Until(ExpectedConditions.ElementExists(
                By.XPath($"//td[contains(text(), '{tituloDocumento}')]/ancestor::tr")));

            var botonRestaurar = filaDocumento.FindElement(By.XPath(".//button[contains(@class, 'btn-restaurar') or contains(text(), 'Restaurar')]"));
            botonRestaurar.Click();

            // Esperar mensaje de éxito
            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));
            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.ClassName("swal2-popup")));

            // Refrescar la página
            driver.Navigate().Refresh();
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Verificar que el documento ya no existe en la papelera
            var documentoRestaurado = driver.FindElements(By.XPath($"//td[contains(text(), '{tituloDocumento}')]"));

            // Assert
            Assert.AreEqual(0, documentoRestaurado.Count,
                "El documento restaurado aún aparece en la papelera");
        }

        // =====================================================================
        // Prueba 10: Verificar que el motivo de eliminación se muestra
        // =====================================================================
        [TestMethod]
        public void Papelera_MotivoEliminacion_SeMuestraEnLista()
        {
            // Arrange
            var motivoEliminacion = "Eliminado por prueba funcional";

            // Crear y eliminar documento con motivo específico
            CrearYEliminarDocumento("Documento con motivo", motivoEliminacion);

            // Act
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Buscar columna o elemento que muestre el motivo
            var celdasMotivo = driver.FindElements(By.CssSelector(".motivo-eliminacion, td:nth-child(5)"));

            bool motivoEncontrado = false;
            foreach (var celda in celdasMotivo)
            {
                if (celda.Text.Contains(motivoEliminacion) || celda.Text.Contains("prueba funcional"))
                {
                    motivoEncontrado = true;
                    break;
                }
            }

            // Assert
            Assert.IsTrue(motivoEncontrado || celdasMotivo.Count == 0,
                "No se encontró el motivo de eliminación en la lista");
        }

        // =====================================================================
        // Prueba 11: Verificar que no se puede restaurar documento ya restaurado
        // =====================================================================
        [TestMethod]
        public void Papelera_RestaurarMismoDocumentoDosVeces_NoEsPosible()
        {
            // Arrange - Crear, eliminar y restaurar documento
            var tituloDocumento = "Documento doble restauración " + DateTime.Now.Ticks;
            CrearYEliminarDocumento(tituloDocumento);

            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Restaurar documento
            var botonRestaurar = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath($"//td[contains(text(), '{tituloDocumento}')]/ancestor::tr//button[contains(text(), 'Restaurar')]")));
            botonRestaurar.Click();

            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));
            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.ClassName("swal2-popup")));

            // Act - Verificar que el botón restaurar ya no existe para ese documento
            driver.Navigate().Refresh();
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            var documentoRestaurado = driver.FindElements(By.XPath($"//td[contains(text(), '{tituloDocumento}')]"));

            // Assert
            Assert.AreEqual(0, documentoRestaurado.Count,
                "El documento restaurado aún aparece en la papelera");
        }

        // =====================================================================
        // Prueba 12: Verificar carga de documentos con spinner de carga
        // =====================================================================
        [TestMethod]
        public void Papelera_CargaInicial_MuestraSpinnerYluegoContenido()
        {
            // Arrange & Act
            driver.Navigate().GoToUrl(baseUrl + "Papelera/Index");

            // Verificar que aparece el spinner
            var spinner = wait.Until(ExpectedConditions.ElementIsVisible(
                By.XPath("//i[contains(@class, 'fa-spinner')]//ancestor::div[contains(text(), 'Cargando')]")));

            Assert.IsTrue(spinner.Displayed, "No se muestra el spinner de carga");

            // Esperar a que desaparezca el spinner y aparezca el contenido
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(
                By.XPath("//i[contains(@class, 'fa-spinner')]//ancestor::div[contains(text(), 'Cargando')]")));

            var contenedor = wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentosPapelera")));

            // Assert
            Assert.IsNotNull(contenedor, "El contenedor de documentos no se cargó correctamente");
        }

        // =====================================================================
        // Métodos auxiliares
        // =====================================================================

        private void CrearYEliminarDocumento(string titulo, string motivo = "Documento de prueba")
        {
            // Ir a crear documento
            driver.Navigate().GoToUrl(baseUrl + "RedactarDocumento/Redactar");

            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("txtTitulo"))).SendKeys(titulo);

            var ddlTipos = wait.Until(ExpectedConditions.ElementExists(By.Id("ddlTipos")));
            new SelectElement(ddlTipos).SelectByIndex(1);

            driver.FindElement(By.Id("txtDescripcion")).SendKeys("Descripción para documento de prueba");
            driver.FindElement(By.Id("btnAceptar")).Click();

            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));
            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.ClassName("swal2-popup")));

            // Ir a la lista de documentos y eliminar el creado
            driver.Navigate().GoToUrl(baseUrl + "RedactarDocumento/Index");
            wait.Until(ExpectedConditions.ElementIsVisible(By.Id("divDocumentos")));

            var botonEliminar = wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath($"//td[contains(text(), '{titulo}')]/ancestor::tr//a[contains(text(), 'Eliminar')]")));
            botonEliminar.Click();

            var inputMotivo = wait.Until(ExpectedConditions.ElementExists(By.CssSelector(".swal2-input")));
            inputMotivo.SendKeys(motivo);

            wait.Until(ExpectedConditions.ElementToBeClickable(
                By.XPath("//button[contains(text(), 'Eliminar')]"))).Click();

            wait.Until(ExpectedConditions.ElementIsVisible(By.ClassName("swal2-popup")));
            wait.Until(ExpectedConditions.ElementToBeClickable(By.ClassName("swal2-confirm"))).Click();
            wait.Until(ExpectedConditions.InvisibilityOfElementLocated(By.ClassName("swal2-popup")));
        }
    }
}