var InitApp = function () {
    var beforeStartDate = "";
    var beforeEndDate = "";
    var searchDatePickers = {
        init: function () {
            this.events();
        },
        events: function () {
            $("#startSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#endSearchDate").datepicker("setStartDate", moment(e.date).toDate());
                beforeStartDate = $("#startSearchDate").val();
            });

            $("#endSearchDate").datepicker({
                clearBtn: true,
                orientation: "bottom",
                format: _app.constants.formats.datepicker
            }).on("changeDate", function (e) {
                $("#startSearchDate").datepicker("setEndDate", e.date);
                beforeEndDate = $("#endSearchDate").val();
            });

            $("#startSearchDate").datepicker().on("hide", function () {
                var actualDate = $("#startSearchDate").val();

                var testStart = $("#startSearchDate").datepicker('getDate');

                if (testStart == null) {
                    $("#endSearchDate").datepicker("setStartDate", -Infinity);
                }

                if (actualDate != beforeStartDate) {
                    beforeStartDate = actualDate;
                }

            });

            $("#endSearchDate").datepicker().on("hide", function (e) {
                var actualDate = $("#endSearchDate").val();
                var testEnd = $("#endSearchDate").datepicker('getDate');

                if (testEnd == null) {
                    $("#startSearchDate").datepicker("setEndDate", Infinity);
                }

                if (actualDate != beforeEndDate) {
                    beforeEndDate = actualDate;
                }
            });
        }
        
    };
    var filteredValues = {
        getTermId: function () {
            return $("#terms").val();
        },
        getCareerId: function () {
            return $("#academic_department").val();
        },
        getTeacherId: function () {
            return $("#teachers").val();
        },
        getCourseId: function () {
            return $("#courses").val();
        }
    };
    var datatable = {
        teachers: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/reportes/asistencias-clases/get`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = filteredValues.getTermId();
                        data.academicdepartmentId = filteredValues.getCareerId();
                        data.teacherId = filteredValues.getTeacherId();
                        data.courseId = filteredValues.getCourseId();
                        data.startSearchDate = $("#startSearchDate").val();
                        data.endSearchDate = $("#endSearchDate").val();
                    },
                },
                pageLength: 50,
                orderable: [],
                columns: [
                    {
                        data: "schedule",
                        title: "Horario",
                    },
                    {
                        data: "career",
                        title: "Escuela",
                    },
                    {
                        data: "course",
                        title: "Componente Curricular",
                    },
                    {
                        data: "cycle",
                        title: "Ciclo",
                        orderable: false
                    },
                    {
                        data: "section",
                        title: "Grupo",
                    },
                    {
                        data: "students",
                        title: "N° Est.",
                        orderable: false
                    },
                    {
                        data: "teacher",
                        title: "Docente",
                        orderable: false
                    },
                    {
                        data: "subject",
                        title: "Tema Desarrollado",
                        orderable: false
                    },
                    {
                        data: null,
                        orderable: false,
                        className: "text-center",
                        title: "¿Dictada?",
                        render: function (row) {
                            if (row.isDictated) {
                                return `<i class="fa fa-custom fa-check-circle m--font-success"></i>`;
                            } else {
                                return `<i class="fa fa-custom fa-window-close m--font-danger"></i>`;
                            }
                        }
                    }
                ],
                columnDefs: [
                    {
                        targets: [4, 5, 6],
                        className: 'dt-body-center'
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload();
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            },
        },
        init: function () {
            this.teachers.init();
        }
    };

    var events = {
        onSearch: function () {
            $("#button_search").click(function () {
                datatable.teachers.reload();
            });
        },
        init: function () {
            this.onSearch();
        }
    };

    var select2 = {
        init: function () {
            this.terms.init();
            this.careers.init();
            this.teachers.initDisabled();
            this.courses.initDisabled();
        },
        terms: {
            init: function () {
                select2.terms.load();
            },
            load: function () {
                $.ajax({
                    url: `/periodos/get`.proto().parseURL()
                }).done(function (result) {
                    $("#terms").select2({
                        data: result.items,
                    });
                    $("#terms").val(result.selected).trigger("change");
                });
            },
        },
        careers: {
            init: function () {
                $.ajax({
                    url: `/get-departamentos-academicos/v2`.proto().parseURL()
                }).done(function (result) {
                    $("#academic_department").select2({
                        data: result,            
                    }).on("change",function(){
                        if ($("#academic_department").val() != _app.constants.guid.empty && $("#academic_department").val()!= ""){
                            select2.teachers.init($("#academic_department").val());
                        }else{
                            $("#teachers").val(_app.constants.guid.empty).trigger("change");
                            $("#courses").val(_app.constants.guid.empty).trigger("change");
                            select2.teachers.initDisabled();
                        }
                    });
                });
            },
        },
        teachers: {
            init: function (careerId) {
                $("#teachers").html('').select2({data: [{id: '', text: ''}]});
                $.ajax({
                    url: `/profesores/por-escuela-2/get?academicDepartmentId=${careerId}`.proto().parseURL()
                }).done(function (result) {
                    $("#teachers").select2({
                        placeholder: "Todos",
                        data: result.items,
                        disabled: false,
                        allowClear: true
                    }).on("change", function () {
                        if ($("#teachers").val() !== _app.constants.guid.empt && $("#teachers").val() !== null && $("#teachers").val() !== "") {
                            select2.courses.init();
                        } else {
                            select2.courses.initDisabled();
                        }

                    });
                });
            },
            initDisabled: function(){
                $("#teachers").select2({ disabled: true });
            }
        },
        courses: {
            init: function () {
                $("#courses").html('').select2({data: [{id: '', text: ''}]});
                $.ajax({
                    url: `/cursos-de-docente/get?teacherId=${$("#teachers").val()}&termId=${$("#terms").val()}`.proto().parseURL()
                }).done(function (result) {
                    $("#courses").select2({
                        placeholder: "Todos",
                        data: result,
                        disabled: false,
                        allowClear: true
                    })
                });
            },
            initDisabled: function(){
                $("#courses").select2({ disabled: true });
            }
        },
    };



    var other = {
        init: function () {
            $(".download-report").click(function () {

                if ($("#startSearchDate").val() === "" || $("#endSearchDate").val() === "") {
                    toastr.info("Es necesario seleccionar el rango de fechas.", "Información");
                    return;
                }

                var that = $(this);
                var url = "/admin/reportes/asistencias-clases/reporte?";
                url += `termId=${filteredValues.getTermId()}&`;
                if (filteredValues.getCareerId() !== "" && filteredValues.getCareerId() !== null && filteredValues.getCareerId() !== _app.constants.guid.empty) {
                    url += `academicDepartmentId=${filteredValues.getCareerId()}&`;
                }

                if (filteredValues.getTeacherId() !== "" && filteredValues.getTeacherId() !== null && filteredValues.getTeacherId() !== _app.constants.guid.empty) {
                    url += `teacherId=${filteredValues.getTeacherId()}&`;
                }

                if (filteredValues.getCourseId() !== "" && filteredValues.getCourseId() !== null && filteredValues.getCourseId() !== _app.constants.guid.empty) {
                    url += `courseId=${filteredValues.getCourseId()}&`;
                }

                url += `startSearchDate=${$("#startSearchDate").val()}&`;
                url += `endSearchDate=${$("#endSearchDate").val()}`;

                window.open(url, "_blank");
            });

            $(".download-excel-report").click(function () {
                if ($("#startSearchDate").val() === "" || $("#endSearchDate").val() === "") {
                    toastr.info("Es necesario seleccionar el rango de fechas.", "Información");
                    return;
                }


                var $btn = $(this);
                $btn.addLoader();
                $.fileDownload("/admin/reportes/asistencias-clases/reporte-excel".proto().parseURL(), {
                    httpMethod: "GET",
                    data: {
                        termId: $("#terms").val(),
                        academicDepartmentId: $("#academic_department").val(),
                        teacherId: $("#teachers").val(),
                        courseId: $("#courses").val(),
                        startSearchDate : $("#startSearchDate").val(),
                        endSearchDate : $("#endSearchDate").val()
                    },
                    successCallback: function () {
                        $btn.removeLoader();
                        showToastrSuccess();
                    },
                    failCallback: function () {
                        showToastrFail();
                    }
                });
            });
        }
    };


    return {
        init: function () {
            select2.init();
            datatable.init();
            other.init();
            events.init();
            searchDatePickers.init();
        }
    };
}();
$(function () {
    InitApp.init();
});

