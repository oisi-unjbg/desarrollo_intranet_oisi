var SimulationSubjectTable = function () {
    var campaignId = $("#Id").val();

    var form = {
        updateCampaign: {
            init: function () {
                $("#add-form").validate({
                    submitHandler: function (formElement, e) {
                        $("#btnUpdateCampaign").addLoader();
                        e.preventDefault();
                        $.ajax({
                            url: $(formElement).attr("action"),
                            type: "POST",
                            data: $(formElement).serialize()
                        }).done(function () {
                            toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                            $("#btnUpdateCampaign").removeLoader();
                        }).fail(function (error) {
                            toastr.error(error.responseText, _app.constants.toastr.title.error);
                            $("#btnUpdateCampaign").removeLoader();
                        }).always(function () {

                        });
                    }
                });
            }
        }
    };

    var report = {
        init: function () {
            this.pdf.init();
            this.excel.init();
        },
        pdf: {
            init: function () {
                this.events();
            },
            events: function () {
                $("#btnDownloadReport").on("click", function () {
                    report.pdf.download();
                })
            },
            download: function () {
                $("#btnDownloadReport").addLoader();
                $.fileDownload(`/welfare/campania/${campaignId}/reporte-pdf`.proto().parseURL(), {
                    httpMethod: "GET",
                })
                .done(function () {
                    $("#btnDownloadReport").removeLoader();
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                })
                    .fail(function (e) {
                    $("#btnDownloadReport").removeLoader();
                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
        },
        excel: {
            init: function () {
                this.events();
            },
            events: function () {
                $("#btnDownloadExcel").on("click", function () {
                    report.excel.download();
                })
            },
            download: function () {
                $("#btnDownloadExcel").addLoader();
                $.fileDownload(`/welfare/campania/${campaignId}/reporte-excel`.proto().parseURL(), {
                    httpMethod: "GET",
                })
                .done(function () {
                    $("#btnDownloadExcel").removeLoader();
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                })
                .fail(function (e) {
                    $("#btnDownloadExcel").removeLoader();
                    toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                });
            },
        },
    };

    var datatable = {
        participant: {
            object: null,
            options: {
                serverSide: false,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/welfare/campania/${campaignId}/datatable/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Nombres y Apellidos",
                        data: "fullname"
                    },
                    {
                        title: "Dni",
                        data: "dni"
                    },
                    {
                        title: "Teléfono",
                        data: "phone"
                    },
                    {
                        title: "Comentario",
                        data: "comment"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            //Delete
                            template += `<button type="button" `;
                            template += "class='btn btn-danger btn-delete ";
                            template += "m-btn btn-sm  m-btn--icon-only' ";
                            template += " data-id='" + data.id + "'>";
                            template += "<i class='la la-trash'></i></button>";
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
                this.events();
            },
            events: function () {
                $("#data-table").on('click', '.btn-delete', function () {
                    var id = $(this).data("id");
                    swal({
                        title: "¿Está seguro?",
                        text: "El participante será eliminado de la campaña",
                        type: "warning",
                        showCancelButton: true,
                        confirmButtonText: "Sí, eliminarlo",
                        confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        cancelButtonText: "Cancelar",
                        showLoaderOnConfirm: true,
                        preConfirm: () => {
                            return new Promise((resolve) => {
                                $.ajax({
                                    url: ("/welfare/campania/eliminar-participante").proto().parseURL(),
                                    type: "POST",
                                    data: {
                                        id: id
                                    },
                                    success: function (result) {
                                        swal({
                                            type: "success",
                                            title: "Completado",
                                            text: "El participante ha sido eliminado con exito",
                                            confirmButtonText: "Excelente"
                                        }).then(datatable.participant.reload());
                                    },
                                    error: function (errormessage) {
                                        swal({
                                            type: "error",
                                            title: "Error",
                                            confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                            confirmButtonText: "Entendido",
                                            text: "El participante presenta información relacionada"
                                        });
                                    }
                                });
                            });
                        },
                        allowOutsideClick: () => !swal.isLoading()
                    });
                });
            }
        },
        init: function () {
            this.participant.init();
        }
    };

    var modal = {
        initAdd: function () {
            $(".alumno").on("click",
                function () {

                    $('#StudentSelect').select2({
                        allowClear: true,
                        placeholder: "Buscar..",
                        ajax: {
                            type: 'GET',
                            url: ("/alumnosv2/get").proto().parseURL(),
                            delay: 1000,
                            data: function (params) {
                                return {
                                    searchValue: params.term
                                };
                            },
                            processResults: function (data) {
                                return {
                                    results: data.results
                                };
                                //return {
                                //    results: $.map(result, function (item) {
                                //        return {
                                //            text: item.text,
                                //            id: item.id
                                //        }
                                //    })
                                //};
                            },
                            escapeMarkup: function (markup) {
                                return markup;
                            },
                            minimumInputLength: 1
                        }
                    });
                    $("#StudentSelect").val(null).trigger("change");
                    $("#add_student_modal").modal("show");
                });



            $(".alumno-externo").on("click",
                function () {
                    $("#add_student_extern_modal").modal("show");
                });

            $(".btn-add").on("click", function () {
                $(".btn-add").addLoader();
                $.ajax({
                    url: `/welfare/campania/${campaignId}/agregar-participante`.proto().parseURL(),
                    type: "POST",
                    data: {
                        GuIdStudent: $("#StudentSelect").val(),
                        type: 1,
                        Comment: $("#add_student_modal textarea[name=comment]" ).val(),
                    },
                }).done(function () {
                    $(".modal").modal("hide");
                    $(".m-alert").addClass("m--hide");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    datatable.participant.reload();
                    $(".btn-add").removeLoader();
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    $(".btn-add").removeLoader();
                }).always(function () {

                });
            });

            $(".btn-addExternal").on("click", function () {
                $(".btn-addExternal").addLoader();
                $.ajax({
                    url: `/welfare/campania/${campaignId}/agregar-participante`.proto().parseURL(),
                    type: "POST",
                    data: {
                        fullname: $("#studentexternal").val(),
                        dni: $("#dni").val(),
                        phone: $("#phone").val(),
                        comment: $("#comment2").val(),
                        type: 2
                    },
                }).done(function () {
                    $(".modal").modal("hide");
                    $(".m-alert").addClass("m--hide");
                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                    datatable.participant.reload();
                    $(".btn-addExternal").removeLoader();
                }).fail(function (error) {
                    toastr.error(error.responseText, _app.constants.toastr.title.error);
                    $(".btn-addExternal").removeLoader();
                }).always(function () {

                });
            });

            
        }
    };

    var select = {
        init: function () {
            $.ajax({
                type: "GET",
                url: "/welfare/campania/encargados".proto().parseURL()
            }).done(function (result) {
                $("#userrole").select2({
                    data: result.items
                }).val($("#UserId").val()).trigger("change");
            });


        }
    }

    var dates = {
        init: function () {
            $("#DateInitTime").datetimepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
            $("#DateFinishTime").datetimepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datetimepicker
            });
        }
    }

    return {
        init: function () {
            datatable.init();
            select.init();
            dates.init();
            modal.initAdd();
            report.init();
            form.updateCampaign.init();
        }
    }
}();

$(function () {
    SimulationSubjectTable.init();
});