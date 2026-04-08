var InitApp = function () {
    var datatable = {
        classrooms: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/reporte_ambientes/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.termId = $("#terms").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Descripción",
                        data: "description"
                    },
                    {
                        title: "Capacidad",
                        data: "capacity"
                    },
                    {
                        title: "Facultad",
                        data: "facultyName"
                    },
                    {
                        title: "Edificio",
                        data: "buildingName"
                    },
                    {
                        title: "Campus",
                        data: "campusName"
                    },
                    {
                        title: "Secciones",
                        data: "sectionCount"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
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
                $("#data-table").on('click', '.btn-download-information', function () {
                    var id = $(this).data("id");
                    
                });
            }
        },
        init: function () {
            this.classrooms.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.classrooms.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.terms.init();
        },
        terms: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/periodos/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items,
                    });
                });
            },
            events: function () {
                $("#terms").on("change", function () {
                    datatable.classrooms.reload();
                });
            }
        }
    };
    return {
        init: function () {
            datatable.init();
            search.init();
            select.init();
        }
    }
}();

$(function () {
    InitApp.init();
})