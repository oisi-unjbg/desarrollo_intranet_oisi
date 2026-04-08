var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: "/academico/alumnos-invictos/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                        data.search = $("#search").val();
                    }
                },
                columns: [
                    {
                        title: "Código",
                        data: "code"
                    },
                    {
                        title: "Nombre completo",
                        data: "name"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Ciclo",
                        data: "academicYear"
                    }
                ],
                dom: 'Bfrtip',
                //buttons: [
                //    'csv', 'excel', 'pdf'
                //],
                buttons: [{
                    text: 'Excel',
                    action: function () {

                        $.fileDownload(`/academico/alumnos-invictos/excel`.proto().parseURL(),
                            {
                                httpMethod: 'GET',
                                data: {
                                    faculty: $("#faculty_select").val(),
                                    career: $("#career_select").val(),
                                    search: $("#search").val()
                                },
                                successCallback: function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                }
                            }
                        ).done(function () {
                                //alert('File download a success!');

                                console.log("entro");
                            })
                            .fail(function () { alert('File download failed!'); })
                            .always(function () {
                                console.log("always");
                            });

                        //$.fileDownload($(this).prop('href'))
                        //    .done(function () { alert('File download a success!'); })
                        //    .fail(function () { alert('File download failed!'); });


                        //return false;
                        //var params = datatable.students.object.ajax.params();
                        //window.location.href = `/academico/alumnos-invictos/excel?faculty=${$("#faculty_select").val()}&career=${$("#career_select").val()}&search=${$("#search").val()}`.proto().parseURL();

                        //$.ajax({
                        //    url: "/mysite/download",
                        //    data: dt.ajax.params()
                        //});
                    }
                }]
            },
            init: function () {
                datatable.students.object = $("#students_table").DataTable(datatable.students.options);
            },
            reload: function () {
                this.object.ajax.reload();
            }
        }
    };

    var select = {
        faculty: {
            init: function () {
                $.ajax({
                    url: ("/facultades/get").proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    datatable.students.init();

                    select.faculty.events();
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una escuela",
                            disabled: true
                        });
                    } else {
                        select.career.load($("#faculty_select").val());
                    }

                    datatable.students.reload();
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una escuela"
                });
                select.career.events();
            },
            load: function (faculty) {
                $.ajax({
                    url: `/facultades/${faculty}/carreras/get`.proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#career_select").empty();
                    $("#career_select").select2({
                        placeholder: "Seleccione una escuela",
                        data: data.items,
                        minimumResultsForSearch: 10,
                        disabled: false
                    });
                });
            },
            events: function () {
                $("#career_select").on("change", function () {
                    datatable.students.reload();
                });
            }
        },
        init: function () {
            this.faculty.init();
            this.career.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.object.ajax.reload();
            });
        }
    };

    return {
        init: function () {
            select.init();

            search.init();
        }
    };
}();

$(function () {
    InitApp.init();
});