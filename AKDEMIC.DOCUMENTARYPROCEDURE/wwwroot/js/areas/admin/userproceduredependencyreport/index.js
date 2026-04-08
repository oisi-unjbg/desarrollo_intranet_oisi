var userProcedureDependencyReport = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["user-procedure-dependency-report-datatable-get"] = $("#user-procedure-dependency-report-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/admin/dependencias/get".proto().parseURL()
                                }
                            }
                        },
                        columns: [
                            {
                                field: "name",
                                title: "Nombre de la Dependencia"
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                template: function (row) {
                                    var template = "";
                                    template += "<a class=\"btn btn-primary btn-sm m-btn m-btn--icon\" href=\"";
                                    template += "/admin/tramites/usuarios/reportes/dependencias/detalle/".proto().parseURL();
                                    template += row.id;
                                    template += "\"><span><i class=\"la la-eye\"></i><span> Ver </span></span></button>";

                                    return template;
                                }
                            }
                        ]
                    });
                }
            },
            objects: {}
        },
        select2: {
            load: {
                dependency: function () {
                    $("#user-procedure-dependency-report-header-form .dependency-select2").on("select2:select", function (event) {
                        var data = $(this).select2('data')[0];
                        var userProcedureDependencyReportDatatableGet = userProcedureDependencyReport.datatable.getObject("user-procedure-dependency-report-datatable-get");

                        userProcedureDependencyReportDatatableGet.setDataSourceParam("dependencyId", data.id);
                        userProcedureDependencyReportDatatableGet.load();
                    });
                },
            }
        }
    };

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                dependency: function () {
                    private.ajax.objects["user-procedure-dependency-report-ajax-dependency"] = $.ajax({
                        type: "GET",
                        url: "/admin/dependencias/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            $("#user-procedure-dependency-report-header-form .dependency-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    name: "name",
                                    nullable: true
                                });

                                var jQueryElementModalParent = jQueryElement.parents(".modal");
                                var select2Options = {};

                                if (jQueryElementModalParent.length > 0) {
                                    select2Options.dropdownParent = jQueryElementModalParent;
                                }

                                jQueryElement.select2(select2Options);
                            });
                        })
                        .fail(function (jqXHR, textStatus, errorThrown) {
                            toastr.error(_app.constants.toastr.message.error.get, _app.constants.toastr.title.error);
                        });
                }
            }
        },
        datatable: {
            getObject: function (key) {
                return private.datatable.objects[key];
            }
        },
        init: function () {
            //userProcedureDependencyReport.ajax.load.dependency();
            private.datatable.load.get();
            //private.select2.load.dependency();
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        }
    };
})();

$(function () {
    userProcedureDependencyReport.init();
});
