var InitApp = function () {
    var datatable = {
        template: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/administrador/plantillas/ordenes-de-servicio/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Tipo de Orden",
                        data: "type"
                    },
                    {
                        title: "Año",
                        data: "year"
                    },
                    {
                        title: "Mes",
                        data: "month"
                    },
                    {
                        title: "RUC",
                        data: "ruc"
                    },
                    {
                        title: "Periodo",
                        data: "term"
                    },
                    {
                        title: "Número de Orden",
                        data: "orderNumber"
                    },
                    {
                        title: "SIAF",
                        data: "siaf"
                    },
                    {
                        title: "Fecha de Orden",
                        data: "orderDate"
                    },
                    {
                        title: "Monto",
                        data: "orderAmount"
                    },
                    {
                        title: "Proveedor",
                        data: "supplier"
                    },
                    {
                        title: "Descripcion",
                        data: "description"
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
        },
        init: function () {
            this.template.init();
        }
    };
    var modal = {
        create: {
            object: $("#add-form").validate({
                submitHandler: function (form, e) {
                    $("#btnSave").addLoader();
                    e.preventDefault();
                    var formData = new FormData($(form)[0]);
                    $.ajax({
                        url: $(form).attr("action"),
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.template.reload();
                        modal.create.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") {
                            $("#add_form_msg_txt").html(error.responseText);
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                        }
                        else {
                            $("#add_form_msg_txt").html(_app.constants.ajax.message.error);
                            toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        }
                        $("#add_form_msg").removeClass("m--hide").show();
                        $("#btnSave").removeLoader();
                    }).always(function () {

                    });

                    return false;
                }
            }),
            show: function () {
                $("#btnSave").removeLoader();
                $("#addModal").modal("toggle");
            },
            clear: function () {
                $("#btnSave").removeLoader();
                modal.create.object.resetForm();
            },
            events: function () {
                $("#addModal").on("hidden.bs.modal", function () {
                    modal.create.clear();
                });
            }
        },
        init: function () {
            this.create.events();
        }
    };
    var events = {
        init: function () {
            $("#UploadData").on('click', function () {
                modal.create.show();
            });
            $("#DownloadTemplate").on('click', function () {
                modal.create.show();
            });
        }
    }
    return {
        init: function () {
            datatable.init();
            modal.init();
            events.init();
        }
    }
}();

$(function () {
    InitApp.init();
})