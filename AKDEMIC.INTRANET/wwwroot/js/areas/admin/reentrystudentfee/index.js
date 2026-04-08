var InitApp = function () {

    var datatable = {
        object: null,
        options: {
            ajax: {
                url: `/admin/escala-reingresantes/get`.proto().parseURL(),
                data: function (data) {
                    delete data.columns;
                    data.termId = $(".select2-terms").val();
                    data.careerId = $(".select2-careers").val();
                }
            },
            columns: [
                { title: "Código", data: "code" },
                { title: "Nombre completo", data: "fullName" },
                { title: "Escuela profesional", data: "career" },
                {
                    title: "Opciones",
                    data: null,
                    orderable: false,
                    render: function (data) {
                        return `<button type="button" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Asignar escala</button>`;
                    }
                }
            ]
        },
        init: function () {
            this.object = $(".students-datatable").DataTable(this.options);

            this.object.on('click', '.btn-edit', function (e) {
                var object = $(this).data("object");
                object = object.proto().decode();

                form.edit.load(object);
            });
        },
        reload: function () {
            this.object.ajax.reload();
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.careers.init();
            this.scales.init();
            this.enrollmentFees.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        placeholder: "Seleccione un periodo",
                        data: result.items
                    });

                    $(".select2-terms").val(result.selected).trigger("change");

                    datatable.init();
                    $(".select2-terms").on("change", function () {
                        datatable.reload();
                    });
                });
            }
        },
        careers: {
            init: function () {
                $.ajax({
                    url: "/carreras/get".proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $(".select2-careers").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                    });

                    $(".select2-careers").on("change", function () {
                        datatable.reload();
                    });
                });
            }
        },
        scales: {
            init: function () {
                $("#scale-select").select2({
                    placeholder: "Seleccione una escala"
                });

                $("#scale-select").on("change", function () {
                    select2.enrollmentFees.reload($(this).val());
                });
            },
            reload: function (termId, careerId) {
                $("#scale-select").prop("disabled", true);
                $("#scale-select").empty();

                $.ajax({
                    url: `/admin/escala-reingresantes/get-escalas-periodo?termId=${termId}&careerId=${careerId}`.proto().parseURL()
                })
                    .done(function (result) {
                        $("#scale-select").select2({
                            data: result.items,
                            placeholder: "Seleccione una escala",
                            minimumResultsForSearch: 10,
                            dropdownParent: $("#edit-modal")
                        });

                        if (result.items.length > 0) {
                            $("#scale-select").prop("disabled", false);
                        }

                        var currentScaleId = $("#current-fee-term").val();
                        if (currentScaleId != null && currentScaleId != "") {
                            $("#scale-select").val(currentScaleId);
                            console.log(currentScaleId);
                        }

                        $("#scale-select").trigger("change");
                    });
            }
        },
        enrollmentFees: {
            init: function () {
                $("#enrollment-fee-select").select2({
                    placeholder: "Seleccione una pensión"
                });
            },
            reload: function (scaleId) {
                $("#enrollment-fee-select").prop("disabled", true);
                $("#enrollment-fee-select").empty();

                $.ajax({
                    url: `/admin/escala-reingresantes/get-pensiones?enrollmentFeeTermId=${scaleId}`.proto().parseURL()
                }).done(function (result) {

                    $("#enrollment-fee-select").select2({
                        data: result.items,
                        placeholder: "Seleccione una pensión",
                        minimumResultsForSearch: 10,
                        dropdownParent: $("#edit-modal")
                    });

                    if (result.items.length > 0) {
                        $("#enrollment-fee-select").prop("disabled", false);
                    }

                    var currentFeeId = $("#current-fee").val();
                    if (currentFeeId != null && currentFeeId != "") {
                        $("#enrollment-fee-select").val(currentFeeId).trigger("change");
                    }
                });
            }
        },
    };

    var form = {
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#edit-modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                        datatable.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#edit-alert-text").html(error.responseText);
                        else $("#edit-alert-text").html(_app.constants.ajax.message.error);
                        $("#edit-alert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#edit-modal .modal-content");
                    });
                }
            }),
            clear: function () {
                form.edit.object.resetForm();
                $("#scale-select").prop("disabled", true);
                $("#scale-select").empty();

                $("#enrollment-fee-select").prop("disabled", true);
                $("#enrollment-fee-select").empty();
            },
            init: function () {
            },
            load: function (object) {
                $("#edit-student-id").val(object.id);
                $("#current-fee").val(object.enrollmentFeeId);
                $("#current-fee-term").val(object.enrollmentFeeTermId);

                select2.scales.reload($('.select2-terms').val(), object.careerId);

                $("#edit-modal").modal("show");
            }
        },
        init: function () {
            form.edit.init();
        }
    };

    return {
        init: function () {
            select2.init();

            $('#edit-modal').on('hidden.bs.modal', function () {
                form.edit.clear();
            });
        }
    };
}();

$(function () {
    InitApp.init();
});