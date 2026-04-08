var PreuniversitaryTemary = function () {

    var coursesDatatable = null;
    var temaryForm = null;
    var temariesDatatable = null;
    var temariesDetailDatatable = null;

    var options = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "/admin/temarios/get".proto().parseURL(),
            data: function (d) {
                d.preuniversitaryTermId = $("#term_filter").val();
            }
        },
        columns: [
            { title: "Código", data: "code" },
            { title: "Nombre", data: "name" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    if (row.editable) {
                        tmp += `<button data-id="${row.id}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit">`;
                        tmp += `<span><i class="la la-list"></i><span>Gestionar Temario</span></span></button> `;
                    }
                    else {
                        tmp += `<button data-id="${row.id}" class="btn btn-brand btn-sm m-btn m-btn--icon btn-detail">`;
                        tmp += `<span><i class="la la-eye"></i><span>Ver Detalle</span></span></button>`;
                    }
                    return tmp;
                }
            }
        ]
    };

    var options2 = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "",
        },
        columns: [
            { title: "Tema", data: "topic" },
            {
                title: "Opciones",
                data: null,
                orderable: false,
                render: function (data, type, row) {
                    var tmp = "";
                    tmp += `<button data-id="${row.id}" class="btn btn-danger btn-sm m-btn m-btn--icon btn-delete">`;
                    tmp += `<span><i class="la la-trash"></i><span> Eliminar</span></span></button>`;
                    return tmp;
                }
            }
        ]
    };

    var options3 = {
        responsive: true,
        processing: true,
        serverSide: true,
        ajax: {
            url: "",
        },
        columns: [
            { title: "Tema", data: "topic" }
        ]
    };

    var datatable = {
        init: function () {
            if (coursesDatatable === null) {
                coursesDatatable = $(".courses-datatable").DataTable(options);
                this.initEvents();
            }
            else {
                coursesDatatable.ajax.reload();
            }
        },
        reload: function() {
            coursesDatatable.ajax.reload();
        },
        initEvents: function () {
            coursesDatatable.on("click", ".btn-edit", function () {
                let id = $(this).data("id");
                form.temary.load(id);
            });
            coursesDatatable.on("click", ".btn-detail", function () {
                let id = $(this).data("id");
                form.temaryDetail.load(id);
            });
        },
        temaries: {
            init: function (id) {
                let termId = $("#term_filter").val();
                options2.ajax.url = `/admin/temarios/${id}/periodo/${termId}/temas/get`.proto().parseURL();
                temariesDatatable = $(".temaries-datatable").DataTable(options2);
                this.initEvents();
            },
            reload: function () {
                temariesDatatable.ajax.reload();
            },
            destroy: function () {
                temariesDatatable.destroy();
                $(".temaries-datatable").empty();
                temariesDatatable = null;
            },
            initEvents: function () {
                temariesDatatable.on("click", ".btn-delete", function () {
                    let id = $(this).data("id");
                    let courseId = $("#CourseId").val();
                    let termId = $("#term_filter").val();
                    swal({
                        title: "¿Está seguro?",
                        text: "El tema será eliminado permanentemente del temario",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        allowOutsideClick: () => !swal.isLoading(),
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: `/admin/temarios/${courseId}/periodo/${termId}/temas/eliminar/post`.proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        datatable.temaries.reload();
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El tema ha sido eliminado con éxito",
                                            confirmButtonText: "Excelente"
                                        });
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "Ocurrió un error al intentar eliminar al tema"
                                        });
                                    }
                                });
                            });
                        }
                    });
                });
            }
        },
        detailTemaries: {
            init: function (id) {
                let termId = $("#term_filter").val();
                options3.ajax.url = `/admin/temarios/${id}/periodo/${termId}/temas/get`.proto().parseURL();
                temariesDetailDatatable = $(".temaries-detail-datatable").DataTable(options3);
            },
            destroy: function () {
                temariesDetailDatatable.destroy();
                $(".temaries-detail-datatable").empty();
                temariesDetailDatatable = null;
            }   
        }
    };

    var form = {
        temary: {
            load: function (id) {
                $("#temary-modal").one("shown.bs.modal", function () {
                    datatable.temaries.init(id);
                });
                $("#CourseId").val(id);
                $("#temary-modal").modal("show");
            },
            submit: function(formElement) {
                var data = $(formElement).serialize();
                $(formElement).find(".btn-submit").addLoader();
                $(formElement).find("input").prop("disabled", true);
                let courseId = $(formElement).find("[name='CourseId']").val();
                $.ajax({
                    data: data,
                    type: "POST",
                    url: `/admin/temarios/${courseId}/periodo/${$("#term_filter").val()}/temas/crear/post`.proto().parseURL()
                })
                    .always(function () {
                        $(formElement).find(".btn-submit").removeLoader();
                        $(formElement).find("input").prop("disabled", false);
                    })
                    .done(function () {
                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.temaries.reload();
                        form.temary.reset();
                    })
                    .fail(function (e) {
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                        if (e.responseText != null) $("#createAlertText").html(e.responseText);
                        else $("#createAlertText").html(_app.constants.ajax.message.error);
                        $("#createAlert").removeClass("m--hide").show();
                    });
            },
            reset: function () {
                let courseId = $("#CourseId").val();
                temaryForm.resetForm();
                $("#CourseId").val(courseId);
                $("#createAlert").addClass("m--hide").hide();
            }
        },
        temaryDetail: {
            load: function (id) {
                $("#temary-detail-modal").one("shown.bs.modal", function () {
                    datatable.detailTemaries.init(id);
                });
                $("#temary-detail-modal").modal("show");
            }
        }
    };

    var validate = {
        init: function () {
            temaryForm = $("#temary-form").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    form.temary.submit(formElement);
                }
            });
        }
    };

    var select2 = {
        init: function() {
            this.terms.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/select2/periodos".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items,
                        placeholder: "Período",
                        minimumResultsForSearch: -1
                    });
                    if (result.selected) {
                        $("#term_filter").val(result.selected.id).trigger("change");
                    }
                });
            }
        }
    };

    var events = {
        init: function () {
            $("#temary-modal").on("hidden.bs.modal", function () {
                form.temary.reset();
                datatable.temaries.destroy();
            });
            $("#temary-detail-modal").on("hidden.bs.modal", function () {
                datatable.detailTemaries.destroy();
            });
            $("#term_filter").on("change", function () {
                datatable.init();
            });
        }
    };

    return {
        init: function () {
            select2.init();
            events.init();
            validate.init();
        }
    }
}();

$(function () {
    PreuniversitaryTemary.init();
});