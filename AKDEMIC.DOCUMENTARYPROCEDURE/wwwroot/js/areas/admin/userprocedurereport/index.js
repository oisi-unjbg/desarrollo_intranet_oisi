var userProcedureReport = (function () {
    var private = {
        ajax: {
            objects: {}
        },
        datatable: {
            load: {
                get: function () {
                    private.datatable.objects["user-procedure-report-datatable-get"] = $("#user-procedure-report-datatable-get").mDatatable({
                        data: {
                            source: {
                                read: {
                                    method: "GET",
                                    url: "/admin/tramites/get".proto().parseURL()
                                }
                            }
                        },
                        columns: [
                            {
                                field: "name",
                                title: "Nombre del Trámite"
                            },
                            {
                                field: "procedureCategory.name",
                                title: "Categoría del Trámite",
                                template: function (row) {
                                    var render = "";

                                    if (row.procedureCategory != null) {
                                        render += row.procedureCategory.name;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                }
                            },
                            {
                                field: "procedureSubcategory.name",
                                title: "Subcategoría del Trámite",
                                template: function (row) {
                                    var render = "";

                                    if (row.procedureSubcategory != null) {
                                        render += row.procedureSubcategory.name;
                                    } else {
                                        render += "---";
                                    }

                                    return render;
                                }
                            },
                            {
                                field: "options",
                                title: "Opciones",
                                sortable: false,
                                filterable: false,
                                template: function (row) {
                                    var render = "";
                                    render += "<a class=\"btn btn-primary btn-sm m-btn m-btn--icon\" href=\"";
                                    render += "/admin/tramites/usuarios/reportes/detalle/".proto().parseURL();
                                    render += row.id;
                                    render += "\"><span><i class=\"la la-eye\"></i><span> Ver </span></span></button> ";

                                    return render;
                                }
                            }
                        ]
                    });
                }
            },
            objects: {}
        },
        other: {
            procedureCategoryId: null,
            procedureSubcategories: null,
            procedureSubcategoryId: null
        },
        select2: {
            load: {
                roles: function () {
                    $(".rolesid-select2").select2({
                        ajax: {
                            delay: 1000,
                            url: (`/roles_todos/get/v2`).proto().parseURL(),
                        },
                        allowClear: true,
                        minimumInputLength: 0,
                        placeholder: "Seleccione roles"
                    });

                    //var userProcedureReportDatatableGet = userProcedureReport.datatable.getObject("user-procedure-report-datatable-get");

                    $(".rolesid-select2").on("change", function () {
                        var data = $(this).val();
                        //userProcedureReportDatatableGet.setDataSourceParam("roleId", data);
                        //userProcedureReportDatatableGet.load();
                    })


                    $(".rolesid-tab2-select2").select2({
                        ajax: {
                            delay: 1000,
                            url: (`/roles_todos/get/v2`).proto().parseURL(),
                        },
                        allowClear: true,
                        minimumInputLength: 0,
                        placeholder: "Seleccione roles"
                    });
                },
                year: function () {
                    $(".year-select2").select2();

                    $(".year-select2").on("change", function () {

                        datatable.reportConsolidated.reload();
                    })

                },
                procedureCategory: function () {
                    $("#user-procedure-report-header-form .procedure-category-select2").on("select2:select", function (event) {
                        var data = $(this).select2('data')[0];
                        var tmpProcedureSubcategories = [];
                        var procedureSubcategories = private.other.procedureSubcategories;

                        for (var key in procedureSubcategories) {
                            var procedureSubcategory = procedureSubcategories[key];

                            if (procedureSubcategory.procedureCategoryId == data.id) {
                                tmpProcedureSubcategories.push(procedureSubcategory);
                            }
                        }

                        datatable.report.reload();

                        //private.other.procedureCategoryId = data.id;

                        //userProcedureReport.datatable.getObject("user-procedure-report-datatable-get").setDataSourceParam("procedureCategoryId", data.id);

                        $("#user-procedure-report-header-form .procedure-subcategory-select2").proto().htmlElement(function (element) {
                            var jQueryElement = $(element);

                            if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                jQueryElement.select2("destroy");
                                jQueryElement.html("");
                            }

                            _app.modules.select.fill({
                                data: tmpProcedureSubcategories,
                                element: element,
                                nullable: true
                            });

                            var jQueryElementModalParent = jQueryElement.parents(".modal");
                            var select2Options = {};

                            if (jQueryElementModalParent.length > 0) {
                                select2Options.dropdownParent = jQueryElementModalParent;
                            }

                            jQueryElement.select2(select2Options);
                            jQueryElement.trigger("select2:select");
                        });

                        $(".procedure-category-tab2-select2").on("change", function () {
                            datatable.reportConsolidated.reload();
                        })

                    });
                },
                procedureSubcategory: function () {
                    $("#user-procedure-report-header-form .procedure-subcategory-select2").on("select2:select", function (event) {
                        datatable.report.reload();
                    });

                    $(".rolesid-tab2-select2").on("change", function () {
                        datatable.reportConsolidated.reload();
                    })

                    $("#search").doneTyping(function (e) {
                        datatable.report.reload();
                    })
                },
            }
        }
    };

    var datatable = {
        reportConsolidated: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/tramites/usuarios/reportes/datatable-tramite-consolidado/get`,
                    type: "GET",
                    data: function (data) {
                        delete data.columns;
                        data.year = $(".year-select2").val();
                        data.categoryId = $(".procedure-category-tab2-select2").val();
                        data.roleId = $(".rolesid-tab2-select2").val();

                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre",
                        orderable: false,
                    },
                    {
                        data: null,
                        title: "Enero",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="1" >${row.january}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Febrero",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="2" >${row.febraury}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Febrero",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="3" >${row.march}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Abril",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="4" >${row.april}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Mayo",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="5" >${row.may}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Junio",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="6" >${row.june}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Julio",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="7" >${row.july}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Agosto",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="8" >${row.august}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Setiembre",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="9" >${row.september}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Octubre",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="10" >${row.october}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Noviembre",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="11" >${row.november}</a>`;
                            return template;
                        }
                    },
                    {
                        data: null,
                        title: "Diciembre",
                        orderable: false,
                        render: function (row) {
                            var template = `<a href="#" class="m--font-primary m-link m--font-boldest consolidated-detail-btn" data-id="${row.id}" data-month="12" >${row.december}</a>`;
                            return template;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.reportConsolidated.object.ajax.reload();
            },
            events: {
                onReloadChart: function () {
                    $("#report-consolidated-datatable").on("click", ".consolidated-detail-btn", function () {
                        var month = $(this).data("month");
                        var procedureId = $(this).data("id");
                        chart.load(procedureId, month);
                    })
                },
                init: function () {
                    this.onReloadChart();
                }
            },
            init: function () {
                datatable.reportConsolidated.object = $("#report-consolidated-datatable").DataTable(datatable.reportConsolidated.options);
                datatable.reportConsolidated.events.init();
            }
        },

        report: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/tramites/datatable/get`,
                    type: "GET",
                    data: function (data) {
                        data.procedureCategoryId = $(".procedure-category-select2").val();
                        data.procedureSubcategoryId = $(".procedure-subcategory-select2").val();
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "name",
                        title: "Nombre del Trámite"
                    },
                    {
                        data: null,
                        title: "Categoría del Trámite",
                        render: function (row) {
                            var render = "";

                            if (row.procedureCategory != null) {
                                render += row.procedureCategory.name;
                            } else {
                                render += "---";
                            }

                            return render;
                        }
                    },
                    {
                        data: null,
                        title: "Subcategoría del Trámite",
                        render: function (row) {
                            var render = "";

                            if (row.procedureSubcategory != null) {
                                render += row.procedureSubcategory.name;
                            } else {
                                render += "---";
                            }

                            return render;
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var render = "";
                            render += "<a class=\"btn btn-primary btn-sm m-btn m-btn--icon\" href=\"";
                            render += "/admin/tramites/usuarios/reportes/detalle/".proto().parseURL();
                            render += row.id;
                            render += "\"><span><i class=\"la la-eye\"></i><span> Ver </span></span></button> ";

                            return render;
                        }
                    }
                ]
            },
            reload: function () {
                datatable.report.object.ajax.reload();
            },
            init: function () {
                datatable.report.object = $("#user-procedure-report-datatable-get").DataTable(datatable.report.options);
            }
        },
        init: function () {
            datatable.reportConsolidated.init();
            datatable.report.init();
        }
    }

    var chart = {
        load: function (procedureId, month) {

            mApp.block("#chart", {
                message : "Cargando gráficos..."
            });

            $.ajax({
                url: `/admin/tramites/usuarios/reportes/tramites-consolidado-chart?year=${$(".year-select2").val()}&procedureId=${procedureId}&month=${month}`,
                type: "GET"
            })
                .done(function (e) {
                    Highcharts.chart('chart', {
                        title: {
                            text: ''
                        },
                        subtitle: {
                            text: ''
                        },
                        credits: {
                            text: 'Fuente: AKDEMIC',
                            href: ''
                        },
                        xAxis: {
                            title: {
                                text: "Estados del Trámite"
                            },
                            type: 'category'
                        },
                        yAxis: {
                            title: {
                                text: 'Cantidad Total'
                            }
                        },
                        series: [{
                            type: 'column',
                            name: 'Cantidad de Trámites',
                            colorByPoint: true,
                            data: e,
                            showInLegend: false
                        }],
                        exporting: {
                            showTable: false,
                        }
                    });
                })
        },
        init: function () {
            chart.load();
        }
    }

    return {
        ajax: {
            getObject: function (key) {
                return private.ajax.objects[key];
            },
            load: {
                procedureCategory: function () {


                    var procedureCategorySelect2 = $(".procedure-category-select2");

                    procedureCategorySelect2.proto().htmlElement(function (element) {
                        _app.modules.select.fill({
                            element: element,
                            nullable: true
                        });
                    });

                    procedureCategorySelect2.select2();

                    private.ajax.objects["user-procedure-report-ajax-procedure-category"] = $.ajax({
                        type: "GET",
                        url: "/admin/tramites/categorias/get".proto().parseURL()
                    })
                        .always(function (data, textStatus, jqXHR) {
                            userProcedureReport.ajax.load.procedureSubcategory();
                        })
                        .done(function (data, textStatus, jqXHR) {
                            $(".procedure-category-tab2-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    nullable: true,
                                    selectedValue: jQueryElementVal
                                });

                                var jQueryElementModalParent = jQueryElement.parents(".modal");
                                var select2Options = {};

                                if (jQueryElementModalParent.length > 0) {
                                    select2Options.dropdownParent = jQueryElementModalParent;
                                }

                                jQueryElement.select2(select2Options);
                            });



                            $(".procedure-category-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);
                                var jQueryElementVal = jQueryElement.val();

                                if (jQueryElement.hasClass("select2-hidden-accessible")) {
                                    jQueryElement.select2("destroy");
                                    jQueryElement.html("");
                                }

                                _app.modules.select.fill({
                                    data: data,
                                    element: element,
                                    nullable: true,
                                    selectedValue: jQueryElementVal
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
                },
                procedureSubcategory: function () {
                    var procedureSubcategorySelect2 = $(".procedure-subcategory-select2");

                    procedureSubcategorySelect2.proto().htmlElement(function (element) {
                        _app.modules.select.fill({
                            element: element,
                            nullable: true
                        });
                    });

                    procedureSubcategorySelect2.select2();

                    private.ajax.objects["user-procedure-report-ajax-procedure-subcategory"] = $.ajax({
                        type: "GET",
                        url: "/admin/tramites/subcategorias/get".proto().parseURL()
                    })
                        .done(function (data, textStatus, jqXHR) {
                            private.other.procedureSubcategories = data;

                            $("#user-procedure-report-header-form .procedure-category-select2").proto().htmlElement(function (element) {
                                var jQueryElement = $(element);

                                jQueryElement.trigger("select2:select");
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
            userProcedureReport.ajax.load.procedureCategory();
            //private.datatable.load.get();
            private.select2.load.procedureCategory();
            private.select2.load.procedureSubcategory();
            private.select2.load.year();
            private.select2.load.roles();
            datatable.init();
        },
        other: {
            getProcedureSubcategories: function () {
                return private.other.procedureSubcategories;
            }
        },
        select2: {
            getObject: function (key) {
                return private.select2.objects[key];
            }
        }
    };
})();

$(function () {
    userProcedureReport.init();
});
