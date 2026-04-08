var TermTable = function () {

    var datatable;
    var formCreate;
    var formEdit;
    var options = {
        ajax: {
            url: "/admin/tipos-admision/get".proto().parseURL(),
            type: "GET",
            data: function (data) {
                delete data.columns;
                data.search = $("#search").val();
                data.showInactive = $("#showInactive").is(":checked");
            }
        },
        //pageLength: 15,
        columns: [
            {
                data: "abreviation",
                title: "Abreviación",
                width: 90
            },
            {
                data: "name",
                title: "Nombre",
                width: 150
            },
            {
                data: "resolution",
                title: "Resolución"
            },
            {
                data: "resolutionDate",
                title: "Fecha de resolución",
                orderable: false
            },
            {
                data: "validityStart",
                title: "Inicio de validez",
                orderable: false
            },
            {
                data: "validityEnd",
                title: "Fin de validez",
                orderable: false
            },
            {
                data: "cost",
                title: "Costo",
                orderable: false
            },
            {
                data: null,
                title: "Tipo",
                orderable: false,
                render: function (row) {
                    var status = {
                        "1": { "title": "Ordinaria", "class": " m-badge--success" },
                        "2": { "title": "Extraordinaria", "class": " m-badge--metal" },
                        "0": { "title": "No Especificado", "class": " m-badge--warning" }
                    };
                    return '<span class="m-badge ' + status[row.type.toString()].class + ' m-badge--wide">' + status[row.type.toString()].title + "</span>";
                }
            },
            {
                data: null,
                title: "Opciones",
                orderable: false,
                render: function (row) {
                    return '<a href="' + ("/admin/tipos-admision/editar/" + row.id).proto().parseURL() + '" class="btn btn-secondary btn-sm m-btn m-btn--icon"><span><i class="la la-edit"></i><span> Detalle </span></span></a>' + 
                          ' <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only delete" data-id="' + row.id + '"><i class="la la-trash"></i></button>'; 
                }
            }
        ]
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });

            $("#showInactive").on("change", function () {
                datatable.ajax.reload();
            });
        }
    };
    var deleteConfirmation = function (id) {
        swal({
            title: "¿Está seguro?",
            text: "El tipo de admisión será eliminado permanentemente",
            type: "warning",
            showCancelButton: true,
            confirmButtonText: "Si, eliminarlo",
            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
            cancelButtonText: "Cancelar"
        }).then(function (result) {
            if (result.value) {
                $.ajax({
                    url: "/admin/tipos-admision/eliminar",
                    type: "POST",
                    data: {
                        id: id
                    },
                    success: function () {
                        datatable.reload();
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    },
                    error: function () {
                        toastr.error("El tipo de admisión tiene información relacionada", _app.constants.toastr.title.error);
                    }
                });
            }
        });
    };

    var initFormValidation = function () {
        formCreate = $("#create-form").validate();
    };

    var initModalEvents = function () {
        $("#create_modal").on("hidden.bs.modal",
            function () {
                $("#create_msg").addClass("m--hide");
                formCreate.resetForm();
            });
    };
   
    return {
        init: function () {
            search.init();
            datatable = $("#data-table").DataTable(options);//$(".m-datatable").mDatatable(options);
            $("#data-table")
                .on("click", ".delete", function () {
                    var id = $(this).data("id");
                    deleteConfirmation(id);
                });
            initFormValidation();
            initModalEvents();
            $(".add").click(function () {
                window.location = '/admin/tipos-admision/agregar'.proto().parseURL();
            });
        },
        reloadTable: function () {
            datatable.reload();
        }
    };
}();

var DefaultAjaxFunctions = function () {
    var beginAjaxCall = function () {
        $(".btn-submit").each(function (index, element) {
            $(this).addLoader();
        });
    };
    var endAjaxCall = function () {
        $(".btn-submit").each(function (index, element) {
            $(this).removeLoader();
        });
    };
    var ajaxSuccess = function () {
        $("#create_modal").modal("hide");
        TermTable.reloadTable();

        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
    };
    var createFailure = function (e) {
        if (e.responseText !== null && e.responseText !== "") $("#create_msg_txt").html(e.responseText);
        else $("#create_msg_txt").html(_app.constants.ajax.message.error);

        $("#create_msg").removeClass("m--hide").show();
    };
    var editFailure = function (e) {
        if (e.responseText !== null && e.responseText !== "") $("#edit_msg_txt").html(e.responseText);
        else $("#edit_msg_txt").html("asdasd");

        $("#edit_msg").removeClass("m--hide").show();
    };

    return {
        beginAjaxCall: function () {
            beginAjaxCall();
        },
        endAjaxCall: function () {
            endAjaxCall();
        },
        ajaxSuccess: function () {
            ajaxSuccess();
        },
        createFailure: function (e) {
            createFailure(e);
        },
        editFailure: function (e) {
            console.log(e);
            editFailure(e);
        }
    };
}();

jQuery(document).ready(function () {
    TermTable.init();
    $("#cResolutionTime").datepicker();
    $("#cStartDate").datepicker();
    $("#cEndDate").datepicker();
});