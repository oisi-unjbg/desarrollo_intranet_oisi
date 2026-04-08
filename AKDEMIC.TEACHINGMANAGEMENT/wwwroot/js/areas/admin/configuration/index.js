var configuration = function () {
    var form = {
        main: {
            object: $("#form_configuration").validate({
                submitHandler: function (formElement, e) {
                    e.preventDefault();
                    var $btn = $("#form_configuration").find("button[type='submit']");
                    $btn.addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);
                    var formData = new FormData(formElement);
                    $.ajax({
                        url: "/admin/configuracion/actualizar",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false
                    })
                        .done(function () {
                            swal({
                                type: "success",
                                title: "Completado",
                                text: "Configuraciones actualizadas.",
                                confirmButtonText: "Aceptar"
                            });
                        })
                        .fail(function (e) {
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Aceptar",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            });
                        })
                        .always(function () {
                            $btn.removeClass("m-loader m-loader--right m-loader--light").attr("disabled", false);
                        });
                }
            })
        }
    };

    var select = {
        evaluationType: {
            init: function () {
                $.ajax({
                    url: ("/get-tipos-evaluaciones").proto().parseURL()
                }).done(function (data) {
                    $("#type-select").select2({
                        data: data,
                        minimumResultsForSearch: 10
                    });
                });
            }
        },
        concepts: {
            init: function () {
                $.ajax({
                    url: "/conceptos/get",
                    type: "GET"
                })
                    .done(function (e) {
                        $("#ConceptPerformanceEvaluation").select2({
                            placeholder: "Seleccionar concepto",
                            data: e
                        });

                        $("#ConceptPerformanceEvaluation").val(`${$("#concept_performance_evaluation_input").val()}`).trigger("change");
                    });
            }
        },
        users: {
            init: function () {
                $("#CareerDirectorGeneralsIds").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/usuarios/get-select`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione usuario"
                });

                var values = JSON.parse($("#career_director_generals_input").val());

                var principalOptions = [];
                if (values != null && values.length > 0) {
                    $.each(values, function (i, v) {
                        if (!$('#CareerDirectorGeneralsIds').find("option[value='" + v.Id + "']").length) {
                            var option = new Option(v.FullName, v.Id);
                            $("#CareerDirectorGeneralsIds").append(option);
                        }
                        principalOptions[i] = v.Id;
                    });

                    $("#CareerDirectorGeneralsIds").val(principalOptions).trigger("change");
                } else {
                    $("#CareerDirectorGeneralsIds").val(null).trigger("change");
                }
            }
        },
        init: function () {
            select.concepts.init();
            select.users.init();
            this.evaluationType.init();
        }
    };

    var timepicker = {
        init: function () {
            var timepickers = $(".timepicker");
            $.each(timepickers, function (i, v) {
                var setNull = false;
                if ($(v).val() === "" || $(v).val() === null) {
                    setNull = true;
                }
                $(v).timepicker({ minuteStep: 5 });

                if (setNull)
                    $(v).val(null);
            });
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
                data: EvaluationsArray,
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
                            var html = `${data.evaluationType}` +
                                `<input name="Evaluations[${meta.row}].EvaluationTypeId" hidden value="${data.evaluationTypeId}"/>`;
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
                    EvaluationsArray.splice(id, 1);

                    datatable.evaluations.reload();
                });

                $('#evaluation-table').on('click', '.btn-edit', function (e) {
                    var object = $(this).data("object");
                    object = object.proto().decode();
                    console.log(object);
                    var id = $(this).data("id");

                    $("#Name").val(object.name);
                    $("#type-select").val(object.evaluationTypeId).trigger("change");
                    $("#Percentage").val(object.percentage);

                    $("#Id").val(id);

                    $("#evaluation-modal").modal("show");
                });
            },
            reload: function () {
                datatable.evaluations.object.clear().draw();
                datatable.evaluations.object.rows.add(EvaluationsArray); // Add new data
                datatable.evaluations.object.columns.adjust().draw(); // Redraw the DataTable
            }
        },
        init: function () {
            datatable.evaluations.init();
        }
    }

    var modal = {
        evaluation: {
            form: {
                object: $("#evaluation-form").validate({
                    submitHandler: function (e) {

                        var id = $("#Id").val();
                        var total = 0;

                        var selectdata = $("#type-select").select2("data");

                        var object = {
                            name: $("#Name").val(),
                            evaluationTypeId: selectdata[0].id,
                            evaluationType: selectdata[0].text,
                            percentage: $("#Percentage").val()
                        };

                        if (id === "") {

                            EvaluationsArray.forEach(function (element) {
                                total += (element.percentage * 1);
                            });

                            EvaluationsArray.push(object);

                        } else {

                            EvaluationsArray.forEach(function (element) {
                                total += (element.percentage * 1);
                            });

                            total = total - EvaluationsArray[id].percentage * 1 + object.percentage * 1;

                            EvaluationsArray[id] = object;
                        }

                        datatable.evaluations.reload();

                        $("#evaluation-modal").modal("hide");

                        $("#evaluation-form").resetForm();

                        return false;
                    }
                })
            },
            events: {
                onHidden: function () {
                    $('#evaluation-modal').on('hidden.bs.modal', function (e) {
                        console.log("asdasd");
                        modal.evaluation.form.object.resetForm();
                        $("#type-select").val(null).trigger("change");
                    })
                },
                init: function () {
                    this.onHidden();
                }
            },
            init: function () {
                modal.evaluation.events.init();
            }
        },
        init: function () {
            modal.evaluation.init();
        }
    }

    var events = {
        onChangeEvaluations: function () {
            $("#EvaluationsByCompetence").on("change", function () {
                var value = $(this).is(":checked");
                if (value) {
                    $("#table-container").removeClass("d-none");
                }
                else {
                    $("#table-container").addClass("d-none");
                }
            })
        },
        onChangeByUnits: function () {
            $("#EvaluationByUnits").on("change", function () {
                var value = $(this).is(":checked");
                if (value) {
                    $("#EnableBulkSaveGrades").attr("disabled", false);
                }
                else {
                    $("#EnableBulkSaveGrades").prop("checked", false);
                    $("#EnableBulkSaveGrades").attr("disabled", true);

                }
            })
        },
        init: function () {
            this.onChangeEvaluations();
            this.onChangeByUnits();
        }
    }

    return {
        init: function () {
            timepicker.init();
            select.init();
            datatable.init();
            modal.init();
            events.init();
        }
    };
}();

$(() => {
    configuration.init();
});