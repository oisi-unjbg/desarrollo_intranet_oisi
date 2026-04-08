var CalificationCriteriaTable = function () {
    var datatable;
    var options = {
        ajax: {
            url: ('/admision/criterios-calificacion/get').proto().parseURL(),
            type: "GET",
            data: function (data) {
                data.searchValue = $("#search").val();
            }
        },
        columns: [
            {
                data: 'name',
                title: 'Nombre',
            },
            {
                data: 'score',
                title: 'Puntaje',
            },
            {
                data: null,
                title: 'Opciones',
                render: function (row) {
                    return '<button data-id="' + row.id + '"class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" data-toggle="modal" data-target="#edit_modal" title="Editar"><span><span><i class="la la-edit"></i></span><span>Editar</span></span></button>&nbsp' +
                        '<button data-id="' + row.id + '" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete" title="Eliminar"><span><i class="la la-trash"></i><span>Eliminar</span></span></button>'
                }
            }

        ]
    };

    var initFormValidation = function () {
        formCreate = $("#create-form").validate();
        formEdit = $("#edit-form").validate();
    };


    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });
        },
        init: function () {
            this.onSearch();
            datatable.on('click', '.btn-edit', function () {
                var dataId = $(this).data("id");
                $.ajax({
                    url: ("/admision/criterios-calificacion/get/" + dataId).proto().parseURL(),
                    type: "POST",
                    success: function (result) {

                        console.log(result);
                        var formElements = $("#edit-form").get(0).elements;
                        formElements["Name"].value = result.name;
                        formElements["Score"].value = result.score;
                        formElements["Id"].value = result.id;
                        console.log(result.id);
                    },
                    error: function () {
                        swal({
                            type: "error",
                            title: "Error",
                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                            confirmButtonText: "Entendido",
                            text: "Hubo un error al guardar el registro, intentelo más tarde"
                        });
                    }
                });
            });

            datatable.on('click', '.btn-delete', function () {
                var dataId = $(this).data("id");
                swal({
                    title: "¿Está seguro que desea eliminar el criterio de calificación?",
                    type: "warning",
                    showCancelButton: true,
                    confirmButtonText: "Sí, eliminalo",
                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                    showLoaderOnConfirm: true,
                    cancelButtonText: "Cancelar",
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve, reject) => {
                            $.ajax({
                                url: ("/admision/criterios-calificacion/eliminar/post").proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: dataId
                                },
                                success: function () {
                                    datatable.ajax.reload();

                                    swal({
                                        type: "success",
                                        title: "Completado",
                                        text: "El criterio de calificación ha sido eliminado con éxito",
                                        confirmButtonText: "Excelente"
                                    });
                                },
                                error: function () {
                                    swal({
                                        type: "error",
                                        title: "Error",
                                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                        confirmButtonText: "Entendido",
                                        text: "Al parecer el tipo de evento tiene información relacionada"
                                    });
                                }
                            });
                        });
                    }
                });
            });


        }
    };

    return {
        init: function () {
            datatable = $("#ajax_data").DataTable(options);
            events.init();
            initFormValidation();
        },
        reloadTable: function () {
            datatable.ajax.reload();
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
        $("#edit_modal").modal("hide");

        formCreate.resetForm();
        formEdit.resetForm();
        CalificationCriteriaTable.reloadTable();
        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
    };
    var createFailure = function (e) {
        toastr.success(_app.constants.toastr.message.error.create, _app.constants.toastr.title.error);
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
        }
    };
}();

$(function () {
    CalificationCriteriaTable.init();
});
