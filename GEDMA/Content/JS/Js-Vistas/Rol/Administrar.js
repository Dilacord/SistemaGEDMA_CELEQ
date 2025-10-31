$(document).ready(function () {
    CargarSelect2('ddlUnidades');
    $('#ddlPermisos').select2({
        placeholder: "Seleccione los permisos",
        allowClear: false,
    });
});

function CrearRol() {
    let esUnidadValida = VerifiqueUnidadSeleccionada();
    if (esUnidadValida) {
        let permisosSeleccionados = VerifiquePermisosSeleccionados();
        if (permisosSeleccionados)
            $('form').submit();
        else
            alertas_mensajes_sweet("Debe seleccionar al menos un permiso.", "alert", "warning");
    }
    else
        alertas_mensajes_sweet("Debe seleccionar una unidad.", "alert", "warning");
}

function VerifiquePermisosSeleccionados() {
    let permisos = $("#ddlPermisos").val();
    return permisos.length != 0 ? true : false;
}

function VerifiqueUnidadSeleccionada() {
    let unidad = $("#ddlUnidades").val();
    return unidad != 0 ? true : false;
}