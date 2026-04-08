var InitApp = function () {

    var datatable = {
        report: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/administrador/informacion-publica/get".proto().parseURL(),
                data: function (data) {
                    data.search = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Titulo",
                        data: "name"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var url = `/administrador/informacion-publica/editar/${data.id}`.proto().parseURL();
                            var tmp = `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon" title=""><i class="la la-edit"></i> Editar</a>`;
                            tmp += ` <button data-id="${data.id}" class="btn btn-danger btn-sm m-btn m-btn--icon delete" title=""><i class="la la-edit"></i> Eliminar</button>`;
                            return tmp;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table")
                    .on("click", ".delete", function () {
                        var id = $(this).data("id");
                        swal({
                            title: "¿Está seguro?",
                            text: "La información pública será eliminada permanentemente",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Sí, eliminarla",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            cancelButtonText: "Cancelar",
                            showLoaderOnConfirm: true,
                            allowOutsideClick: () => !swal.isLoading(),
                            preConfirm: () => {
                                return new Promise((resolve) => {
                                    $.ajax({
                                        url: `/administrador/informacion-publica/eliminar/post`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            datatable.report.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "La información pública ha sido eliminado con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: "Ocurrió un error al intentar eliminar la información pública"
                                            });
                                        }
                                    });
                                });
                            }
                        });
                    });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        init: function() {
            $("#createForm").validate({
                submitHandler: function (e) {
                    $("#btnCreate").addLoader();
                    e.submit();
                }
            });
            $("#createModal").on("hidden.bs.modal",
                function (e) {
                    $("#createForm").validate().resetForm();;
                });
        }
    };

    return {
        init: function () {
            datatable.report.init();
            form.init();
        }
    };
}();

$(function () {
    InitApp.init();
});