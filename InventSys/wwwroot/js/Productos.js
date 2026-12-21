let datatable;

$(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    datatable = $('#tblProductos').DataTable({
        "language": {
            "lengthMenu": "Mostrar _MENU_ Registros Por Pagina",
            "zeroRecords": "Ningun Registro",
            "info": "Mostrar page _PAGE_ de _PAGES_",
            "infoEmpty": "no hay registros",
            "infoFiltered": "(filtered from _MAX_ total registros)",
            "search": "Buscar",
            "paginate": {
                "first": "Primero",
                "last": "Último",
                "next": "Siguiente",
                "previous": "Anterior"
            }
        },
        "ajax": {
            "url": "/Admin/Productos/ObtenerTodos"
        },
        "columns": [
            {
                "data": "imagenUrl",
                "render": function (data) {
                    if (data) {
                        return `<img src="${data}" alt="Producto" style="height: 50px; width: 50px; object-fit: cover;" class="img-thumbnail" />`;
                    } else {
                        return '<img src="/images/placeholder.png" alt="Sin imagen" style="height: 50px; width: 50px;" class="img-thumbnail" />';
                    }
                }, "width": "10%"
            },
            { "data": "numSerie", "width": "10%" },
            { "data": "descrip", "width": "15%" },
            {
                "data": "precio",
                "render": function (data) {
                    return "$" + parseFloat(data).toFixed(2);
                }, "width": "10%"
            },
            {
                "data": "costo",
                "render": function (data) {
                    return "$" + parseFloat(data).toFixed(2);
                }, "width": "10%"
            },
            { "data": "categoria.nombre", "width": "12%" },
            { "data": "almacen.almacen", "width": "12%" },
            { "data": "marca.marca", "width": "12%" },
            {
                "data": "estado",
                "render": function (data) {
                    if (data == true) {
                        return "Activo";
                    } else {
                        return "Inactivo";
                    }
                }, "width": "10%"
            },
            {
                "data": "id",
                "render": function (data) {
                    return `
                    <div class="text-center">
                        <a href="/Admin/Productos/Actualizar/${data}" class="btn btn-success text-white" style="cursor:pointer; width:70px;">
                            <i class="bi bi-pencil-square"></i> Editar
                        </a>
                        <a onclick=Delete("/Admin/Productos/Eliminar/${data}") class="btn btn-danger text-white" style="cursor:pointer; width:70px;">
                            <i class="bi bi-trash"></i> Eliminar
                        </a>
                    </div>
                    `;
                }, "width": "14%"
            }
        ]
    });
}

function Delete(url) {
    swal({
        title: "¿Estás seguro de eliminar?",
        text: "No podrás recuperar la información",
        icon: "warning",
        buttons: true,
        dangerMode: true
    }).then((borrar) => {
        if (borrar) {
            $.ajax({
                type: 'POST',
                url: url,
                success: function (data) {
                    if (data.success) {
                        toastr.success(data.message);
                        datatable.ajax.reload();
                    } else {
                        toastr.error(data.message);
                    }
                }
            });
        }
    });
}
