var TeacherTable = function () {
    var datatable;

    var options = {
        ajax: {
            url: "/admin/cronograma-de-ingreso-de-notas/get",
            type: "GET",
            data: function (data) {
                data.searchValue = $("#search").val();
            }
        },
        columns: [
            {
                data: 'termName',
                title: 'Periodo',
            },
            {
                data: 'courseComponentName',
                title: 'Componente',
            },
            {
                data : null,
                title: 'Opciones',
                render: function (row) {
                    var tpm = "";

                    tpm += `<a href="/admin/cronograma-de-ingreso-de-notas/componente-por-curso/${row.id}/reporte" class="ml-1 btn btn-info m-btn m-btn--icon btn-sm m-btn--icon-only" title='Reporte'><i class="la la-bar-chart"></i></a>`;

                    if (!IsCareerDirector) {
                        if (row.courseComponentId != null) {
                            tpm += `<button data-id="${row.id}" class="ml-1 btn btn-primary btn-edit m-btn m-btn--icon btn-sm m-btn--icon-only" title='Editar'><i class="la la-edit"></i></button>`;
                        }

                        tpm += `<button data-id="${row.id}" class="ml-1 btn btn-danger m-btn m-btn--icon btn-sm m-btn--icon-only btn-delete"><i class="la la-trash" title='Eliminar'></i></button>`;
                    }


                    return tpm;
                }
            }
        ]
    }

    var events = {
        init: function () {

            $("#search").doneTyping(function () {
                datatable.ajax.reload();
            });

            datatable.on('click', '.btn-edit', function () {
                var aux = $(this);
                var id = aux.data('id');

                $.ajax({
                    url: `/admin/cronograma-de-ingreso-de-notas/${id}/get`,
                    type: "get"
                })
                    .done((data) => {
                        $("#uId").val(data.id);
                        $("#uTermId").val(data.termId).trigger("change");
                        $("#uCourseComponent").val(data.courseComponentId).trigger("change");

                        var newHtml = "";

                        if (data.details.length !== 0) {
                            newHtml = `<table class="table m-table m-table--head-separator-primary"><thead>
                                <tr>
                                    <th class="text-center">Unidad</th>
                                    <th>Fec. de Ingreso</th>
                                </tr>
                            </thead><tbody>`;

                            for (var i = 0; i < data.details.length; i++) {
                                newHtml += `<tr data-row="${i + 1}">`;
                                newHtml += `<td class="text-center">UNIDAD ${data.details[i].numberOfUnit} <input type="hidden" name="Details[${i}].Id" value="${data.details[i].id}" /> <input type="hidden" name="Details[${i}].Unit" value="${data.details[i].numberOfUnit}" /> </td>`;
                                newHtml += `<td>`;
                                newHtml += `<input type="text" class="form-control form-control-sm m-input inputscoredatetimepickeru" name="Details[${i}].InputDateTime" value="${data.details[i].inputDateTime}" />`;
                                newHtml += `</td>`;
                                newHtml += `</tr>`;
                            }

                            newHtml += `</tbody></table>`;
                        }

                        $("#u-schedule-details").html(newHtml);

                        $(".inputscoredatetimepickeru").datepicker();

                        $("#edit_modal").modal("show");
                    });

            });

            datatable.on('click', '.btn-delete', function () {
                var id = $(this).data('id');
                swal({
                    title: '¿Está seguro?',
                    text: "El cronograma será eliminado",
                    type: 'warning',
                    showCancelButton: true,
                    confirmButtonText: 'Sí, eliminarlo',
                    confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                    cancelButtonText: 'Cancelar',
                    showLoaderOnConfirm: true,
                    allowOutsideClick: () => !swal.isLoading(),
                    preConfirm: () => {
                        return new Promise((resolve) => {
                            $.ajax({
                                url: `/admin/cronograma-de-ingreso-de-notas/${id}/eliminar`,
                                type: "POST",
                                success: function (result) {
                                    datatable.ajax.reload();
                                    swal({
                                        type: 'success',
                                        title: 'Completado',
                                        text: 'El cronograma ha sido eliminado con éxito',
                                        confirmButtonText: 'Excelente'
                                    });
                                },
                                error: function (errormessage) {
                                    swal({
                                        type: 'error',
                                        title: 'Error',
                                        confirmButtonClass: 'btn btn-danger m-btn m-btn--custom',
                                        confirmButtonText: 'Entendido',
                                        text: 'Al parecer el cronograma tiene información relacionada'
                                    });
                                }
                            });
                        })
                    }
                });
            });
        }
    }

    var modalEvents = {
        init: function () {
            this.createModal();
        },
        createModal: function () {
            $(".select2-components-create").change(function () {
                var selectedValue = $(this).val();

                $.ajax({
                    url: `/admin/cronograma-de-ingreso-de-notas/componente-por-curso/${selectedValue}`
                })
                    .done(function (data) {
                        var quantity = data.quantity;

                        var newHtml = "";

                        if (typeof quantity == "number") {
                            var newHtml = `<table class="table m-table m-table--head-separator-primary"><thead>
                                <tr>
                                    <th class="text-center">Unidad</th>
                                    <th>Fec. de Ingreso</th>
                                </tr>
                            </thead><tbody>`;
                            for (var i = 1; i <= quantity; i++) {
                                newHtml += `<tr data-row="${i}">`;
                                newHtml += `<td class="text-center">UNIDAD ${i} <input type="hidden" name="Details[${i - 1}].Unit" value="${i}" /> </td>`;
                                newHtml += `<td>`;
                                newHtml += `<input type="text" class="form-control form-control-sm m-input inputscoredatetimepicker" name="Details[${i - 1}].InputDateTime" />`;
                                newHtml += `</td>`;
                                newHtml += `</tr>`;
                            }
                            newHtml += `</tbody></table>`;
                        } 

                        $("#c-schedule-details").html(newHtml);

                        $(".inputscoredatetimepicker").datepicker();
                    });
            });
        }
    };

    var selects = {
        termSelect: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (result) {
                    $(".select2-terms").select2({
                        data: result.items
                    });
                    if (result.selected) {
                        $(".select2-terms").val(result.selected);
                    }
                    $(".select2-terms").trigger("change");
                });
            }
        },
        componentSelect: {
            init: function () {
                $.ajax({
                    url: "/componentes-por-curso?validate=true".proto().parseURL()
                }).done(function (result) {
                    $(".select2-components").select2({
                        data: result,
                        minimumResultsForSearch: -1,
                        placeholder : "Seleccionar ..."
                    });
                });
            }
        },
        init: function () {
            selects.termSelect.init();
            selects.componentSelect.init();
        }
    };

    var forms = {
        create: {
            init: function () {
                var validation = $("#create-form").validate({
                    rules: {
                        Name: {
                            required: true
                        },
                        QuantityOfUnits: {
                            required: true,
                            number: true
                        }
                    },
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        mApp.block(form);
                        $(form).ajaxSubmit({
                            success: function (data) {
                                toastr.success(data, _app.constants.toastr.title.success);
                                $("#create_modal").modal("hide");
                                $("#c-schedule-details").html("");
                                datatable.ajax.reload();
                                validation.resetForm();
                            },
                            error: function (jqXhr) {
                                toastr.error(jqXhr.responseText, _app.constants.toastr.title.error);
                            },
                            complete: function () {
                                mApp.unblock(form);
                            }
                        });
                    }
                });
            }
        },
        edit: {
            init: function () {
                $("#edit-form").validate({
                    rules: {
                        Name: {
                            required: true
                        },
                        QuantityOfUnits: {
                            required: true,
                            number: true
                        }
                    },
                    submitHandler: function (form, e) {
                        e.preventDefault();
                        mApp.block(form);
                        $(form).ajaxSubmit({
                            success: function (data) {
                                toastr.success(data, _app.constants.toastr.title.success);
                                $("#edit_modal").modal("hide");
                                datatable.ajax.reload();
                            },
                            error: function (jqXhr) {
                                toastr.error(jqXhr.responseText, _app.constants.toastr.title.error);
                            },
                            complete: function () {
                                mApp.unblock(form);
                            }
                        });
                    }
                });
            }
        },
        init: function () {
            forms.create.init();
            forms.edit.init();
        }
    };

    return {
        init: function () {
            datatable = $("#ajax_data").DataTable(options);
            events.init();
            modalEvents.init();
            selects.init();
            forms.init();
        }
    }
}();

$(function () {
    TeacherTable.init();
});
