var InitApp = function () {
    var datatable = {
        postulants: {
            object: null,
            options: {
                ajax: {
                    url: `/reporte/postulantes/detallado/get`.proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;

                        data.applicationTermId = $("#select_term").val();                       
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "documentType",
                        title: "Tipo Doc.",
                    },
                    {
                        data: "document",
                        title: "Documento",
                    },
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "paternalSurname",
                        title: "Apellido paterno"
                    },
                    {
                        data: "maternalSurname",
                        title: "Apellido materno"
                    },
                    {
                        data: "name",
                        title: "Nombres"
                    },
                    {
                        data: "applicationTerm",
                        title: "Periodo de postulación"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "admissionType",
                        title: "Modalidad"
                    },
                    {
                        data: "accepted",
                        title: "¿Es ingresante?"
                    },
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function (e, dt, node, config) {
                            window.location.href = `/reporte/postulantes/detallado/excel?applicationTermId=${$("#select_term").val()}&search=${$("#search").val()}`.proto().parseURL();
                        }
                    },
                    //{
                    //    text: 'Pdf',
                    //    action: function (e, dt, node, config) {
                    //        window.location.href = `/admin/reporte-docentes/detalle/${$("#SectionId").val()}/asistencia/pdf`.proto().parseURL();
                    //    }
                    //}
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
    };
    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.postulants.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                $.ajax({
                    url: "/periodos-admision/get"
                }).done(function (result) {

                    $("#select_term").select2({
                        minimumResultsForSearch: -1,
                        data: result.items
                    });

                    if (result.selected) {
                        $("#select_term").val(result.selected).trigger("change");
                        datatable.postulants.init();
                    }

                    $("#select_term").on("change", function () {
                        datatable.postulants.reload();
                    });
                });
            }
        },
    };
    var events = {

        init: function () {
        }
    }

    return {
        init: function () {
            select.init();
            search.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});