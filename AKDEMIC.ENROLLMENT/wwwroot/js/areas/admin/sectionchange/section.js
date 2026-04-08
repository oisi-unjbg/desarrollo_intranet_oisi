var InitApp = function () {
    var sectionId = $("#sectionId").val();
    var vacancies = $("#Vacancies").text();
    var enrolledStudents = $("#EnrolledStudents").text();
    var vacanciesAvailable = $("#VancaciesAvailable").text();
    var CourseTermId = $("#CourseTermId").val();

    var datatable = {
        report: {
            object: null,
            options: {
                serverSide: true,
                filter: false,
                lengthChange: false,
                ajax: {
                    url: `/admin/cambio-seccion/seccion/${sectionId}/matriculados/datatable`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.searchValue = $("#search").val();
                    }
                },
                pageLength: 500,
                orderable: [],
                columns: [
                    {
                        title: "Nº",
                        data: null,
                        orderable: false,
                        render: function (a, b, c, d) {

                            return d.row + 1;
                        }
                    },
                    {
                        title: "Codigo",
                        data: "username",
                        orderable: false,
                    },
                    {
                        title: "Estudiante",
                        data: "fullname",
                        orderable: false,
                    },
                    {
                        title: "Cambio Sección",
                        data: null,
                        render: function (row) {
                            tpm = "";
                            tpm += `<select data-studentid=${row.studentId} class='m-select2 select-sections'></select>`;
                            return tpm;
                        }
                    }
                ],
                initComplete: function () {
                    select.sections.load();
                },
                fnDrawCallback: function () {
                    select.sections.load();
                }
            },
            reload: function () {
                this.object.ajax.reload(() => {
                    select.sections.load();
                });
            },
            init: function () {
                this.object = $("#data-table").DataTable(this.options);
            }
        },
        sections : {
            object: null,
            options: {
                ajax: {
                    url: `/admin/cambio-seccion/curso/secciones-detalles`.proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        data.sectionId = sectionId;
                    }
                },
                columns: [
                    {
                        title: "Sección",
                        data: "code",
                        orderable: false,
                    },
                    {
                        title: "Total Vacantes",
                        data: "vacancies",
                        orderable: false,
                    },
                    {
                        title: "Cant. Matriculados",
                        data: "enrolledStudents",
                        orderable: false,
                    },
                    {
                        title: "Vacantes Disponibles",
                        data: "vacanciesAvailable",
                        orderable: false,
                    },
                    {
                        title: "Estado",
                        orderable: false,
                        data: null,
                        render: function (row) {
                            //renderView
                            if (row.id == sectionId) {
                                vacancies = row.vacancies;
                                enrolledStudents = row.enrolledStudents;
                                vacanciesAvailable = row.vacanciesAvailable;
                            }

                            var tpm = "";
                            if (row.vacanciesAvailable <= 0) {
                                tpm += '<span class="m-badge  m-badge--metal m-badge--wide">Sin Vacantes</span>';
                            } else {
                                tpm += '<span class="m-badge  m-badge--primary m-badge--wide">Disponible</span>';
                            }
                            return tpm;
                        }
                    }
                ]
            },
            reload: function () {
                this.object.ajax.reload(() => {
                    datatable.sections.refreshView();
                });
            },
            refreshView: function () {
                $("#Vacancies").text(vacancies);
                $("#EnrolledStudents").text(enrolledStudents);
                $("#VacanciesAvailable").text(vacanciesAvailable);
            },
            init: function () {
                this.object = $("#sections_datatable").DataTable(datatable.sections.options);
            }
        },
        init: function () {
            this.report.init();
            this.sections.init();
        }
    }

    var modal = {
        section: {
            object: $("#modal_add_section"),
            form: {
                object: $("#add_section_form").validate({
                    submitHandler: function (formElement, e) {
                        e.preventDefault();
                        var formData = new FormData(formElement);
                        formData.append("CourseTermId", CourseTermId);
                        $("#add_section_form").find(":input").attr("disabled", true);

                        $.ajax({
                            url: "/admin/cambio-seccion/agregar-seccion",
                            type: "post",
                            data: formData,
                            contentType: false,
                            processData: false
                        })
                            .done(function (e) {
                                swal({
                                    type: "success",
                                    title: "Completado",
                                    text: "Sección agregada satisfactoriamente.",
                                    confirmButtonText: "Aceptar",
                                    allowOutsideClick: false
                                });
                                modal.section.object.modal("hide");
                                datatable.report.reload();
                                datatable.sections.reload();
                                select.pendingSections.load();
                            })
                            .fail(function (e) {
                                swal({
                                    type: "error",
                                    title: "Error",
                                    confirmButtonClass: "btn btn-danger m-btn m-btn--custom",
                                    confirmButtonText: "Aceptar",
                                    text: e.status === 502 ? "No hay respuesta del servidor" : e.responseText
                                });
                            })
                            .always(function () {
                                $("#add_section_form").find(":input").attr("disabled", false);
                            });
                    }
                })
            },
            events: {
                onHidden: function () {
                    modal.section.object.on('hidden.bs.modal', function (e) {
                        modal.section.form.object.resetForm();
                        $(".select2-section-codes").val(null).trigger("change");
                    });
                },
                init: function () {
                    this.onHidden();
                }
            },
            inti: function () {
                this.events.init();
            }
        },
        init: function () {
            modal.section.inti();
        }
    };

    var select = {
        pendingSections: {
            load: function () {
                $.ajax({
                    url: `/admin/cambio-seccion/obtener-codigo-seccion-disponibles/${CourseTermId}`,
                    type: "GET"
                })
                    .done(function (e) {
                        $(".select2-section-codes").empty();
                        $(".select2-section-codes").select2({
                            data: e,
                            placeholder: "Seleccionar sección",
                            allowClear: true,
                            dropdownParent: modal.section.object
                        });
                        $(".select2-section-codes").val(null).trigger("change");
                    })
            }
        },
        sections: {
            load: function () {
                mApp.block("#data-table", {
                    message : "Cargando secciones..."
                });

                $.ajax({
                    url: `/admin/cambio-seccion/obtener-secciones-disponibles/${$("#sectionId").val()}`,
                    type: "GET"
                })
                    .done(function (e) {
                        $(".select-sections ").empty();
                        $(".select-sections ").select2({
                            data: e,
                            placeholder: "Seleccionar sección"
                        });

                        mApp.unblock("#data-table");
                    })
            }
        },
        init: function () {
            select.pendingSections.load();
        }
    }

    var search = {
        init: function () {
            $("#search").doneTyping(function () {
                datatable.report.reload();
            });
        }
    };

    var events = {
        alert: {
            show: function (message) {
                $("#m-alert-ul").html("");
                $("#alert").removeClass("d-none");
                $("#m-alert-ul").html(message);

            },
            hide: function () {
                $("#m-alert-ul").html("");
                $("#alert").addClass("d-none");
            }
        },
        onSaveChanges: function () {
            $("#saveChanges").on("click", function () {
                var $button = $(this);
                $button.addLoader();
                var values = $("#data-table").find(".select-sections");

                var formData = new FormData();
                formData.append("CurrentSectionId", $("#sectionId").val());

                for (var i = 0; i < values.length; i++) {
                    var studentId = $(values[i]).data("studentid");
                    var newSectionId = $(values[i]).val();
                    formData.append(`Details[${i}].StudentId`, studentId);
                    formData.append(`Details[${i}].NewSectionId`, newSectionId);
                }

                $.ajax({
                    url: `/admin/cambio-seccion/seccion/${$("#sectionId").val()}/cambiar-secciones`,
                    type: "POST",
                    data: formData,
                    contentType: false,
                    processData: false
                })
                    .done(function () {
                        events.alert.hide();
                        datatable.report.reload();
                        datatable.sections.reload();
                        swal({
                            type: "success",
                            title: "Completado",
                            text: "Cambio realizado con éxito.",
                            confirmButtonText: "Aceptar"
                        });
                    })
                    .fail(function (e) {
                        events.alert.show(e.responseText);
                        toastr.error("No se pudo hacer los cambios, revisar los errores.", "Error");
                    })
                    .always(function () {
                        $button.removeLoader();
                    })
            })
        },
        init: function () {
            this.onSaveChanges();
        }
    }

    return {
        init: function () {
            search.init();
            datatable.init();
            events.init();
            modal.init();
            select.init();
        }
    };
}();

$(function () {
    InitApp.init();
});



