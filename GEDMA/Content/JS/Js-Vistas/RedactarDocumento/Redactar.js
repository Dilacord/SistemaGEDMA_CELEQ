$(document).ready(function () {
    CargarSelect2('ddlMachotes');
    CargarSelect2('ddlTipos');
});

function DescargarMachote() {
    let machoteSeleccionado = $("#ddlMachotes").val();

    if (machoteSeleccionado !== "0") {
        $("#machoteDescargado").val(machoteSeleccionado);
        var url = ObtenerUrl('urlDescargar');
        window.location.href = url.replace('__nombre__', machoteSeleccionado);
    }
    else
        alertas_mensajes_sweet("Debe seleccionar un machote válido.", "alert", "warning");
}

function VerifiqueFormatoDocumento() {
    $('#archivo').on('change', function () {
        const archivo = this.files[0];
        if (archivo) {
            const extension = archivo.name.split('.').pop().toLowerCase();
            const permitidas = ["pdf", "doc", "docx", "xls", "xlsx"];

            if (!permitidas.includes(extension)) {
                alertas_mensajes_sweet("Solo se permiten archivos PDF, Word o Excel.", "alert", "warning");
                $(this).val("");
            }
        }
    });
}

function GuardeDocumento() {
    if ($("#txtTitulo").val() !== "") {
        if ($("#txtDescripcion").val() !== "") {
            if ($("#ddlTipos").val() !== "0") {
                if ($('#archivo').val() !== "") {
                    let archivo = $('#archivo')[0].files[0];
                    if (archivo !== null) {
                        if (archivo.name == $("#machoteDescargado").val()) {
                            let formData = new FormData();
                            formData.append("TituloDoc", $("#txtTitulo").val());
                            formData.append("CuerpoDoc", $("#txtDescripcion").val());
                            formData.append("Urgente", $("#urgente").is(":checked"));
                            formData.append("TipoDocumento", $("#ddlTipos").val());
                            formData.append("Archivo", archivo);

                            let url = ObtenerUrl("urlGuardarDocumento");

                            $.ajax({
                                url: url,
                                type: 'POST',
                                data: formData,
                                contentType: false,
                                processData: false,
                                success: function (respuesta) {
                                    window.location.href = ObtenerUrl('urlIndex');
                                }
                            });
                        }
                        else
                            alertas_mensajes_sweet("Debe subir el mismo archivo descargado.", "alert", "warning");
                    }
                    else
                        alertas_mensajes_sweet("Debe subir un documento.", "alert", "warning");
                }
                else
                    alertas_mensajes_sweet("Debe subir un documento.", "alert", "warning");
            }
            else
                alertas_mensajes_sweet("Debe seleccionar un tipo de documento.", "alert", "warning");
        }
        else
            alertas_mensajes_sweet("Debe agregar una descripción del contenido del documento.", "alert", "warning");
    }
    else
        alertas_mensajes_sweet("Debe agregar un título.", "alert", "warning");
}