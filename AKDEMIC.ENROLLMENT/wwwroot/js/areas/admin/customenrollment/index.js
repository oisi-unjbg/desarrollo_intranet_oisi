var InitApp = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                ajax: {
                    url: "/admin/matricula-especial/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;

                        data.search = $("#search").val();
                        data.term = $("#select_term").val();
                        data.faculty = $("#faculty_select").val();
                        data.career = $("#career_select").val();
                        data.type = $("#type_select").val();
                    },
                },
                columns: [
                    {
                        data: "code",
                        title: "Código"
                    },
                    {
                        data: "name",
                        title: "Estudiante"
                    },
                    {
                        data: "career",
                        title: "Escuela Profesional"
                    },
                    {
                        data: "faculty",
                        title: "Facultad"
                    },
                    {
                        data: "credits",
                        title: "Créditos"
                    },
                    {
                        data: "special",
                        title: "Especial",
                        render: function (data) {
                            return data ? "Si" : "No";
                        }
                    },
                    {
                        data: null,
                        title: "Opciones",
                        orderable: false,
                        render: function (data) {
                            if (data.active) {
                                return `<div class="table-options-section"><button type="button" data-id="${data.id}" data-object="${data.proto().encode()}" class="btn btn-info btn-sm m-btn m-btn--icon m-btn--icon-only btn-edit" title=""><i class="la la-edit"></i></button></div>`;
                            }
                        }
                    }
                ],
                dom: 'Bfrtip',
                buttons: [
                    {
                        text: 'Excel',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);

                            $.fileDownload(`/admin/matricula-especial/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        search: $("#search").val(),
                                        term: $("#select_term").val(),
                                        faculty: $("#faculty_select").val(),
                                        career: $("#career_select").val()
                                    }
                                }
                            )
                                .done(function () {
                                    toastr.success("Archivo descargado satisfactoriamente", "Éxito");
                                })
                                .fail(function () {
                                    toastr.error("Error al descargar el archivo", "Error");
                                })
                                .always(function () {
                                    $(button).removeClass("m-loader m-loader--right m-loader--primary").attr("disabled", false);
                                });
                        }
                    }
                ]
            },
            init: function () {
                datatable.students.object = $("#students_table").DataTable(datatable.students.options);

                $('#students_table').on('click', '.btn-edit', function (e) {

                    var student = $(this).data("object");
                    student = student.proto().decode();

                    form.edit.load(student);
                });

                //$(".dt-buttons").hide();
            },
            reload: function () {
                datatable.students.object.ajax.reload();

            }
        }
    };

    var form = {
        edit: {
            object: $("#edit-form").validate({
                submitHandler: function (e) {
                    mApp.block("#enrollment_modal .modal-content");

                    $.ajax({
                        url: $(e).attr("action"),
                        type: "POST",
                        data: $(e).serialize()
                    }).done(function () {
                        $(".modal").modal("hide");
                        $(".m-alert").addClass("m--hide");

                        toastr.success(_app.constants.toastr.message.success.task, _app.constants.toastr.title.success);

                        datatable.students.reload();
                        form.edit.clear();
                    }).fail(function (error) {
                        if (error.responseText !== null && error.responseText !== "") $("#editAlertText").html(error.responseText);
                        else $("#editAlertText").html(_app.constants.ajax.message.error);

                        $("#editAlert").removeClass("m--hide").show();
                    }).always(function () {
                        mApp.unblock("#enrollment_modal .modal-content");
                    });
                }
            }),
            load: function (student) {

                $.ajax({
                    url: `/admin/matricula-especial/get-estudiante-observacion?termId=${student.termId}&studentId=${student.studentId}`,
                    type: "GEt"
                })
                    .done(function (e) {
                        if (e != null) {
                            $(".last-student-observation").removeClass("d-none");
                            $(".last-student-observation-date").removeClass("d-none");
                            $(".last-student-observation").text(`Modificado por : ${e.user}`);
                            $(".last-student-observation-date").text(`Fecha : ${e.createdAt}`);
                        }
                    })

                $("#enrollment_modal").modal("toggle");
                $("#Id").val(student.id);
                $("#Name").text(student.name);
                $("#Code").text(student.code);
                $("#Faculty").text(student.faculty);
                $("#Career").text(student.career);
                $("#CreditsLimit").val(student.credits);
                $("#OldCreditsLimit").val(student.credits);
                $("#Observations").val(student.observations);

                if (student.special) {
                    $("#Special").prop("checked", true);
                    $("#CreditsLimit").prop("disabled", false);
                } else {
                    $("#Special").prop("checked", false);
                    $("#CreditsLimit").prop("disabled", true);
                }

                if (student.rectification) {
                    $("#Rectification").prop("checked", true);
                } else {
                    $("#Rectification").prop("checked", false);
                }

                if (student.isOnline) {
                    $("#IsOnline").prop("checked", true);
                } else {
                    $("#IsOnline").prop("checked", false);
                }

            },
            clear: function () {
                form.edit.object.resetForm();
                $("#Special").prop("checked", false);
                $(".custom-file").find(".custom-file-label").text("Buscar archivo..");
            }
        }
    };

    var select = {
        term: {
            init: function () {
                $("#career_select").select2({
                    placeholder: "Seleccione una facultad"
                });

                $.ajax({
                    url: "/periodos/get".proto().parseURL()
                }).done(function (data) {
                    $("#select_term").select2({
                        data: data.items
                    });

                    if (data.selected !== null) {
                        $("#select_term").val(data.selected);
                        $("#select_term").trigger("change.select2");
                    }

                    datatable.students.init();

                    $("#select_term").on("change", function (e) {
                        datatable.students.reload();
                    });
                });
            }
        },
        faculty: {
            init: function () {
                $.ajax({
                    url: "/facultades/get".proto().parseURL()
                }).done(function (data) {

                    data.items.unshift({ id: _app.constants.guid.empty, text: "Todas" });

                    $("#faculty_select").select2({
                        data: data.items,
                        minimumResultsForSearch: 10
                    });

                    select.career.events();
                    select.faculty.events();
                });
            },
            events: function () {
                $("#faculty_select").on("change", function () {
                    var facultyId = $("#faculty_select").val();

                    if (facultyId === _app.constants.guid.empty) {


                        $("#career_select").empty();
                        $("#career_select").select2({
                            placeholder: "Seleccione una facultad",
                            disabled: true
                        });
                    } else {
                        //console.log(facultyId);
                        select.career.load($("#faculty_select").val());
                    }

                    datatable.students.reload();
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
                    datatable.students.reload();
                });
            }
        },
        type: {
            init: function () {
                //$.ajax({
                //    url: "/alumno/tipos/v2/get".proto().parseURL()
                //}).done(function (data) {
                //    $("#type_select").select2({
                //        data: data.items,
                //        minimumResultsForSearch: 10
                //    });

                //    $("#type_select").on("change", function () {
                //        datatable.students.reload();
                //    });
                //});

                $("#type_select").select2({
                    minimumResultsForSearch: 10
                });

                $("#type_select").on("change", function () {
                    datatable.students.reload();

                    var type = $("#type_select").val();
                    console.log(type);

                    if (type == "1") {
                        $(".dt-buttons").show();
                    }
                    else {
                        $(".dt-buttons").hide();
                    }
                });
            }
        },
        init: function () {
            select.faculty.init();
            select.career.init();
            select.type.init();

            select.term.init();
        }
    };

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            });
        }
    };

    var events = {
        init: function () {
            $("#Special").change(function () {
                if (this.checked) {
                    $("#CreditsLimit").prop("disabled", false);
                }
                else {
                    $("#CreditsLimit").prop("disabled", true);
                    $("#CreditsLimit").val($("#OldCreditsLimit").val());
                }
            });
            $("#File").on('change', function (event) {
                $(this).valid();
                $(this).next('.custom-file-label').html(event.target.files[0].name);
            });
            $('#enrollment_modal').on('hide.bs.modal', function (e) {
                $(".last-student-observation").addClass("d-none");
                $(".last-student-observation-date").addClass("d-none");
            })
        }
    };

    return {
        init: function () {
            //datatable.students.init();

            select.init();
            search.init();
            events.init();
        }
    };
}();

$(function () {
    InitApp.init();
});