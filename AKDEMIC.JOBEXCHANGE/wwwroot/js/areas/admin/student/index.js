var InitApp = function () {
    var datatable = {
        bachelor: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/listado-alumnos/bachiller/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.facultyId = $("#m_tabs_6_2 .select-faculties-filter").val();
                        data.careerId = $("#m_tabs_6_2 .select-careers-filter").val();
                        data.searchValue = $("#search2").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Dni",
                        data: "dni"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Cod. Alumno",
                        data: "userName"
                    },
                    {
                        title: "Semestre Ingreso",
                        data: "admissionTerm"
                    },
                    {
                        title: "Semestre Egreso",
                        data: "graduationTerm"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            var url = `/admin/listado-alumnos/${data.id}/registrar-datos-bachiller`;
                            //Cargar Datos
                            template += `<a class='btn btn-accent m-btn btn-sm  m-btn--icon-only' href='${url}' `;
                            template += `<span><i class="la la-wrench"></i><span>Datos</span></span></a> `;
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#bachelor-data-table").DataTable(this.options);
            }
        },
        graduated: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/listado-alumnos/egresado/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.facultyId = $("#m_tabs_6_1 .select-faculties-filter").val();
                        data.careerId = $("#m_tabs_6_1 .select-careers-filter").val();
                        data.searchValue = $("#search1").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Dni",
                        data: "dni"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Cod. Alumno",
                        data: "userName"
                    },
                    {
                        title: "Semestre Ingreso",
                        data: "admissionTerm"
                    },
                    {
                        title: "Semestre Egreso",
                        data: "graduationTerm"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            var url = `/admin/listado-alumnos/${data.id}/registrar-datos-egresado`;
                            //Cargar Datos
                            template += `<a class='btn btn-accent m-btn btn-sm  m-btn--icon-only' href='${url}' `;
                            template += `<span><i class="la la-wrench"></i><span>Datos</span></span></a> `;
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#graduated-data-table").DataTable(this.options);
            }
        },
        qualified: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/listado-alumnos/titulado/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.facultyId = $("#m_tabs_6_3 .select-faculties-filter").val();
                        data.careerId = $("#m_tabs_6_3 .select-careers-filter").val();
                        data.searchValue = $("#search3").val();
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Dni",
                        data: "dni"
                    },
                    {
                        title: "Apellido Paterno",
                        data: "paternalSurname"
                    },
                    {
                        title: "Apellido Materno",
                        data: "maternalSurname"
                    },
                    {
                        title: "Nombres",
                        data: "name"
                    },
                    {
                        title: "Cod. Alumno",
                        data: "userName"
                    },
                    {
                        title: "Semestre Ingreso",
                        data: "admissionTerm"
                    },
                    {
                        title: "Semestre Egreso",
                        data: "graduationTerm"
                    },
                    {
                        title: "Teléfono",
                        data: "phoneNumber"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            var url = `/admin/listado-alumnos/${data.id}/registrar-datos-titulado`;
                            //Cargar Datos
                            template += `<a class='btn btn-accent m-btn btn-sm  m-btn--icon-only' href='${url}' `;
                            template += `<span><i class="la la-wrench"></i><span>Datos</span></span></a> `;
                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#qualified-data-table").DataTable(this.options);
            }
        },
        init: function () {
            this.bachelor.init();
            this.graduated.init();
            this.qualified.init();
        }
    };

    var search = {
        init: function () {
            $("#search1").doneTyping(function () {
                datatable.graduated.reload();
            });
            $("#search2").doneTyping(function () {
                datatable.bachelor.reload();
            });
            $("#search3").doneTyping(function () {
                datatable.qualified.reload();
            });
        }
    }

    var select = {
        init: function () {
            this.faculties.init();
            this.careers.init();
        },
        careers: {
            init: function () {
                this.graduated.init();
                this.bachelor.init();
                this.qualified.init();
            },
            graduated: {
                init: function () {
                    $("#m_tabs_6_1 .select-careers-filter").select2();
                    this.events();
                },
                clear: function () {
                    $("#m_tabs_6_1 .select-careers-filter").empty();
                    $("#m_tabs_6_1 .select-careers-filter").html('<option value="0" selected>Todos</option>');
                },
                load: function (id) {
                    this.clear();
                    $.ajax({
                        url: "/carreras/v2/get".proto().parseURL(),
                        type: "GET",
                        data: {
                            facultyId: id
                        }
                    }).done(function (data) {
                        $("#m_tabs_6_1 .select-careers-filter").select2({
                            data: data.items
                        });
                    });
                },
                events: function () {
                    $("#m_tabs_6_1 .select-careers-filter").on("change", function () {
                        datatable.graduated.reload();
                    });
                }
            },
            bachelor: {
                init: function () {
                    $("#m_tabs_6_2 .select-careers-filter").select2();
                    this.events();
                },
                clear: function () {
                    $("#m_tabs_6_2 .select-careers-filter").empty();
                    $("#m_tabs_6_2 .select-careers-filter").html('<option value="0" selected>Todos</option>');
                },
                load: function (id) {
                    this.clear();
                    $.ajax({
                        url: "/carreras/v2/get".proto().parseURL(),
                        type: "GET",
                        data: {
                            facultyId: id
                        }
                    }).done(function (data) {
                        $("#m_tabs_6_2 .select-careers-filter").select2({
                            data: data.items
                        });
                    });
                },
                events: function () {
                    $("#m_tabs_6_2 .select-careers-filter").on("change", function () {
                        datatable.bachelor.reload();
                    });
                }
            },
            qualified: {
                init: function () {
                    $("#m_tabs_6_3 .select-careers-filter").select2();
                    this.events();
                },
                clear: function () {
                    $("#m_tabs_6_3 .select-careers-filter").empty();
                    $("#m_tabs_6_3 .select-careers-filter").html('<option value="0" selected>Todos</option>');
                },
                load: function (id) {
                    this.clear();
                    $.ajax({
                        url: "/carreras/v2/get".proto().parseURL(),
                        type: "GET",
                        data: {
                            facultyId: id
                        }
                    }).done(function (data) {
                        $("#m_tabs_6_3 .select-careers-filter").select2({
                            data: data.items
                        });
                    });
                },
                events: function () {
                    $("#m_tabs_6_3 .select-careers-filter").on("change", function () {
                        datatable.qualified.reload();
                    });
                }
            },
        },
        faculties: {
            init: function () {
                this.graduated.init();
                this.bachelor.init();
                this.qualified.init();
            },
            graduated: {
                init: function () {
                    this.load();
                    this.events();
                },
                load: function () {
                    $.ajax({
                        url: "/facultades/get".proto().parseURL()
                    }).done(function (data) {
                        $("#m_tabs_6_1 .select-faculties-filter").select2({
                            data: data.items
                        });
                    });
                },
                events: function () {
                    $("#m_tabs_6_1 .select-faculties-filter").on("change", function () {
                        let id = $(this).val();
                        select.careers.graduated.load(id);
                        datatable.graduated.reload();
                    });
                }
            },
            bachelor: {
                init: function () {
                    this.load();
                    this.events();
                },
                load: function () {
                    $.ajax({
                        url: "/facultades/get".proto().parseURL()
                    }).done(function (data) {
                        $("#m_tabs_6_2 .select-faculties-filter").select2({
                            data: data.items
                        });
                    });
                },
                events: function () {
                    $("#m_tabs_6_2 .select-faculties-filter").on("change", function () {
                        let id = $(this).val();
                        select.careers.bachelor.load(id);
                        datatable.bachelor.reload();
                    });
                }
            },
            qualified: {
                init: function () {
                    this.load();
                    this.events();
                },
                load: function () {
                    $.ajax({
                        url: "/facultades/get".proto().parseURL()
                    }).done(function (data) {
                        $("#m_tabs_6_3 .select-faculties-filter").select2({
                            data: data.items
                        });
                    });
                },
                events: function () {
                    $("#m_tabs_6_3 .select-faculties-filter").on("change", function () {
                        let id = $(this).val();
                        select.careers.qualified.load(id);
                        datatable.qualified.reload();
                    });
                }
            },
        }
    };

    return {
        init: function () {
            datatable.init();
            select.init();
            search.init();
        }
    }
}();

$(function () {
    InitApp.init();
})