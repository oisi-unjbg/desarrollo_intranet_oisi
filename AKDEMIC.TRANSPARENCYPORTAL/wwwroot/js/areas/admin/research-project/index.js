var InitApp = function () {

    var datatable = {
        report: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/administrador/proyectos-investigacion/get".proto().parseURL(),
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
                            var url = `/administrador/proyectos-investigacion/editar/${data.id}`.proto().parseURL();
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
                            text: "El proyecto de investigación será eliminada permanentemente",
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
                                        url: `/administrador/proyectos-investigacion/eliminar/post`.proto().parseURL(),
                                        type: "POST",
                                        data: {
                                            id: id
                                        },
                                        success: function (result) {
                                            datatable.report.reload();
                                            swal({
                                                type: "success",
                                                title: "Completado",
                                                text: "El proyecto de investigación ha sido eliminado con éxito",
                                                confirmButtonText: "Excelente"
                                            });
                                        },
                                        error: function (errormessage) {
                                            swal({
                                                type: "error",
                                                title: "Error",
                                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                                confirmButtonText: "Entendido",
                                                text: "Ocurrió un error al intentar eliminar el proyecto de investigación"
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
                rules: {
                    Hyperlink: {
                        url : true
                    }
                },
                submitHandler: function (formElement, e) {
                    $("#btnCreate").addLoader();
                    e.preventDefault();
                    var formData = new FormData(formElement);

                    $.ajax({
                        type: "POST",
                        url: $(formElement).attr("action"),
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function (e) {
                            window.location.href = "/administrador/proyectos-investigacion/editar/" + e;
                        })
                        .fail(function (e) {
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Aceptar",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            });
                        })
                        .always(function () {
                            $("#btnCreate").removeLoader();
                        })
                }
            });
            $("#createModal").on("hidden.bs.modal",
                function (e) {
                    $("#createForm").validate().resetForm();;
                });
        }
    };

    var events = {
        init: function () {
            $("[name='WithHyperlink']").on("change", function () {
                value = $(this).is(":checked");
                if (value) {
                    $("#hyperlink_div").removeClass("d-none");
                } else {
                    $("#hyperlink_div").addClass("d-none");
                }
            });
        }
    }

    return {
        init: function () {
            datatable.report.init();
            form.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});