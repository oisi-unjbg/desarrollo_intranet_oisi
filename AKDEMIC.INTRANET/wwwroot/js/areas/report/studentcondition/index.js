var initApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                pageLength: 50,
                ajax: {
                    url: "/reporte/estudiantes-condicion/get",
                    type: "GET",
                    data: function (data) {
                        delete data.columns;

                        data.termId = $("#term_select").val();
                        data.condition = $("#condition_select").val();
                    }
                },
                columns: [
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Código",
                        data: "username"
                    },
                    {
                        title: "Nombre Completo",
                        data: "fullname"
                    },
                    {
                        title: "Ciclo",
                        data: "academicYear"
                    },
                    {
                        title: "Condición",
                        data: "condition"
                    }                    
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: "Excel",
                        action: function () {
                            var termId = $("#term_select").val();
                            var condition = $("#condition_select").val();

                            var url = `/reporte/estudiantes-condicion/get-excel?termId=${termId}&condition=${condition}`.proto().parseURL();
                            window.open(url, "_blank");
                        }
                    },
                    {
                        text: "Pdf",
                        action: function () {
                            var termId = $("#term_select").val();
                            var condition = $("#condition_select").val();

                            var url = `/reporte/estudiantes-condicion/get-pdf?termId=${termId}&condition=${condition}`.proto().parseURL();
                            window.open(url, "_blank");
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#term_select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term_select").val(data.selected);
                        $("#term_select").trigger("change.select2");
                    }

                    datatable.students.init();

                    $("#term_select").on("change", function (e) {
                        datatable.students.reload();
                    });
                });
            }
        },
        condition: {
            init: function () {
                $("#condition_select").select2({
                    minimumResultsForSearch: -1
                }).on("change", function () {
                    datatable.students.reload();
                })
            }
        },
        init: function () {
            select.term.init();
            select.condition.init();
        }
    };

    return {
        init: function () {
            select.init();
        }
    };
}();

$(function () {
    initApp.init();
});