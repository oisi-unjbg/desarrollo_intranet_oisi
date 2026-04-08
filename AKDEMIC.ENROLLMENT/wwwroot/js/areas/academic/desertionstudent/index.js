var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: "/academico/alumnos-abandono/get".proto().parseURL(),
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
                        title: "Estudiante",
                        data: "name"
                    },
                    {
                        title: "Facultad",
                        data: "faculty"
                    },
                    {
                        title: "Escuela Profesional",
                        data: "career"
                    },
                    {
                        title: "Ciclo",
                        data: "year"
                    },
                    {
                        title: "Ult. Periodo",
                        data: "lastTerm",
                        orderable: false,
                        render: function (data) {
                            return data;
                            //return `<span class="m-badge m-badge--warning m-badge--wide">${data}</span>`;

                            //if (data.status === 1) {
                            //    return `<span class="m-badge m-badge--success m-badge--wide">${data.lastTerm}</span>`;
                            //}

                            //if (data.status === 2) {
                            //    return `<span class="m-badge m-badge--warning m-badge--wide">${data.lastTerm}</span>`;
                            //}
                            //return `<span class="m-badge m-badge--danger m-badge--wide">${data.lastTerm}</span>`;
                        }
                    },
                    //{
                    //    title: "Opciones",
                    //    data: null,
                    //    orderable: false,
                    //    render: function (data) {
                    //        return `<button data-id="${data.id}" class="btn btn-sm btn-primary enable">Habilitar</button>`;
                    //    }
                    //}
                ],
                dom: 'Bfrtip',
                buttons: [{
                    text: 'Excel',
                    action: function () {
                        $.fileDownload(`/academico/alumnos-abandono/reporte-excel`.proto().parseURL(),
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
                            console.log("entro");
                        })
                            .fail(function () { alert('File download failed!'); })
                            .always(function () {
                                console.log("always");
                            });
                    }
                },
                {
                    text: 'PDF',
                    action: function () {
                        var button = $(this)[0].node;
                        $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                        $.fileDownload(`/academico/alumnos-abandono/reporte-pdf`.proto().parseURL(),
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
                        })
                            .fail(function () {
                                toastr.error("Error al descargar el archivo", "Error");
                            })
                            .always(function () {
                                $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                            });
                    }
                }]
            },
            init: function () {
                datatable.students.object = $("#students_table").DataTable(datatable.students.options);

                $("#students_table").on('click', '.enable', function () {
                    var data = $(this).data('id');

                    swal({
                        title: "¿Desea habilitar al estudiante?",
                        text: "Se habilitará al estudiante para poder matricularse en el siguiente periodo académico como estudiante irregular",
                        type: "success",
                        showCancelButton: true,
                        confirmButtonText: "Si, habilitar",
                        confirmButtonClass: "btn btn-success m-btn m-btn--custom",
                        cancelButtonText: "Cancelar"
                    }).then(function (result) {
                        if (result.value) {
                            $.ajax({
                                url: ("/academico/alumnos-abandono/habilitar").proto().parseURL(),
                                type: "POST",
                                data: {
                                    id: data
                                },
                                success: function () {
                                    toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);
                                    datatable.students.load();
                                },
                                error: function (e) {
                                    if (e.responseText !== null && e.responseText !== "") {
                                        toastr.error(e.responseText, _app.constants.toastr.title.error);
                                    }
                                    else {
                                        toastr.error(_app.constants.toastr.message.error.task, _app.constants.toastr.title.error);
                                    }
                                }
                            });
                        }
                    });
                });
            },
            load: function () {
                datatable.students.object.ajax.reload();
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

                    select.career.events();
                    select.faculty.events();

                    datatable.students.init();
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {
                        datatable.students.load();

                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una facultad",
                            disabled: true
                        });
                    } else {
                        console.log(facultyId);
                        datatable.students.load();
                        select.career.load($("#faculty_select").val());
                    }
                });
            }
        },
        career: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });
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
                    datatable.students.load();
                });
            }
        },
        init: function () {
            select.faculty.init();
            select.career.init();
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