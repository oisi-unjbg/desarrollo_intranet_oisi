var InitApp = function () {
    var datatable = {
        students: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/admin/reporte_alumnos_datos_personales/datatable-get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.careerId = $("#careers").val() == _app.constants.guid.empty ? null : $("#careers").val();
                        data.departmentId = $("#departments").val() == _app.constants.guid.empty ? null : $("#departments").val();
                        data.provinceId = $("#provinces").val() == _app.constants.guid.empty ? null : $("#provinces").val();
                        data.districtId = $("#districts").val() == _app.constants.guid.empty ? null : $("#districts").val();
                        data.sex = $("#sexs").is(":hidden") ? null : ($("#sexs").val() == _app.constants.guid.empty ? null : $("#sexs").val());
                        data.schoolType = $("#schoolTypes").is(":hidden") ? null : ($("#schoolTypes").val() == _app.constants.guid.empty ? null : $("#schoolTypes").val());
                        data.universityPreparation = $("#universityPreparations").is(":hidden") ? null : ($("#universityPreparations").val() == _app.constants.guid.empty ? null : $("#universityPreparations").val());
                        data.admissionTypeId = $("#admissionTypes").is(":hidden") || $("#admissionTypes").val() == _app.constants.guid.empty ? null : $("#admissionTypes").val();
                        data.startAge = $("#startAge").is(":hidden") ? null : ($("#startAge").val() == "" ? null : $("#startAge").val());
                        data.endAge = $("#endAge").is(":hidden") ? null : ($("#endAge").val() == "" ? null : $("#endAge").val());
                    }
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        title: "Código",
                        data: "userName"
                    },
                    {
                        title: "Nombre",
                        data: "name"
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
                        title: "Email",
                        data: "email"
                    },
                    {
                        title: "Periodo",
                        data: "termName"
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";

                            if (data.termId != null && data.studentId != null) {
                                var detailUrl = `/admin/bienestar_institucional/ficha-estudiante/${data.studentId}/periodo/${data.termId}`.proto().parseURL();
                                //Detail
                                template += `<a href="${detailUrl}"  `;
                                template += "class='btn btn-primary ";
                                template += "m-btn btn-sm m-btn--icon' >";
                                template += "<span><i class='la la-eye'></i><span>Ficha</span></span></a> ";
                            }


                            return template;
                        }
                    }
                ],
            },
            reload: function () {
                if (this.object == null) {
                    this.object = $("#data-table").DataTable(this.options);
                }
                else {
                    this.object.ajax.reload();
                }
            },
        },
        init: function () {
            this.students.init();
        }
    };

    var reports = {
        init: function () {
            this.family_excel.init();
            this.general_excel.init();
        },
        general_excel: {
            init: function () {
                $(".btn-excel").on('click', function (e) {
                    e.preventDefault();
                    $(".btn-excel").addLoader();
                    $.fileDownload(`/admin/reporte_alumnos_datos_personales/excel`.proto().parseURL(), {
                        data: {
                            careerId: $("#careers").val() == _app.constants.guid.empty ? null : $("#careers").val(),
                            departmentId: $("#departments").val() == _app.constants.guid.empty ? null : $("#departments").val(),
                            provinceId: $("#provinces").val() == _app.constants.guid.empty ? null : $("#provinces").val(),
                            districtId: $("#districts").val() == _app.constants.guid.empty ? null : $("#districts").val(),
                            sex: $("#sexs").is(":hidden") ? null : ($("#sexs").val() == _app.constants.guid.empty ? null : $("#sexs").val()),
                            schoolType: $("#schoolTypes").is(":hidden") ? null : ($("#schoolTypes").val() == _app.constants.guid.empty ? null : $("#schoolTypes").val()),
                            universityPreparation: $("#universityPreparations").is(":hidden") ? null : ($("#universityPreparations").val() == _app.constants.guid.empty ? null : $("#universityPreparations").val()),
                            admissionTypeId: $("#admissionTypes").is(":hidden") || $("#admissionTypes").val() == _app.constants.guid.empty ? null : $("#admissionTypes").val(),
                            startAge: $("#startAge").is(":hidden") ? null : ($("#startAge").val() == "" ? null : $("#startAge").val()),
                            endAge: $("#endAge").is(":hidden") ? null : ($("#endAge").val() == "" ? null : $("#endAge").val())
                        }
                    })
                        .always(function () {
                            $(".btn-excel").removeLoader();
                        }).done(function () {
                            $(".btn-excel").removeLoader();
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function (e) {
                            $(".btn-excel").removeLoader();
                            toastr.error("No se pudo generar el excel", "Error");
                        });

                });
            }
        },
        family_excel: {
            init: function () {
                $(".btn-excel-family").on('click', function (e) {
                    e.preventDefault();
                    $(".btn-excel-family").addLoader();
                    $.fileDownload(`/admin/reporte_alumnos_datos_personales/excel-datos-familia`.proto().parseURL(), {
                        data: {
                            careerId: $("#careers").val() == _app.constants.guid.empty ? null : $("#careers").val(),
                            departmentId: $("#departments").val() == _app.constants.guid.empty ? null : $("#departments").val(),
                            provinceId: $("#provinces").val() == _app.constants.guid.empty ? null : $("#provinces").val(),
                            districtId: $("#districts").val() == _app.constants.guid.empty ? null : $("#districts").val(),
                            sex: $("#sexs").is(":hidden") ? null : ($("#sexs").val() == _app.constants.guid.empty ? null : $("#sexs").val()),
                            schoolType: $("#schoolTypes").is(":hidden") ? null : ($("#schoolTypes").val() == _app.constants.guid.empty ? null : $("#schoolTypes").val()),
                            universityPreparation: $("#universityPreparations").is(":hidden") ? null : ($("#universityPreparations").val() == _app.constants.guid.empty ? null : $("#universityPreparations").val()),
                            admissionTypeId: $("#admissionTypes").is(":hidden") || $("#admissionTypes").val() == _app.constants.guid.empty ? null : $("#admissionTypes").val(),
                            startAge: $("#startAge").is(":hidden") ? null : ($("#startAge").val() == "" ? null : $("#startAge").val()),
                            endAge: $("#endAge").is(":hidden") ? null : ($("#endAge").val() == "" ? null : $("#endAge").val())
                        }
                    })
                        .always(function () {
                            $(".btn-excel-family").removeLoader();
                        }).done(function () {
                            $(".btn-excel-family").removeLoader();
                            toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                        }).fail(function (e) {
                            $(".btn-excel-family").removeLoader();
                            toastr.error("No se pudo generar el excel", "Error");
                        });

                });
            }
        }
    };

    var select = {
        init: function () {
            this.careers.init();
            this.departments.init();
            this.provinces.init();
            this.districts.init();
            this.sexs.init();
            this.schoolTypes.init();
            this.universityPreparations.init();
            this.admissionTypes.init();
        },
        careers: {
            init: function () {
                this.load();
            },
            load: function () {
                var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
                $.ajax({
                    type: 'GET',
                    url: `/carreras/get`.proto().parseURL()
                }).done(function (data) {
                    $("#careers").select2({
                        data: data.items
                    });
                    $('#careers').prepend(objectAll).val(_app.constants.guid.empty).trigger('change');
                });
            }
        },
        departments: {
            init: function () {
                this.load();
            },
            load: function () {
                var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
                $.ajax({
                    type: 'GET',
                    url: ('/departamentos/get').proto().parseURL()
                }).done(function (data) {
                    $("#departments").select2({
                        data: data.items
                    });
                    $('#departments').prepend(objectAll).val(_app.constants.guid.empty).trigger('change');
                });
            }
        },
        provinces: {
            init: function () {
                this.load();
            },
            load: function () {
                var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
                $("#departments").on('change', function () {
                    var id = $(this).val();
                    if (id === _app.constants.guid.empty) {
                        $("#provinces").empty();
                        $("#provinces").prepend(objectAll);
                        $("#provinces").select2().trigger('change');
                    } else {
                        $.ajax({
                            type: 'GET',
                            url: (`/departamentos/${id}/provincias/get`).proto().parseURL()
                        }).done(function (data) {
                            $("#provinces").empty();
                            $("#provinces").select2({
                                data: data.items
                            }).trigger('change');
                        });
                    }
                });
            }
        },
        districts: {
            init: function () {
                this.load();
            },
            load: function () {
                var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
                $("#provinces").on('change', function () {
                    var id = $(this).val();
                    var departamentoId = $("#departments").val();
                    if (departamentoId === _app.constants.guid.empty) {
                        $("#districts").empty();
                        $("#districts").prepend(objectAll);
                        $("#districts").select2().trigger('change');
                    } else {
                        $.ajax({
                            type: 'GET',
                            url: (`/departamentos/${departamentoId}/provincias/${id}/distritos/get`).proto().parseURL()
                        }).done(function (data) {
                            $("#districts").empty();
                            $("#districts").select2({
                                data: data.items
                            });
                        });
                    }
                });
            }
        },
        sexs: {
            init: function () {
                this.load();
            },
            load: function () {
                var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
                $('#sexs').prepend(objectAll).val(_app.constants.guid.empty).trigger('change');
                $("#sexs").select2({
                    minimumResultsForSearch: -1
                });
            }
        },
        admissionTypes: {
            init: function () {
                this.load();
            },
            load: function () {
                var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
                $.ajax({
                    type: 'GET',
                    url: ('/admissionTypes/get').proto().parseURL()
                }).done(function (data) {
                    $("#admissionTypes").select2({
                        data: data.items,
                        minimumResultsForSearch: -1
                    });
                    $('#admissionTypes').prepend(objectAll).val(_app.constants.guid.empty).trigger('change');
                });
            }
        },
        schoolTypes: {
            init: function () {
                this.load();
            },
            load: function () {
                var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
                $('#schoolTypes').prepend(objectAll).val(_app.constants.guid.empty).trigger('change');
                $("#schoolTypes").select2({
                    minimumResultsForSearch: -1
                });
            }
        },
        universityPreparations: {
            init: function () {
                this.load();
            },
            load: function () {
                var objectAll = $("<option/>", { value: _app.constants.guid.empty, text: "Todos" });
                $('#universityPreparations').prepend(objectAll).val(_app.constants.guid.empty).trigger('change');
                $("#universityPreparations").select2({
                    minimumResultsForSearch: -1
                });
            }
        }

    };

    var search = {
        init: function () {
            $("#search").on('click', function () {
                datatable.students.reload();
            });
        }
    };

    var checkboxEvent = {
        init: function () {
            $("#advanced_filters").on('click', function () {
                if ($(this).is(":checked")) {
                    $("#advancedfilters_content").css('display', 'flex');
                    $("#sexs").css('visibility', 'visible');
                    $("#schoolTypes").css('visibility', 'visible');
                    $("#universityPreparations").css('visibility', 'visible');
                    $("#admissionTypes").css('visibility', 'visible');
                    $("#startAge").css('visibility', 'visible');
                    $("#endAge").css('visibility', 'visible');
                }
                else {
                    $("#advancedfilters_content").css('display', 'none');
                    $("#sexs").css('visibility', 'hidden');
                    $("#schoolTypes").css('visibility', 'hidden');
                    $("#universityPreparations").css('visibility', 'hidden');
                    $("#admissionTypes").css('visibility', 'hidden');
                    $("#startAge").css('visibility', 'hidden');
                    $("#endAge").css('visibility', 'hidden');
                }
            });
        }
    };

    return {
        init: function () {
            select.init();
            reports.init();
            search.init();
            checkboxEvent.init();
        }
    }
}();

$(function () {
    InitApp.init();
})

