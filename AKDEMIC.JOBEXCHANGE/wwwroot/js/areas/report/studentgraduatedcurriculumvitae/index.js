var InitApp = function () {
    var datatable = {
        studentCurriculums: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: "/reporte/egresados-curriculums/datatable/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.searchValue = $("#search").val();
                        data.careerId = $("#careerId").val();
                        data.state = $("#state").val();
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
                        title: "Apellidos y Nombres",
                        data: "fullName"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "careerName"
                    },
                    {
                        title: "Ciclo Actual",
                        data: "currentAcademicYear"
                    },
                    {
                        title: "Grado",
                        data: "studentStatus"
                    },
                    {
                        title: "Fecha de actualización",
                        data: "curriculumVitaeDate",
                        orderable: false
                    },
                    {
                        title: "Opciones",
                        data: null,
                        orderable: false,
                        render: function (data) {
                            var template = "";
                            var downloadUrl = `/documentos/${data.curriculumVitaeFileUrl}`.proto().parseURL();
                            //download
                            template += `<a href="${downloadUrl}"  `;
                            template += "class='btn btn-success ";
                            template += "m-btn btn-sm m-btn--icon' ";
                            template += " download>";
                            template += "<i class='la la-download'></i></a> ";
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
            },
        },
        init: function () {
            this.studentCurriculums.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.studentCurriculums.reload();
            });
        }
    };
    var select = {
        init: function () {
            this.careers.init();
            this.states.init();
        },
        states: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $("#state").select2();
            },
            events: function () {
                $("#state").on("change", function () {
                    datatable.studentCurriculums.reload();
                });
            }
        },
        careers: {
            init: function () {
                this.load();
                this.events();
            },
            load: function () {
                $.ajax({
                    url: ("/carreras/v2/get").proto().parseURL(),
                    type: "GET"
                }).done(function (result) {
                    $("#careerId").select2({
                        data: result.items,
                    });
                });
            },
            events: function () {
                $("#careerId").on("change", function () {
                    datatable.studentCurriculums.reload();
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