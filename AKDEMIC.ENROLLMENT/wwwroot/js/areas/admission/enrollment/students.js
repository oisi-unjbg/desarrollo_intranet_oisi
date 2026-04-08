var CareerTable = function () {
    var datatable;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: ("/matricula/admision/alumnos/" + $("#careerId").val() + "/get").proto().parseURL()
                }
            }
        },
        columns: [
            {
                field: "code",
                title: "Código"
            },
            {
                field: "name",
                title: "Estudiante"
            },
            {
                field: "progress",
                title: "Estado matrícula",
                template: function (row) {

                    if (row.progress >= 1) {
                        return '<span class="m-badge m-badge--success m-badge--wide">Completa</span>';
                    } else {
                        if (row.progress == 0) {
                            return '<span class="m-badge m-badge--danger m-badge--wide">Sin matrícula</span>';
                        } else {
                            return '<span class="m-badge m-badge--warning m-badge--wide">Parcial</span>';
                        }
                    }                    
                }
            },
            {
                field: "options",
                title: "Detalle",
                template: function (row) {
                    return '<button data-id="' + row.id + '" class="btn btn-warning btn-sm m-btn m-btn--icon detail"><span><i class="la la-file-text"></i><span> Detalle </span></span></button>';
                }
            },
            {
                field: "options2",
                title: "Editar",
                template: function (row) {
                    return '<a href="' + ("/matricula/admision/alumnos/editar/" + row.id).proto().parseURL() + '" class="btn btn-info btn-sm m-btn m-btn--icon start"><span><i class="la la-file-text"></i><span> Editar secciones </span></span></button>';
                }
            }
        ]
    }

    var showDetailModal = function (id) {
        $("#sections_modal").modal("show");
        SectionsTable.init(id);
    }

    return {
        init: function () {
            datatable = $("#students_table").mDatatable(options);

            $("#students_table")
                .on("click", ".detail", function () {
                    showDetailModal($(this).data("id"));
                });
        },
        reloadTable: function () {
            datatable.reload();
        }
    }
}();

var SectionsTable = function () {
    var datatable;
    var options = {
        data: {
            source: {
                read: {
                    method: "GET",
                    url: null
                }
            }
        },
        sortable: false,
        pagination: false,
        columns: [
            {
                field: "code",
                width: 70,
                title: "Código"
            },
            {
                field: "course",
                title: "Curso"
            },
            {
                field: "section",
                width: 70,
                title: "Sección"
            },
            {
                field: "options",
                title: "Aforo",
                template: function (row) {
                    return row.students + "/" + row.vacancies;
                }
            }
        ]
    }

    return {
        init: function (id) {
            options.data.source.read.url = ("/matricula/admision/alumnos/detalle/" + id).proto().parseURL();

            if (datatable !== undefined && $.trim($("#sections_table").html()).length) datatable.destroy();

            datatable = $("#sections_table").mDatatable(options);
            datatable.adjustCellsWidth();
        }
    }
}();

var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                serverSide: false,
                ajax: {
                    url: ("/matricula/admision/alumnos/" + $("#careerId").val() + "/get").proto().parseURL(),
                    type: "GET",
                    dataSrc: "",
                    data: function (data) {
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: null,
                        title: "Estado matrícula",
                        render: function (row) {

                            if (row.progress >= 1) {
                                return '<span class="m-badge m-badge--success m-badge--wide">Completa</span>';
                            } else {
                                if (row.progress == 0) {
                                    return '<span class="m-badge m-badge--danger m-badge--wide">Sin matrícula</span>';
                                } else {
                                    return '<span class="m-badge m-badge--warning m-badge--wide">Parcial</span>';
                                }
                            }
                        }
                    },
                    {
                        data: null,
                        title: "Detalle",
                        orderable: false,
                        width: "200px",
                        render: function (row) {
                            return '<button data-id="' + row.id + '" class="btn btn-warning btn-sm m-btn m-btn--icon detail"><span><i class="la la-file-text"></i><span> Detalle </span></span></button>';
                        }
                    },
                    {
                        data: null,
                        title: "Editar",
                        orderable: false,
                        width: "200px",
                        render: function (row) {
                            return '<a href="' + ("/matricula/admision/alumnos/editar/" + row.id).proto().parseURL() + '" class="btn btn-info btn-sm m-btn m-btn--icon start"><span><i class="la la-file-text"></i><span> Editar secciones </span></span></button>';
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);

                this.object
                    .on("click", ".detail", function () {
                        showDetailModal($(this).data("id"));
                    });
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var showDetailModal = function (id) {
        $("#sections_modal").modal("show");
        SectionsTable.init(id);
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            })
        },
        init: function () {
            events.onSearch();
        }
    }

    return {
        init: function () {
            datatable.students.init();
            events.init();
        }
    }
}();

jQuery(document).ready(function () {
    //CareerTable.init();
    InitApp.init();
});