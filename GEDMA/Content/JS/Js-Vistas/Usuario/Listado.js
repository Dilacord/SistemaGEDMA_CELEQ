$(document).ready(function () {
    ObtenerUsuarios();
});

function ObtenerUsuarios() {
    let url = ObtenerUrl("urlObtenerUsuarios");

    AjaxCall(url, '', 'POST').done(function (response) {
        $("#divUsuarios").dxDataGrid({
            dataSource: response,
            filterRow: {
                visible: true,
                applyFilter: "auto"
            },
            showBorders: true,
            wordWrapEnabled: true,
            columns: [
                {
                    dataField: "Nombre",
                    caption: "Nombre",
                    alignment: "center",
                },
                {
                    dataField: "Cedula",
                    caption: "Cédula",
                    alignment: "center"
                },
                {
                    dataField: "Correo",
                    caption: "Correo",
                    alignment: "center"
                },
                {
                    dataField: "Estado",
                    caption: "Estado",
                    alignment: "center"
                },
                {
                    width: 100,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        $('<a />').addClass('btn btn-primary')
                            .text('Editar')
                            .width(80)
                            .on('dxclick', function () {
                                let url = ObtenerUrl('urlEditar');
                                window.location.href = url.replace('__id__', options.data.UsuarioId);
                            })
                            .appendTo(container);
                    }
                },
                {
                    width: 100,
                    alignment: 'center',
                    cellTemplate: function (container, options) {
                        let textoBoton = options.data.Estado == 'Habilitado' ? 'Inhabilitar' : 'Habilitar'
                        $('<a />').addClass('btn btn-danger button-group-item')
                            .text(textoBoton)
                            .width(80)
                            .on('dxclick', function () {
                                ActualizarEstado(options.data.UsuarioId, textoBoton);
                            })
                            .appendTo(container);
                    }
                }
            ],
            showColumnLines: true,
            showRowLines: true,
            paging: {
                pageSize: 10
            }
        });
    });
}

function ActualizarEstado(idUsuario, accion) {
    let datos = {
        idUsuario: idUsuario,
        accion: accion
    };

    let url = ObtenerUrl("urlActualizarEstado");

    AjaxCall(url, JSON.stringify(datos), 'POST').done(function (response) {
        window.location.href = ObtenerUrl("urlListaUsuarios");
    });
}