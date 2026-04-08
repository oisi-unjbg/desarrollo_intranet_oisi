var InitApp = function () {

    var datatable = {
        report: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/administrador/estados-financieros/get".proto().parseURL(),
                data: function (data) {
                    data.search = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Reporte",
                        data: "name"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var url = `/administrador/estados-financieros/editar/${data.id}`.proto().parseURL();

                            var template = `<a href="${url}" class="btn btn-info btn-sm m-btn m-btn--icon btn-centers" title=""><i class="la la-edit"></i> Editar</a> `;
                            template += "<button ";
                            template += "class='btn btn-danger btn-delete ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-trash'></i></button>";

                            return template;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);


                $('#data-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");

                    swal({
                        title: "¿Está seguro?",
                        text: "El estado financiero será eliminada.",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: ("/administrador/estados-financieros/eliminar").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        datatable.report.object.ajax.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El registro ha sido eliminado",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (e) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Error al eliminar el registro."
                                        });
                                    }
                                });
                            });
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });
                });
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