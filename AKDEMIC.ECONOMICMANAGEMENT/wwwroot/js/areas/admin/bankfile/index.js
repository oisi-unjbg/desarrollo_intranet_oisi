var InitApp = function () {   
    const initProgressBar = "initProgressBar";
    const updateProgressBar = "updateProgressBar";
    const completed = "completed";
    const exception = "exception";
    const connected = "connected";
    const hubUrl = "/hubs/progress";
    const signalRConnection = new signalR.HubConnectionBuilder()
        .withUrl(hubUrl)
        .configureLogging(signalR.LogLevel.Information)
        .build();

    const iReconnnect = 5;
    let iReTry = 0;
    let clientId = "";

    // Open SignalR Connection
    async function openConnection() {
        signalRConnection.on(connected, () => {
            var r = /.*\=(.*)/;
            clientId = r.exec(signalRConnection.connection.transport.webSocket.url)[1];
        });

        signalRConnection.on(initProgressBar, function (data) {
            $("#bar").css({ width: data + "%" });
            $("#bar").html(data + "%");
        });

        signalRConnection.on(updateProgressBar, function (data) {
            progressBar.update(data);
        });

        signalRConnection.on(completed, () => {
            progressBar.stop();
        });

        signalRConnection.on(exception, (info) => {
            console.log(info.message);
        });

        await signalRConnection.start()
            .catch(function (err) {
                console.log("Error Connecting: " + err.toString());
                if (iReTry < iReconnnect) {
                    iReTry++;
                    console.log("Attempting to Reconnect");
                    setTimeout(() => openConnection(), 5000);
                } else {
                    console.log("Exhausted all attempts to reconnect...");
                }
                return;
            });
    }

    signalRConnection.onclose(async () => {
        console.log("Lost Connection.  Attempting To Reconnect...");
        await openConnection();
    });

    var datatable = {
        payments: {
            object: null,
            options: {
                bInfo: true,
                responsive: true,
                processing: true,
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: true,
                pageLength: 50,
                ordering: true,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                data: [],
                columns: [
                    {
                        title: "Cuenta",
                        data: null,
                        render: function (data, type, full, meta) {
                            var account = data.currentAccountName == null ? "-" : data.currentAccountName;

                            return `${account} <input name="documents[${meta.row}].CurrentId" hidden value="${data.currentId}" />`
                                + ` <input name="documents[${meta.row}].Time" hidden value="${data.time}" />`
                                + ` <input name="documents[${meta.row}].BankAgentCode" hidden value="${data.bankAgentCode}" />`
                                + ` <input name="documents[${meta.row}].BankCashierCode" hidden value="${data.bankCashierCode}" />`
                                + ` <input name="documents[${meta.row}].BankCondition" hidden value="${data.bankCondition}" />`;
                        }
                    },
                    {
                        title: "Código",
                        data: null,
                        render: function (data, type, full, meta) {
                            return `${data.code} <input name="documents[${meta.row}].ConceptId" hidden value="${data.conceptId}" />`;
                        }
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Usuario",
                        data: null,
                        render: function (data, type, full, meta) {
                            return `${data.userCode} <input name="documents[${meta.row}].UserId" hidden value="${data.userId}" />`
                                + `<input name="documents[${meta.row}].ClientId" hidden value="${data.clientId}" />`;
                        }
                    },
                    {
                        title: "Nombre",
                        data: "userFullName"
                    },
                    {
                        title: "Fecha",
                        data: null,
                        render: function (data, type, full, meta) {
                            return `${data.date} <input name="documents[${meta.row}].Date" hidden value="${data.date}" />`;
                        }
                    },
                    {
                        title: "Monto",
                        data:null,
                        render: function (data, type, full, meta) {
                            return `S/. ${data.amount.toFixed(2)} <input name="documents[${meta.row}].Amount" hidden value="${data.amount}" />`
                                + ` <input name="documents[${meta.row}].SecuenceCode" hidden value="${data.secuenceCode}" />`;
                        }
                    },
                ],
                dom: 'Bfrtip',
                buttons: [
                    'csv', 'excel', 'pdf'
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function (data) {
                this.object.clear().rows.add(data.data).draw();
                this.object.columns.adjust().draw();
            },
            clear: function () {
                this.object.clear();
                this.object.columns.adjust().draw();
            }
        },
        invalidpayments: {
            object: null,
            options: {
                bInfo: true,
                responsive: true,
                processing: true,
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: true,
                pageLength: 50,
                ordering: true,
                orderMulti: false,
                columnDefs: [
                    { "orderable": false, "targets": [] }
                ],
                data: [],
                columns: [
                    {
                        title: "Cuenta",
                        data: null,
                        render: function (data, type, full, meta) {
                            if (data.currentAccountName == null)
                                return "-";
                            return `${data.currentAccountName}`;
                        }
                    },
                    {
                        title: "Código",
                        data: null,
                        render: function (data, type, full, meta) {
                            return `${data.code}`;
                        }
                    },
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Usuario",
                        data: null,
                        render: function (data, type, full, meta) {
                            return `${data.userCode}`;
                        }
                    },
                    {
                        title: "Nombre",
                        data: "userFullName"
                    },
                    {
                        title: "Fecha",
                        data: null,
                        render: function (data, type, full, meta) {
                            return `${data.date}`;
                        }
                    },
                    {
                        title: "Monto",
                        data: null,
                        render: function (data, type, full, meta) {
                            return `S/. ${data.amount.toFixed(2)}`;
                        }
                    },
                ],
                dom: 'Bfrtip',
                //buttons: [
                //    'csv', 'excel', 'pdf'
                //]
            },
            init: function () {
                this.object = $("#invalid-data-table").DataTable(this.options);
            },
            reload: function (data) {
                this.object.clear().rows.add(data.data).draw();
                this.object.columns.adjust().draw();
            },
            clear: function () {
                this.object.clear();
                this.object.columns.adjust().draw();
            }
        }
    };

    var form = {
        load: {
            init: function () {
                $("#file-form").validate({
                    submitHandler: function (e) {
                        filesDatatable.events.add();
                    }
                });
            }
        },
        process: {
            init: function () {
                $("#process-form").validate({
                    submitHandler: function (e) {

                        if (datatable.invalidpayments.object.data().count() > 0) {
                            swal({
                                title: "Existen pagos inválidos",
                                text: "Se procesará la lista completa de pagos válidos e inválidos. ¿Desea continuar?",
                                type: "warning",
                                showCancelButton: true,
                                confirmButtonText: "Si",
                                confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                cancelButtonText: "Cancelar"
                            }).then(function (result) {
                                if (result.value) {
                                    form.process.submit();
                                }
                            });
                        }
                        else {
                            form.process.submit();
                        }

                        return false;
                    }
                });
            },
            submit: function () {
                mApp.block("#file-form");
                mApp.block("#table_sec_portlet");
                mApp.block("#payments-portlet");

                $.ajax({
                    url: "/admin/carga-banco/procesar".proto().parseURL(),
                    type: "POST"
                })
                    .done(function (url) {
                        window.location.href = url;
                    })
                    .fail(function (error) {
                        var message = "Error al procesar los datos.";
                        if (error.responseText !== null && error.responseText !== "")
                            message = error.responseText;

                        toastr.error(message, "Error");
                    })
                    .always(function () {
                        mApp.unblock("#file-form");
                        mApp.unblock("#table_sec_portlet");
                        mApp.unblock("#payments-portlet");
                    });
            }
        },
        init: function () {
            this.load.init();
            this.process.init();
        }
    };

    var filesDatatable = {
        files: [],
        object: null,
        options: {
            dom: "<'top'i>rt<'bottom'lp><'clear'>",
            language: {
                "sProcessing": "<div class='m-blockui' style='display: inline; background: none; box-shadow: none;'><span>Cargando...</span><span><div class='m-loader  m-loader--brand m-loader--lg'></div></span></div>",
                "sLengthMenu": "Mostrar _MENU_ registros",
                "sZeroRecords": "No se encontraron resultados",
                "sEmptyTable": "Ningún dato disponible en esta tabla",
                "sInfo": "Mostrando _START_ - _END_ de _TOTAL_ registros",
                "sInfoEmpty": "Mostrando 0 - 0 de 0 registros",
                "sInfoFiltered": "(filtrado de _MAX_ registros)",
                "sInfoPostFix": "",
                "sSearch": "Buscar:",
                "sUrl": "",
                "sInfoThousands": ",",
                "sLoadingRecords": "Cargando...",
                "oPaginate": {
                    "sFirst": "<i class='la la-angle-double-left'></i>",
                    "sLast": "<i class='la la-angle-double-right'></i>",
                    "sNext": "<i class='la la-angle-right'></i>",
                    "sPrevious": "<i class='la la-angle-left'></i>"
                },
                "oAria": {
                    "sSortAscending": ": Activar para ordenar la columna de manera ascendente",
                    "sSortDescending": ": Activar para ordenar la columna de manera descendente"
                }
            },
            lengthMenu: [10, 25, 50],
            orderMulti: false,
            pagingType: "full_numbers",
            processing: true,
            responsive: true,
            serverSide: false
        },
        events: {
            add: function () {
                var file = $("#input_file")[0].files[0];

                for (var i = 0; i < $("#input_file")[0].files.length; i++) {
                    var filetest = $("#input_file")[0].files[i];
                    console.log(filetest.name.toLowerCase());                    
                }

                var fileName = file.name;

                var data = {
                    Id: filesDatatable.files.length,
                    name: fileName,
                    file: file
                };

                filesDatatable.files.push(data);
                filesDatatable.object.row.add([
                    fileName,
                    "<button type='button' data-id='" + data.Id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>"
                ]).draw(false);
                toastr.success("Archivo Agregado", "Hecho!");
                $("#input_file").val("");
                $(".custom-file-label").text("Seleccione un archivo");
            },
            delete: function () {
                $("#table_files").on("click", ".btn-delete", function () {
                    var id = $(this).data("id");
                    var trParent = $(this).parent().parent();
                    var file = filesDatatable.files.filter((v) => v.Id === id)[0];
                    var indexOf = filesDatatable.files.indexOf(file);
                    filesDatatable.files.splice(indexOf, 1);
                    filesDatatable.object.row(trParent).remove().draw(false);
                });
            }
        },
        init: function () {
            filesDatatable.object = $("#table_files").DataTable(filesDatatable.options);
            filesDatatable.events.delete();
        }
    };

    var events = {
        processData: function () {
            $("#process_data").click(function () {
                $(".m-alert").addClass("m--hide");
                $("#error-list-container").addClass("m--hide");
                $("#error-list").html("");

                if (filesDatatable.files.length <= 0) {
                    toastr.error("No se ha adjuntando ningùn archivo.", "Error!");
                    return;
                }
                mApp.block("#file-form");
                mApp.block("#table_sec_portlet");
                var formData = new FormData();
                for (var i = 0; i < filesDatatable.files.length; i++) {
                    formData.append(`files`, filesDatatable.files[i].file);
                }
                formData.append(`formatId`, $("#format-select").val());
                progressBar.start();

                $.ajax({
                    url: "/admin/carga-banco/cargar/" + clientId,
                    type: "post",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (data) {
                        datatable.payments.reload(data.item1);
                        datatable.invalidpayments.reload(data.item2);

                        payments = data.item1.data;

                        if (data.item1.recordsTotal != 0 || data.item2.recordsTotal != 0) {
                            $("#payments-portlet").removeClass("m--hide");
                        }
                        else
                            $("#payments-portlet").addClass("m--hide");

                        if (data.error != null && data.error != "") {
                            swal({
                                type: "warning",
                                title: "Advertencia",
                                text: data.error,
                                confirmButtonText: "Entendido"
                            });

                            $("#error-list-container").removeClass("m--hide");
                            $("#error-list").html(data.error);
                        }
                        else {
                            $("#error-list-container").addClass("m--hide");
                            $("#error-list").html("");
                        }

                    })
                    .fail(function (error) {
                        toastr.error("Error al procesar los datos.","Error!");
                        $("#termAlert").removeClass("m--hide").show();
                        $("#payments-portlet").addClass("m--hide");
                    })
                    .always(function () {
                        mApp.unblock("#file-form");
                        mApp.unblock("#table_sec_portlet");

                        progressBar.stop();
                    });
            });
        },
        processInvalidData: function () {
            $("#process-invalid-data").click(function () {

                mApp.block("#payments-portlet");

                $.ajax({
                    url: "/admin/carga-banco/procesar-invalidos",
                    type: "post"
                })
                    .done(function (data) {
                        datatable.invalidpayments.reload(data);

                        swal({
                            type: "success",
                            title: "Pagos inválidos procesados",
                            text: "Se procesaron los pagos inválidos sastisfactoriamente. Por favor revisar la lista de Pagos por Validar",
                            confirmButtonText: "Entendido"
                        });
                    })
                    .fail(function (error) {
                        toastr.error("Error al procesar los datos.", "Error!");
                    })
                    .always(function () {
                        mApp.unblock("#payments-portlet");
                    });
            });
        },
        init: function () {
            events.processData();
            events.processInvalidData();

            $("#input_file").change(function () {
                for (var i = 0; i < this.files.length; i++) {
                    var file = this.files[i];
                    //console.log(file.name.toLowerCase());

                    var fileName = file.name;

                    var data = {
                        Id: filesDatatable.files.length,
                        name: fileName,
                        file: file
                    };

                    filesDatatable.files.push(data);
                    filesDatatable.object.row.add([
                        fileName,
                        "<button type='button' data-id='" + data.Id + "' class='btn btn-danger btn-sm m-btn--icon btn-delete'><i class='la la-trash'></i></button>"
                    ]);
                }

                filesDatatable.object.draw(false);
                toastr.success("Archivo Agregado", "Hecho!");
                $("#input_file").val("");
                $(".custom-file-label").text("Seleccione un archivo");
            });
        }
    };

    var progressBar = {
        start: function () {
            $("#bar").css({ width: "0%" });
            $("#bar").html("0%");
            $("#progress").show();
        },
        update: function (value) {
            $("#bar").css({ width: value + "%" });
            $("#bar").html(value + "%");
        },
        stop: function () {
            $("#bar").css({ width: "100%" });
            $("#bar").html("100%");

            $('#progress').delay(5000).fadeOut('slow');
        }
    };

    var select = {
        format: {
            init: function () {
                $.ajax({
                    url: "/admin/carga-banco/obtener-formatos-carga".proto().parseURL()
                }).done(function (data) {
                    $("#format-select").select2({
                        data: data,
                        minimumResultsForSearch: 10
                    });

                    $("#format-select").on("change", function (e) {
                        $.ajax({
                            url: "/admin/carga-banco/ultima-fecha".proto().parseURL(),
                            data: {
                                formatId: $("#format-select").val()
                            }
                        }).done(function (data) {
                            $("#date-text").html(data);
                        });
                    });

                    $("#format-select").trigger("change");
                });
            }
        }
    };

    return {
        init: function () {
            datatable.payments.init();
            datatable.invalidpayments.init();
            form.init();
            filesDatatable.init();
            events.init();

            select.format.init();

            openConnection();
        }
    };
}();

$(function () {
    InitApp.init();
});