var InitApp = function () {

    var datatable = {
        accounts: {
            object: null,
            options: {
                ajax: {
                    url: `/cajero/libro-diario/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                order: [[0, "desc"]],
                columns: [
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Cod. Usuario",
                        data: "code"
                    },
                    {
                        title: "Usuario",
                        data: "user"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            var url = `/cajero/libro-diario/detalle/${data.id}`.proto().parseURL();
                            var url2 = `/cajero/libro-diario/reporte/${data.id}`.proto().parseURL();
                            return `<a href=${url} data-object="${data.proto().encode()}" class="btn btn-info m-btn btn-sm m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Detalle </a>`
                                + ` <a target="_blank" href=${url2} class="btn btn-brand m-btn btn-sm m-btn--icon" title="Reporte"><i class="la la-print"></i> Reporte </a>`;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                incomes = 0;
                outcomes = 0;
                total = 0;

                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#create-form").validate({
                submitHandler: function (form) {
                    mApp.block("#create-modal .modal-content");

                    form.submit();

                    //$.ajax({
                    //    url: $(e).attr("action"),
                    //    type: "POST",
                    //    data: $(e).serialize()
                    //}).done(function () {
                    //    $(".modal").modal("hide");
                    //    $(".m-alert").addClass("m--hide");
                    //    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    //    datatable.accounts.reload();
                    //    form.create.clear();
                    //}).fail(function (error) {
                    //    if (error.responseText !== null && error.responseText !== "") $("#create-form-alert-txt").html(error.responseText);
                    //    else $("#create-form-alert-txt").html(_app.constants.ajax.message.error);

                    //    $("#create-form-alert").removeClass("m--hide").show();
                    //}).always(function () {
                    //    mApp.unblock("#create-modal .modal-content");
                    //});
                }
            }),
            clear: function () {
                form.create.object.resetForm();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.accounts.reload();
            });
        }

    };

    var datepicker = {
        init: function () {
            $("#Date").datepicker();

            $('#create-modal').on('hidden.bs.modal', function () {
                $('#Date').datepicker('setDate', 'today');
            });
        }
    };

    return {
        init: function () {
            datatable.accounts.init();
            datepicker.init();
        }
    };
}();

$(function () {
    InitApp.init();
});