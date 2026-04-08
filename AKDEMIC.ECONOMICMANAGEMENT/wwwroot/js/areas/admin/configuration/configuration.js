var InitApp = function () {

    var arrayEvaluations = stringArray;

    var form = {
        init: function () {
            this.configuration.init();
            this.evaluation.init();
        },
        configuration: {
            init: function () {
                $("#configForm").validate({
                    submitHandler: function (e) {
                        swal({
                            title: "Confirmacíon de cambios",
                            text: "Se actualizaran las variables del sistema. Esto afecttará de manera inmediata a las funcionalidades relacionadas.",
                            type: "warning",
                            showCancelButton: true,
                            confirmButtonText: "Confirmar",
                            confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                            cancelButtonText: "Cancelar"
                        }).then(function (result) {
                            if (result.value) {

                                if ($("#EvaluationsByCompetence").prop("checked")) {

                                    var total = 0;

                                    arrayEvaluations.forEach(function (element) {
                                        total += (element.percentage * 1);
                                    });

                                    if (total !== 100) {
                                        swal({
                                            title: "Datos incorrectos",
                                            text: "El porcentaje total de las evaluaciones debe ser igual a 100",
                                            type: "error",
                                            showCancelButton: false,
                                            confirmButtonText: "Ok",
                                            confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                                        });

                                        return false;
                                    }
                                }

                                mApp.block("#configForm");

                                $.ajax({
                                    url: $(e).attr("action"),
                                    type: "POST",
                                    data: $(e).serialize()
                                }).done(function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                }).fail(function (error) {
                                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                }).always(function () {
                                    mApp.unblock("#configForm");
                                });
                            }
                        });
                    }
                });
            }
        },
        evaluation: {
            init: function () {
                $("#evaluation-form").validate({
                    submitHandler: function (e) {

                        var id = $("#Id").val();
                        var total = 0;

                        var object = {
                            name: $("#Name").val(),
                            typeId: $("#type-select").val(),
                            type: $("#type-select").text(),
                            percentage: $("#Percentage").val()
                        };

                        if (id === "") {

                            arrayEvaluations.forEach(function (element) {
                                total += (element.percentage * 1);
                            });

                            if (total + 1 * object.percentage > 100) {
                                swal({
                                    title: "Datos incorrectos",
                                    text: "El porcentaje total de las evaluaciones debe ser igual a 100",
                                    type: "error",
                                    showCancelButton: false,
                                    confirmButtonText: "Ok",
                                    confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                                });
                                return false;
                            }

                            arrayEvaluations.push(object);

                        } else {

                            arrayEvaluations.forEach(function (element) {
                                total += (element.percentage * 1);
                            });

                            total = total - arrayEvaluations[id].percentage * 1 + object.percentage * 1;
                            
                            if (total > 100) {
                                swal({
                                    title: "Datos incorrectos",
                                    text: "El porcentaje total de las evaluaciones debe ser igual a 100",
                                    type: "error",
                                    showCancelButton: false,
                                    confirmButtonText: "Ok",
                                    confirmButtonClass: "btn btn-success m-btn m-btn--custom"
                                });
                                return false;
                            }

                            arrayEvaluations[id] = object;
                        }

                        datatable.evaluations.reload();

                        $("#evaluation-modal").modal("hide");

                        $("#evaluation-form").resetForm();

                        return false;
                    }
                });
            }
        }
    };

    var select = {
        concept: {
            init: function () {
                $.ajax({
                    url: ("/conceptos/get").proto().parseURL()
                }).done(function (data) {
                    $("#procedureSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#procedureSelect1").val($("#procedureId1").val()).trigger("change");
                    $("#procedureSelect2").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#procedureSelect2").val($("#procedureId2").val()).trigger("change");


                    $("#dcwcProcedureSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#dcwcProcedureSelect1").val($("#dcwcProcedureId1").val()).trigger("change");
                    $("#dcwcProcedureSelect2").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#dcwcProcedureSelect2").val($("#dcwcProcedureId2").val()).trigger("change");
                                       
                    $("#specialProcedureSelect1").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#specialProcedureSelect1").val($("#specialProcedureId1").val()).trigger("change");
                    $("#specialProcedureSelect2").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#specialProcedureSelect2").val($("#specialProcedureId2").val()).trigger("change");

                    $("#regularProcedureSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#regularProcedureSelect").val($("#regularProcedureId").val()).trigger("change");

                    $("#admissionProcedureSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#admissionProcedureSelect").val($("#admissionProcedureId").val()).trigger("change");

                    $("#extemporaneousProcedureSelect").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                    $("#extemporaneousProcedureSelect").val($("#extemporaneousProcedureId").val()).trigger("change");
                });
            }
        },
        evaluationType: {
            init: function () {
                $.ajax({
                    url: ("/tipos-evaluaciones/get").proto().parseURL()
                }).done(function (data) {
                    $("#type-select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });
                });
            }
        }
    };

    var datatable = {
        evaluations: {
            object: null,
            data: [],
            options: {
                responsive: true,
                processing: false,
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: false,
                pageLength: 50,
                ordering: true,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                language: {
                    "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>",
                    "lengthMenu": "",
                    "infoEmpty": "",
                    "zeroRecords": "No existen registros",
                    "info": "",
                    "infoFiltered": "_MAX_ / _TOTAL_",
                    "paginate": {
                        "next": ">>",
                        "previous": "<<"
                    }
                },
                data: arrayEvaluations,
                columns: [
                    {
                        title: "Nombre",
                        data: "name",
                        render: function (data, type, full, meta) {
                            var html = `${data}` +
                                `<input name="Evaluations[${meta.row}].Name" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Tipo",
                        data: null,
                        render: function (data, type, full, meta) {
                            var html = `${data.type}` +
                                `<input name="Evaluations[${meta.row}].TypeId" hidden value="${data.typeId}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "%",
                        data: "percentage",
                        render: function (data, type, full, meta) {
                            var html = `${data}` +
                                `<input name="Evaluations[${meta.row}].Percentage" hidden value="${data}"/>`;
                            return html;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data, type, full, meta) {

                            var btn = `<button type="button"data-id="${meta.row}" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon btn-edit" title=""><i class="la la-edit"></i> Editar</button>` +
                                ` <button class="btn btn-danger m-btn btn-sm m-btn--icon m-btn--icon-only btn-delete" data-id="${meta.row}"><i class="la la-trash"></i></button>`;

                            return btn;
                        }
                    }
                ]
            },
            init: function () {
                datatable.evaluations.object = $("#evaluation-table").DataTable(datatable.evaluations.options);

                $('#evaluation-table').on('click', '.btn-delete', function (e) {
                    var id = $(this).data("id");
                    arrayEvaluations.splice(id, 1);

                    datatable.evaluations.reload();
                });

                $('#evaluation-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();

                    var id = $(this).data("id");

                    $("#Name").val(object.name);
                    $("#Type").val(object.typeId).trigger("change");
                    $("#Percentage").val(object.percentage);

                    $("#Id").val(id);

                    $("#evaluation-modal").modal("show");
                });
            },
            reload: function () {
                datatable.evaluations.object.clear().draw();
                datatable.evaluations.object.rows.add(arrayEvaluations); // Add new data
                datatable.evaluations.object.columns.adjust().draw(); // Redraw the DataTable
            }
        }
    };

    var events = {
        init: function () {
            $("#EvaluationsByCompetence").change(function () {
                if (this.checked) {
                    $("#table-container").removeClass("m--hide");
                } else {
                    $("#table-container").addClass("m--hide");
                }
            });

            $('#evaluation-modal').on('hidden.bs.modal', function (e) {
                $("#evaluation-form").resetForm();
            });
        }
    };

    return {
        init: function () {
            form.init();
            select.concept.init();
            select.evaluationType.init();
            datatable.evaluations.init();

            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});