var index = function () {

    var datatable = {
        teachers: {
            object: null,
            options: {
                ajax: {
                    url: `/admin/carga-no-lectiva/get-docentes`,
                    type: "GET",
                    data: function (data) {
                        data.termId = $("#select_term").val();
                        data.search = $("#search").val();
                        data.academicDepartmentId = $("#select_academic_department").val();
                        data.viewAll = $("#viewAll").is(":checked");
                    }
                },
                columns: [
                    {
                        data: "userName",
                        title : "Usuario"
                    },
                    {
                        data: "fullName",
                        title : "Nombre Completo"
                    },
                    {
                        data: "academicDepartment",
                        title: "Departamento Académico"
                    },
                    {
                        data: "hours",
                        title: "Horas Asignadas",
                        orderable : false
                    },
                    {
                        data: null,
                        title: "Opciones",
                        render: function (row) {
                            var tpm = "";
                            tpm += `<a href="/admin/carga-no-lectiva/detalle/${row.userId}/periodo/${$("#select_term").val()}" class="btn btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Detalle</span></span></a>`;
                            return tpm;
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: "Excel",
                        action: function () {
                            var termId = $("#select_term").val();
                            var academicDepartmentId = $("#select_academic_department").val();
                            var url = `/admin/carga-no-lectiva/get-excel?termId=${termId}&academicDepartmentId=${academicDepartmentId}`.proto().parseURL();
                            window.open(url, "_blank");
                        }
                    },
                ]
            },
            reload: function () {
                if (datatable.teachers.object == null) {
                    datatable.teachers.object = $("#teachers_datatable").DataTable(datatable.teachers.options);;
                } else {
                    datatable.teachers.object.ajax.reload();
                }
            }
        },
        init: function () {
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.teachers.reload();
            })
        },
        onViewAll: function () {
            $("#viewAll").on("change", function () {
                datatable.teachers.reload();
            })
        },
        init: function () {
            this.onSearch();
            this.onViewAll();
        }
    }

    var select = {
        academicDepartment: {
            load: function () {
                $.ajax({
                    url: `/get-departamentos-academicos/v2`,
                    type: "GET"
                })
                    .done(function (e) {
                        $("#select_academic_department").select2({
                            data: e,
                            allowClear: true,
                            placeholder: "Seleccionar departamento académico"
                        }).val(null).trigger("change");

                        $("#select_academic_department").on("change", function () {
                            datatable.teachers.reload();
                        })
                    })
            },
            init: function () {
                this.load();
            }
        },
        term: {
            load: function () {
                $.ajax({
                    url: `/periodos/get`,
                    type : "GET"
                })
                    .done(function (e) {
                        $("#select_term").select2({
                            data: e.items,
                            placeholder: "Seleccionar periodo"
                        });

                        if (e.selected != null) {
                            $("#select_term").val(e.selected).trigger("change");
                        }
                    })
            },
            events: {
                onChange: function () {
                    $("#select_term").on("change", function () {
                        datatable.teachers.reload();
                    })
                },
                init: function () {
                    this.onChange();
                }
            },
            init: function () {
                this.events.init();
                this.load();
            }
        },
        init: function () {
            select.term.init();
            select.academicDepartment.init();
        }
    }

    return {
        init: function () {
            select.init();
            datatable.init();
            events.init();
        }
    }
}();

$(() => {
    index.init();
})