//var Teachers = function () {
//    var datatable;
//    var defaultTermId = $("#DefaultTermId").val();

//    var options = {
//        search: {
//            input: $("#search")
//        },
//        data: {
//            type: "remote",
//            source: {
//                read: {
//                    method: "GET",
//                    url: ("/admin/reporte_docentes/getTeachers/" + defaultTermId).proto().parseURL(),
//                }
//            }
//        },
//        columns: [
//            {
//                field: "fullName",
//                title: "Docente",
//                width: 100
//            },
//            {
//                field: "courseName",
//                title: "Curso",
//                width: 100
//            },
//            {
//                field: "section",
//                title: "Sección",
//                textAlign: "center",
//                width: 100
//            }
//        ]
//    };

//    var loadSelect = function () {
//        $.ajax({
//            url: ("/admin/reporte_docentes/getTerms").proto().parseURL()
//        }).done(function (result) {
//            $(".select2-terms").empty();
//            $(".select2-terms").select2({
//                data: result.terms
//            }).on("change", function () {
//                if (datatable !== undefined)
//                    datatable.destroy();
//                options.data.source.read.url = ("/admin/reporte_docentes/getTeachers/" + $(".select2-terms").val()).proto().parseURL();
//                datatable = $(".m-datatable").mDatatable(options);
//            }).trigger("change");
//            var DefaultTermId = $("#DefaultTermId").val();
//            $(".select2-terms").val(DefaultTermId);
//            $(".select2-terms").trigger("change");
//        });
//    };

//    return {
//        init: function () {
//            loadSelect();
//            datatable = $(".m-datatable").mDatatable(options);
//        }
//    }
//}();

//$(function () {
//    Teachers.init();
//});

var InitApp = function () {

    var datatable = {
        sections: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/reporte-docentes/get".proto().parseURL(),
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term-select").val();
                        data.careerId = $("#career-select").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "teacher",
                        title: "Docente",
                        orderable: false
                    },
                    {
                        data: "code",
                        title: "Código",
                        orderable: false
                    },
                    {
                        data: "course",
                        title: "Curso",
                        orderable: false
                    },
                    {
                        data: "section",
                        title: "Sección",
                        orderable: false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        width: "240px",
                        render: function (data) {
                            var template = "";
                            var url = `/admin/reporte-docentes/detalle/${data.id}`.proto().parseURL();
                            template += `<a class="btn btn-brand m-btn btn-sm m-btn--icon btn-manage" href="${url}"><span><i class="la la-gear"></i><span>Detalle</span></span></a> `;
                            return template;
                        }
                    }
                ]
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
            reload: function () {
                if (this.object === null)
                    this.init();
                else
                    this.object.ajax.reload();
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {

                    $("#term-select").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#term-select").val(data.selected);
                        $("#term-select").trigger("change.select2");
                    }

                    datatable.sections.init();

                    $("#term-select").on("change", function (e) {
                        datatable.sections.reload();
                    });
                });
            }
        },
        career: {
            init: function () {
                $.ajax({
                    url: "/carreras/get".proto().parseURL()
                }).done(function (data) {
                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career-select").select2({
                        data: data.items
                    });

                    $("#career-select").on("change", function (e) {
                        datatable.sections.reload();
                    });
                });
            }
        },
        init: function () {
            this.term.init();
            this.career.init();
        }
    };

    return {
        init: function () {
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});