var report = function () {

    var datatable = {
        performanceEvaluation: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/reportes/satisfaccion-docente/profesores-get",
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#term_select").val();
                        data.academicDepartmentId = $("#academic_department_select").val();
                        data.searchValue = $("#search").val();
                    }
                },
                columns: [
                    {
                        data: "username",
                        title: "Usuario"
                    },
                    {
                        data: "name",
                        title: "Docente"
                    },
                    {
                        data: "academicDepartment",
                        title: "Departamento Académico"
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tmp = "";
                            tmp += `<a href='/admin/reportes/satisfaccion-docente/${row.id}/periodo/${$("#term_select").val()}/detalle' class='btn btn-primary btn-sm m-btn m-btn--icon' title="Detalles"><span><i class="la la-eye"></i><span>Detalles</span></span></a>`;
                            return tmp;
                        }
                    }
                ]
            },
            reload: function () {
                if (this.object === null) {
                    this.object = $("#data-table").DataTable(this.options);
                } else {
                    this.object.ajax.reload();
                }
            }
        }
    };

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: "/periodos/get"
                })
                    .done(function (e) {
                        $("#term_select").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo"
                        });

                        $("#term_select").val(e.selected).trigger("change");
                    });
            },
            events: {
                onChange: function () {
                    $("#term_select").on("change", function () {
                        datatable.performanceEvaluation.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        academicDepartment: {
            load: function () {
                $.ajax({
                    url: "/get-departamentos-academicos/v2"
                })
                    .done(function (e) {
                        e.unshift({ id: _app.constants.guid.empty, text: "Todas" });
                        $("#academic_department_select").select2({
                            data: e,
                            placeholder: "Seleccionar periodo"
                        });
                    });
            },
            events: {
                onChange: function () {
                    $("#academic_department_select").on("change", function () {
                        datatable.performanceEvaluation.reload();
                    });
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.load();
                this.events.init();
            }
        },
        init: function () {
            select.term.init();
            select.academicDepartment.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.performanceEvaluation.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };



    return {
        init: function () {
            select.init();
            events.init();
        }
    };
}();

$(() => {
    report.init();
});