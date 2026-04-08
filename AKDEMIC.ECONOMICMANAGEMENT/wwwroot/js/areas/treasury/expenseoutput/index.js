var InitApp = function () {

    var datatable = {
        expenses: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/tesoreria/salida-gastos/get".proto().parseURL(),
                data: function (data) {
                    data.search = "";
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Centro costo",
                        data: "dependency"
                    },
                    {
                        title: "Usuario",
                        data: "user",
                        oderable: false
                    },
                    {
                        title: "Responsable",
                        data: "name",
                        oderable: false
                    },
                    {
                        title: "Motivo",
                        data: "description",
                        oderable: false
                    },
                    {
                        title: "Fecha",
                        data: "date"
                    },
                    {
                        title: "Monto",
                        data: "amount",
                        textAlign: "right",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    },
                    {
                        title: "Estado",
                        data: "state",
                        oderable: false
                    },
                    {
                        title: "Opciones",
                        data: null,
                        oderable: false,
                        render: function (data) {

                            if (data.state === "Rendido") {
                                return "---";
                            }

                            return `<button type="button" data-id="${data.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-expense" title=""><i class="la la-check"></i> Rendir</button>`;
                        }
                    }
                ]
            }),
            //options: {
            //    responsive: true,
            //    processing: true,
            //    serverSide: false,
            //    filter: false,
            //    lengthChange: false,
            //    paging: true,
            //    pageLength: 50,
            //    ordering: true,
            //    orderMulti: false,
            //    columnDefs: [
            //        { "orderable": false, "targets": [] }
            //    ],
            //    language: {
            //        "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
            //        "lengthMenu": "",
            //        "infoEmpty": "",
            //        "zeroRecords": "No existen registros",
            //        "info": "",
            //        "infoFiltered": "_MAX_ / _TOTAL_",
            //        "paginate": {
            //            "next": ">>",
            //            "previous": "<<"
            //        }
            //    },
            //    ajax: {
            //        url: "/tesoreria/gastos/get".proto().parseURL(),
            //        type: "GET",
            //        dataType: "JSON"
            //    },
            //    columns: [
            //    ]
            //},
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $("#data-table")
                     .on("click", ".btn-expense", function () {
                         var id = $(this).data("id");

                         mApp.block(".m-portlet__body");

                         $.ajax({
                             url: "/tesoreria/salida-gastos/rendicion".proto().parseURL(),
                             type: "POST",
                             data: {
                                 id: id
                             }
                         }).done(function () {
                             toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                             datatable.expenses.reload();
                         }).fail(function () {
                             toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                         }).always(function () {
                             mApp.unblock(".m-portlet__body");
                         });
                     });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var form = {
        create: {
            object: $("#createForm").validate({
                submitHandler: function (e) {
                    mApp.block("#createForm");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $("#createAlert").addClass("m--hide");

                        form.create.clear();

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.expenses.reload();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#createForm");
                    });
                }
            }),
            clear: function () {
                form.create.object.resetForm();
            }
        }
    };

    var select = {
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/get".proto().parseURL()
                }).done(function (data) {
                    $("#DependencyId").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        },
        users: {
            init: function () {
                $("#UserId").select2({
                    dropdownParent: $("#createModal"),
                    placeholder: "Buscar un usuario",
                    ajax: {
                        url: "/usuarios/get".proto().parseURL(),
                        dataType: "json",
                        data: function (params) {
                            return {
                                term: params.term,
                                page: params.page
                            };
                        },
                        processResults: function (data) {
                            return {
                                results: data.items
                            };
                        },
                        cache: true
                    },
                    escapeMarkup: function (markup) {
                        return markup;
                    },
                    minimumInputLength: 3
                });
            }
        },
        init: function () {
            this.dependencies.init();
            this.users.init();
        }
    };

    return {
        init: function () {
            datatable.expenses.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});