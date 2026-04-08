var InitApp = function () {

    var datatable = {
        terms: {
            object: null,
            options: {
                ajax: {
                    url: "/reporte/postulantes/test-voacional/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.search = $("#search").val();
                        data.applicationTermId = $("#applicationTerms").val();
                    }
                },
                columns: [
                    {
                        data: "postulant",
                        title: "Nombre Postulante"
                    },
                    {
                        data: "applicationTerm",
                        title: "Periodo"
                    },
                    {
                        data: "postulantcareer",
                        title: "Esc. que postuló",
                        orderable: false
                    },
                    {
                        data: "career",
                        title: "Escuela",
                        orderable: false
                    },
                    {
                        data: "score",
                        title: "Puntaje obtenido",
                        orderable: false
                    },
                ],
                rowGroup: {
                    dataSrc: "postulant"
                },
                columnDefs: [
                    {
                        visible: false,
                        targets: 0
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    'excel', 'pdf'
                ]

            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.terms.reload();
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
                    url: ("/procesos-admision/get").proto().parseURL()
                }).done(function (result) {
                    $("#applicationTerms").select2({
                        data: result,
                    }).on("change", function () {
                        datatable.terms.reload();
                    });
                });
            }
        }
    };


    return {
        init: function () {
            datatable.terms.init();
            search.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});