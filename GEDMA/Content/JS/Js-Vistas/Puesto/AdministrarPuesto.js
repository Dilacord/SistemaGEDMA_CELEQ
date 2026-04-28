$(document).ready(function () {
    // Inicializar Select2 para el select múltiple de roles
    if ($.fn.select2) {
        $('#ddlRoles').select2({
            placeholder: "Seleccione los roles",
            allowClear: false,
            width: '100%'
        });
    } else {
        console.warn("Select2 no está cargado");
    }
});

function GuardarPuesto() {
    let rolesSeleccionados = VerifiqueRolesSeleccionados();

    if (rolesSeleccionados) {
        // Si hay roles seleccionados, enviar el formulario
        $('form').submit();
    } else {
        // Mostrar mensaje de error
        if (typeof alertas_mensajes_sweet === 'function') {
            alertas_mensajes_sweet("Debe seleccionar al menos un rol.", "alert", "warning");
        } else {
            alert("Debe seleccionar al menos un rol.");
        }
    }
}

function VerifiqueRolesSeleccionados() {
    let roles = $("#ddlRoles").val();
    return roles != null && roles.length > 0;
}

// Función para seleccionar todos los roles
function SeleccionarTodosLosRoles() {
    if ($('#ddlRoles option').length > 0) {
        $('#ddlRoles option').prop('selected', true);
        $('#ddlRoles').trigger('change');
    }
}


// Función para deseleccionar todos los roles
function DeseleccionarTodosLosRoles() {
    $('#ddlRoles option').prop('selected', false);
    $('#ddlRoles').trigger('change');
}

// Función para limpiar la selección (alias de DeseleccionarTodosLosRoles)
function LimpiarSeleccionRoles() {
    DeseleccionarTodosLosRoles();
}