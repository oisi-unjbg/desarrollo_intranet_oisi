var InitApp = function () {

    var datatable = {
        requests: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/correccion-notas/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.id = $("#select_term").val();
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "course",
                        title: "Curso"
                    },
                    {
                        data: "section",
                        title: "Sección"
                    },
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "student",
                        title: "Alumno"
                    },
                    {
                        data: "evaluation",
                        title: "Evaluación"
                    },
                    {
                        data: "grade",
                        title: "Nueva Nota"
                    },
                    {
                        data: null,
                        title: "Estado",
                        orderable: false,
                        render: function (row) {
                            switch (row.state) {
                                case 2:
                                    return "<span class='m-badge m-badge--success m-badge--wide'> Aprobado </span>";
                                case 3:
                                    return "<span class='m-badge m-badge--danger m-badge--wide'> Rechazado </span>";
                                default:
                                    return "<span class='m-badge m-badge--metal m-badge--wide'> Pendiente </span>";
                            }
                        }
                    },
                    {
                        data: null,
                        title: " ",
                        width: 100,
                        orderable: false,
                        render: function (row) {
                            if (row.state !== 1) return " ";
                            return '<button class="btn btn-success m-btn btn-sm m-btn--icon m-btn--icon-only approve" data-id="' + row.id + '" title="Aprobar"><i class="la la-check"></i></button>' +
                                ' <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only disapprove" data-id="' + row.id + '" title="Rechazar"><i class="la la-remove"></i></button>';
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#ajax_data").DataTable(this.options);
                this.object.on("click", ".approve", function () {
                    var grade = $(this).data("id");
                    confirmation(grade, true);
                });
                this.object.on("click", ".disapprove", function () {
                    var grade = $(this).data("id");
                    confirmation(grade, false);
                });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var confirmation = function (id, approved) {
        $("#id").val(id);

        if (approved) {
            $("#modal-title").html("Aprobar Solicitud");
            $("#status").val(true);
        }
        else {
            $("#modal-title").html("Rechazar Solicitud");
            $("#status").val(false);
        }

        $("#request_modal").modal("toggle");
    };

    var form = {
        correction: {
            object: $("#correction-form").validate({
                submitHandler: function (e) {
                    mApp.block("#request_modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.requests.reload();
                        form.correction.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#createAlertText").html(error.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);

                        $("#createAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#request_modal .modal-content");
                    });
                }
            }),
            clear: function () {
                $(".custom-file-label").empty();
                form.correction.object.resetForm();
                mApp.unblock("#request_modal .modal-content");
                $("#Special").prop("checked", false);
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#select_term").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#select_term").val(data.selected);
                        $("#select_term").trigger("change.select2");
                    }

                    datatable.requests.init();

                    $("#select_term").on("change", function () {
                        if ($("#select_term").val() !== null) {
                            datatable.requests.reload();
                        }
                    });
                }).fail(function () {
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.requests.reload();
            });
        }
    }

    return {
        init: function (id) {
            //datatable.requests.init();
            select.term.init();
            search.init();
        },
        reloadTable: function () {
            datatable.requests.reload();
        }
    };
}();

$(function () {
    InitApp.init();
});

