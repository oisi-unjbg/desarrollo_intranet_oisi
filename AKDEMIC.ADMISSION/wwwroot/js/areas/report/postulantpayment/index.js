var InitApp = function () {
        
    var datatable = {
        postulants: {
            object: null,
            options: {
                pageLength: 50,
                serverSide: false,
                ajax: {
                    url: "/reporte/pago-postulante/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.applicationTermId = $("#applicationTerm_select").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Proceso",
                        data: "applicationTerm"
                    },
                    {
                        title: "Documento",
                        data: "document"
                    },
                    {
                        title: "Nombre completo",
                        data: "name"
                    },
                    {
                        title: "Modalidad",
                        data: "admissionType"
                    },
                    {
                        title: "Pago",
                        data: "operationCode"
                    },
                    {
                        title: "F. Pago",
                        data: null,
                        render: function (data, type, row) {
                            if (type === 'display') {
                                return data.paymentDateText;
                            }
                            return data.paymentDate;
                        },
                    },
                ]
            },
            init: function () {
                datatable.postulants.object = $("#data-table").DataTable(datatable.postulants.options);
            },
            reload: function () {
                datatable.postulants.object.ajax.reload();
            }
        }
    };

    var select = {
        applicationTerm: {
            init: function () {
                $.ajax({
                    url: ("/periodos-admision/get").proto().parseURL()
                }).done(function (data) {
                    $("#applicationTerm_select").select2({
                        placeholder: "Procesos de admisión",
                        data: data.items,
                        selected: data.selected
                    });

                    if (data.selected != null) {
                        $("#applicationTerm_select").val(data.selected).trigger("change");
                    }

                    //datatable.postulants.init();

                    //$("#applicationTerm_select").on("change", function () {
                    //    datatable.postulants.reload();
                    //});
                });
            }
        },
        init: function () {
            select.applicationTerm.init();
        }
    };

    var events = {
        init: function () {
            //$("#search").doneTyping(function () {
            //    datatable.postulants.reload();
            //});

            $('#btn-show').click(function () {
                var search = $('#search').val();
                if (search == null || search == '') {

                    swal({
                        type: "error",
                        title: "Error",
                        //confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                        //confirmButtonText: "Entendido",
                        text: "Debe ingresar un código de operación"
                    });

                    return false;
                }
                if (datatable.postulants.object == null) {
                    datatable.postulants.init();
                }
                else
                    datatable.postulants.reload();
            });
        }
    }

    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});
