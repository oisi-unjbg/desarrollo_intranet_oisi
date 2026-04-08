var InitApp = function () {
    var WeeksTable = {
        datatable: null,
        dataTableId: "#weeks-datatable",
        options: getSimpleDataTableConfiguration({
            url: `/admin/horario-semanal/get`.proto().parseURL(),
            data: function (data) {
                data.search = $("#search").val();
            },
            pageLength: 10,
            orderable: [],
            objects: {},
            columns: [
                {
                    data: null,
                    title: "Nombre",
                    render: function (row) {
                        return "Semana " + row.weekNumber;
                    }
                },
                {
                    data: "description",
                    title: "Descripción"
                },
                {
                    data: "formatedDateBegin",
                    title: "Fecha Inicio"
                },
                {
                    data: "formatedDateEnd",
                    title: "Fecha Fin"
                },
                {
                    data: null,
                    title: "Estado",
                    render: function (row) {
                        if (row.isFinished) {
                            return `<span class="m-badge m-badge--metal m-badge--wide">Finalizada</span>`;
                        } else if(row.IsActive) {
                            return `<span class="m-badge  m-badge--success m-badge--wide">Activa</span>`;
                        }else {
                            return `<span class="m-badge  m-badge--info m-badge--wide">Pendiente</span>`;
                        }
                    }
                },
                {
                    data: null,
                    title: "Opciones",
                    sortable: false,
                    filterable: false,
                    render: function (row) {
                        if (row.isFinished) {
                            return `<span class="m-badge m-badge--metal m-badge--wide">Finalizada</span>`;
                        } else {
                            return `<button data-id="${row.id}" class="btn btn-primary btn-sm m-btn m-btn--icon btn-edit" title="Editar"><span><i class="la la-eye"></i><span>Gestionar días</span></span></button>`;
                        }
                        
                    }
                },
            ]
        }),
        reload: function () {
            WeeksTable.datatable.ajax.reload();
        },
        loadTable: function () {
            WeeksTable.datatable = $(WeeksTable.dataTableId).DataTable(WeeksTable.options);
        },
        events: {
            onEdit: function () {
                $(WeeksTable.dataTableId).on("click", '.btn-edit', function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/horario-semanal/semana/${id}`.proto().parseURL();
                });
            },
            init: function () {
                this.onEdit();
            }
        },
        init: function () {
            this.loadTable();
            this.events.init();
            $("#search").doneTyping(function () {
                WeeksTable.reload();
            });
        }
    };
    var modal = {
        add: {
            object: $("#add_week_modal"),
            events: {
                getDates: function () {
                    $.ajax({
                        url: "/admin/horario-semanal/obtener-fechas",
                        type: "GET",
                        contentType: false,
                        processData: false
                    })
                        .done(function (data) {
                            if(data.isValid){
                                modal.add.object.find("input[name='StartDate']").val(data.startDate);
                                modal.add.object.find("input[name='StartDate']").datepicker('setDate', data.startDate);
                                modal.add.object.find("input[name='EndDate']").val(data.endDate);
                                modal.add.object.find("input[name='EndDate']").datepicker('setDate', data.endDate);
                                modal.add.object.find("input[name='WeekNumber']").val("Semana " + data.weekNumber);
                                modal.add.object.find("input[name='WeekNumber']").attr("disabled", true);
                                modal.add.object.modal("show");
                            }else{
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text:"No se pueden crear semanas que sobrepasen el periodo establecido actual"
                                });
                            }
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
                        });
                },
                validate: function () {
                    $("#add_week_form").validate({
                        rules: {
                            StartDate: {
                                required: true,
                            },
                            EndDate: {
                                required: true,
                            },
                            Description: {
                                required: true,
                                maxlength: 100
                            },
                        },
                        submitHandler: function (formElement, e) {
                            modal.add.events.submit(formElement);
                        }
                    });
                },
                submit: function (formElement) {
                    var formData = new FormData($(formElement)[0]);
                    modal.add.object.find("button[type='submit']").addClass("m-loader m-loader--right m-loader--light").attr("disabled", true);

                    $.ajax({
                        url: "/admin/horario-semanal/agregarSemana",
                        type: "POST",
                        data: formData,
                        contentType: false,
                        processData: false,
                        success: function (data) {
                            window.location.href = `/admin/horario-semanal/semana/${data.id}`.proto().parseURL();
                        },
                        error: function (e) {
                            swal({
                                type: "error",
                                title: "Error",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                confirmButtonText: "Aceptar",
                                text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                            });
                        },
                        complete: function () {
                            modal.add.object.find("button[type='submit']").removeLoader();
                        }
                    });
                       
                },
                onHide: function () {
                    $('#add_week_modal').on('hidden.bs.modal', function (e) {
                        $("#add_week_form").trigger("reset");
                    })
                },
                onOpen: function () {
                    $('#add_week_modal').on('shown.bs.modal', function (e) {
                        modal.add.object.find("input[name='StartDate']").datepicker({
                            clearBtn: false,
                            orientation: "bottom",
                            format: _app.constants.formats.datetimepicker
                        });
                        modal.add.object.find("input[name='EndDate']").datepicker({
                            clearBtn: false,
                            orientation: "bottom",
                            format: _app.constants.formats.datetimepicker
                        });
                    })
                },
                init: function () {
                    this.validate();
                    this.onHide();
                    this.onOpen();
                    $(".btn-open-modal").on("click",function(){
                        modal.add.events.getDates();
                    });
                }
            },
            init: function () {
                this.events.init();
            }
        },
        init: function () {
            this.add.init();
        }
    };
    return {
        init: function () {
            WeeksTable.init();
            modal.init();
        }
    }
}();


$(function () {
    InitApp.init();
});