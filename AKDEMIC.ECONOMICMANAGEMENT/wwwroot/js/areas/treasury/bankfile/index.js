var InitApp = function () {

    var datatable = {
        payments: {
            object: null,
            options: {
                responsive: true,
                processing: true,
                serverSide: false,
                filter: false,
                lengthChange: false,
                paging: false,
                pageLength: 100,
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
                data: [],
                columns: [
                    {
                        title: "Cuenta",
                        data: "account"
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
                            return `${data.userCode} <input name="documents[${meta.row}].UserId" hidden value="${data.userId}" />`;
                        }
                    },
                    {
                        title: "Nombre",
                        data: "user"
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
                        data: "totalAmount",
                        render: function (data) {
                            return "S/. " + data.toFixed(2);
                        }
                    }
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
                $("#process-form").validate();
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

                if (filesDatatable.files.length <= 0) {
                    toastr.error("No se ha adjuntando ningùn archivo.", "Error!");
                    return;
                }
                mApp.block("#file-form");
                mApp.block("#table_sec_portlet");
                var formData = new FormData();
                for (var i = 0; i < filesDatatable.files.length; i++) {
                    //formData.append(`files[${i}]`, filesDatatable.files[i].file);
                    formData.append(`files`, filesDatatable.files[i].file);
                }

                $.ajax({
                    url: "/admin/carga-banco/cargar",
                    type: "post",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function (data) {
                        datatable.payments.reload(data);
                        $("#payments-portlet").removeClass("m--hide");

                    })
                    .fail(function (error) {
                        toastr.error("Error al procesar los datos.", "Error!");
                        $("#termAlert").removeClass("m--hide").show();
                        $("#payments-portlet").addClass("m--hide");
                    })
                    .always(function () {
                        mApp.unblock("#file-form");
                        mApp.unblock("#table_sec_portlet");
                    });
            });
        },
        init: function () {
            events.processData();
        }
    };

    return {
        init: function () {
            datatable.payments.init();
            form.init();
            filesDatatable.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});