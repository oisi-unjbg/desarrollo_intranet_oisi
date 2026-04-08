var InitApp = function () {
    var ExchangeAgreementTable = {
        datatable: null,
        dataTableId: "#agreement-datatable",
        options: {
            ajax: {
                url: `/admin/convenios/get`.proto().parseURL(),
                type: "GET",
                dataType: "JSON",
                data: function (data) {
                    delete data.columns;
                    var statusId = ($("#selectStatus").val() == "") ? 0 : $("#selectStatus").val();
                    var typeId = ($("#select-type").val() == "") ? 0 : $("#select-type").val();

                    data.startDate = $("#StartDate").val();
                    data.statusId = statusId;
                    data.type = typeId;
                    data.search = $("#search").val();
                    data.careerId = $("#career_select").val();
                    data.facultyId = $("#faculty_select").val();
                }
            },
            pageLength: 50,
            orderable: [],
            columns: [
                {
                    data: "name",
                    title: "Nombre"
                },
                {
                    data: "startDate",
                    title: "Fecha Inicio"
                },
                {
                    data: "endDateformatted",
                    title: "Fecha Fin"
                },
                {
                    data: null,
                    title: "Estado",
                    render: function (row) {
                        var status = private.ExchangeAgreementStatus;
                        return '<span class="m-badge ' + status[row.status].class + ' m-badge--wide">' + status[row.status].title + "</span>";
                    }
                },
                {
                    data: null,
                    title: "Opciones",
                    sortable: false,
                    filterable: false,
                    render: function (row) {
                        return AddDetailsButton(row.id) + AddEditButton(row.id) + AddDeleteButton(row.id);
                    }
                },
            ],
            dom: 'Bfrtip',
            buttons: [
                {
                    text: 'Excel',
                    action: function () {
                        var statusId = ($("#selectStatus").val() == "") ? 0 : $("#selectStatus").val();
                        var typeId = ($("#select-type").val() == "") ? 0 : $("#select-type").val();

                        var startDate = $("#StartDate").val();
                        var statusId = statusId;
                        var type = typeId;
                        var search = $("#search").val();

                        var button = $(this)[0].node;
                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                        $.fileDownload(`/admin/convenios/reporte-excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    startDate: startDate,
                                    statusId: statusId,
                                    type: type,
                                    search: search,
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {
                        })
                            .fail(function () {
                                toastr.error("Error al descargar el archivo", "Error");
                            })
                            .always(function () {
                                $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                            });
                    }
                },
                {
                    text: 'PDF',
                    action: function () {
                        var statusId = ($("#selectStatus").val() == "") ? 0 : $("#selectStatus").val();
                        var typeId = ($("#select-type").val() == "") ? 0 : $("#select-type").val();

                        var startDate = $("#StartDate").val();
                        var statusId = statusId;
                        var type = typeId;
                        var search = $("#search").val();

                        var button = $(this)[0].node;
                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                        $.fileDownload(`/admin/convenios/reporte-pdf`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    startDate: startDate,
                                    statusId: statusId,
                                    type: type,
                                    search: search,
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {
                            console.log("entro");
                        })
                            .fail(function () {
                                toastr.error("Error al descargar el archivo", "Error");
                            })
                            .always(function () {
                                $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                            });
                    }
                },
            ]
        },
        reload: function () {
            ExchangeAgreementTable.datatable.ajax.reload();
        },
        loadTable: function () {
            ExchangeAgreementTable.datatable = $(ExchangeAgreementTable.dataTableId).DataTable(ExchangeAgreementTable.options);
        },
        events: {
            onEdit: function () {
                $(ExchangeAgreementTable.dataTableId).on("click", '.btn-edit-standard', function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/convenios/editar/${id}`.proto().parseURL();
                });
            },
            onDetails: function () {
                $(ExchangeAgreementTable.dataTableId).on("click", '.btn-details-standard', function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/convenios/detalle/${id}`.proto().parseURL();
                });
            },
            onPostulants: function () {
                $(ExchangeAgreementTable.dataTableId).on("click", '.btn-postulants', function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/postulantes/${id}`.proto().parseURL();
                });
            },
            onRenovate: function () {
                $(ExchangeAgreementTable.dataTableId).on("click", '.btn-custom-standard', function () {
                    var id = $(this).data("id");
                    window.location.href = `/admin/convenios/renovar/${id}`.proto().parseURL();
                });
            },
            onDelete: function () {
                $(ExchangeAgreementTable.dataTableId).on("click", '.btn-delete-standard', function () {
                    var id = $(this).data("id");

                    private.swal.objects["exchangeArrengement-swal-delete"] = swal({
                        title: _app.constants.swal.title.delete,
                        type: "warning",
                        showCancelButton: true,
                        showLoaderOnConfirm: true
                    })
                        .then(function (result) {
                            if (result.value) {
                                $.ajax({
                                    type: "POST",
                                    url: `/admin/convenios/eliminar/${id}`.proto().parseURL()
                                })
                                    .always(function (data, textStatus, jqXHR) {
                                        swal.close();
                                    })
                                    .done(function (data, textStatus, jqXHR) {
                                        //reload table
                                        ExchangeAgreementTable.reload();
                                        toastr.success(_app.constants.toastr.message.success.delete, _app.constants.toastr.title.success);
                                    })
                                    .fail(function (jqXHR, textStatus, errorThrown) {
                                        toastr.error("Esta Beca/convenio tiene una publicación", _app.constants.toastr.title.error);
                                    });
                            }
                        });
                });
            },
            init: function () {
                this.onEdit();
                this.onDelete();
                this.onDetails();
                this.onRenovate();
                this.onPostulants();

                $(ExchangeAgreementTable.dataTableId).on("click", '.btn-ending', function () {
                    swal({
                        title: "Convenio próximo a vencer",
                        text: "Le queda una semana o menos a este convenio que está por vencer",
                        type: "warning",
                        confirmButtonText: "Entendido"
                    });
                });
            }
        },
        init: function () {
            this.loadTable();
            this.events.init();
            $("#search").doneTyping(function () {
                ExchangeAgreementTable.reload();
            });
        }
    };
    var SelectType = {
        Init: function () {
            $.ajax({
                url: (`/convenios/getType`).proto().parseURL()
            }).done(function (data) {
                $("#select-type").select2({
                    data: data.items,
                    minimumResultsForSearch: -1,
                    placeholder: "Seleccione un tipo",
                    allowClear: true,
                }).select2();
                $("#select-type").change(function () {
                    ExchangeAgreementTable.reload();
                });
            });


            $("#career_select").select2({
                disabled: true,
                placeholder: "Seleccione carrera"
            });

            $("#faculty_select").on("change", function () {
                ExchangeAgreementTable.reload();

                var facultyId = $(this).val();
                if (facultyId != null && facultyId != undefined && facultyId != "") {
                    $.ajax({
                        url: `/carreras/get?fid=${facultyId}`
                    })
                        .done(function (e) {
                            e.items.unshift({ id: '0', text: 'Todos' });
                            $("#career_select").empty();
                            $("#career_select").select2({
                                data: e.items,
                                disabled: false,
                                placeholder: "Seleccione carrera"
                            });
                        })
                }

            })

            $("#career_select").on("change", function () {
                ExchangeAgreementTable.reload();
            })

            $.ajax({
                url: "/facultades/get"
            })
                .done(function (data) {
                    data.items.unshift({id : '0', text : 'Todos'});
                    $("#faculty_select").select2({
                        data: data.items,
                        placeholder: "Seleccione facultad"
                    });
                })
        },
    };
    var SelectStatus = {
        Init: function () {
            $.ajax({
                url: (`/convenios/getExchangeStatus`).proto().parseURL()
            }).done(function (data) {
                $("#selectStatus").select2({
                    data: data.items,
                    minimumResultsForSearch: -1,
                    placeholder: "Seleccione un estado",
                    allowClear: true,
                });
                $("#selectStatus").change(function () {
                    ExchangeAgreementTable.reload();
                });
            });
        },
    };
    var inputDate = {
        Init: function () {
            $("#StartDate").datepicker({
                autoclose: true,
            }).on('changeDate', function (selected) {
                ExchangeAgreementTable.reload();
            }).on('change', function (selected) {
                ExchangeAgreementTable.reload();
            });
        },
    };
    var private = {
        swal: {
            getObject: function (key) {
                return private.swal.objects[key];
            },
            objects: {}
        },
        ExchangeAgreementStatus: {
            "1": { "title": "Vigente", "class": " m-badge--success" },
            "2": { "title": "Pendiente", "class": " m-badge--info" },
            "3": { "title": "Próximo a vencer", "class": " m-badge--warning" },
            "4": { "title": "Vencido", "class": " m-badge--danger" },
        },
        AgreementType: {
            "1": { "title": "Movilidad", "class": " m-badge--success" },
            "2": { "title": "Investigación", "class": " m-badge--info" },
            "3": { "title": "Asociación", "class": " m-badge--info" },
            "4": { "title": "Académicos", "class": " m-badge--info" },
            "5": { "title": "Responsabilidad Social", "class": " m-badge--info" },
            "6": { "title": "Otros", "class": " m-badge--info" },
        }
    };
    return {
        init: function () {
            SelectType.Init();
            SelectStatus.Init();
            inputDate.Init();
            ExchangeAgreementTable.init();
        }
    }
}();


$(function () {
    InitApp.init();
});