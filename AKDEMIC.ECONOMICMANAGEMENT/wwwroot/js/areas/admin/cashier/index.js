var InitApp = function () {

    var datatable = {
        cashiers: {
            object: null,
            options: getSimpleDataTableConfiguration({
                url: "/admin/cajeros/get".proto().parseURL(),
                data: function (data) {
                    data.search = $("#search").val();
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Usuario",
                        data: "code",
                        width: "100px"
                    },
                    {
                        title: "Nombre",
                        data: "name",
                        width: "250px"
                    },
                    {
                        title: "Centro de costo",
                        data: "dependencies",
                        render: function (data) {
                            return `<div> ${data} </div>`
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var tpm = "";
                            tpm += `<button type="button" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-centers" title=""><i class="la la-edit"></i> Centros</button>`;
                            tpm += `<a href="/admin/cajeros/${data.id}/historial" class="ml-1 btn btn-info btn-sm m-btn m-btn--icon btn-centers" title=""><i class="la la-history"></i>Historial</a>`;
                            return tpm;
                        }
                    }
                ]
            }),
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                $('#data-table').on('click', '.btn-centers', function (e) {
                    var object = $(this).data("object");

                    object = object.proto().decode();

                    form.dependencies.load(object);
                });
            },
            reload: function () {
                datatable.cashiers.object.ajax.reload();
            }
        }
    };

    var form = {
        dependencies: {
            object: $("#centers-form").validate({
                submitHandler: function (e) {
                    mApp.block("#centers-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.cashiers.reload();

                        form.dependencies.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#msg_txt").html(error.responseText);
                        else $("#msg_txt").html(_app.constants.ajax.message.error);

                        $("#modal-form-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#centers-modal .modal-content");
                    });
                }
            }),
            load: function (object) {
                $("#centers-modal").modal("toggle");

                $("#Id").val(object.id);

                $("#Name").val(object.name);

                $("#Dependencies").val(object.dependenciesId).trigger("change");
            },
            clear: function () {
                this.object.resetForm();

                $("#modal-form-alert").addClass("m--hide").show();
            }
        }
    };

    var select = {
        dependencies: {
            init: function () {
                $.ajax({
                    url: "/centros-costo/get".proto().parseURL()
                }).done(function (data) {
                    $("#Dependencies").select2({
                        data: data.items,
                        placeholder: "Seleccione los centros..."
                        //minimumResultsForSearch: 10
                    });

                    $('#Dependencies').on('select2:unselect', function (e) {
                        $("#selectall-checkbox").prop("checked", false);
                    });

                    $("#selectall-checkbox").click(function () {
                        if ($("#selectall-checkbox").is(':checked')) {
                            $("#Dependencies > option").prop("selected", "selected");
                            $("#Dependencies").trigger("change");
                        } else {
                            $("#Dependencies > option").prop("selected", false);
                            $("#Dependencies").trigger("change");
                        }
                    });
                });
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.cashiers.reload();
            });
        }
    };

    return {
        init: function () {
            datatable.cashiers.init();
            select.dependencies.init();
            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});