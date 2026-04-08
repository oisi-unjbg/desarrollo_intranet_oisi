var index = function () {

    var datatable = {
        students: {
            object: null,
            options: {
                //pageLength : 20,
                ajax: {
                    url: "/academico/resumen-academico/get".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.careerId = $("#career_select").val();
                        data.search = $("#search").val();
                        data.unbetean = $("#unbeaten_select").val();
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
                        title: "Ciclo",
                        data: "academicYear"
                    },
                    {
                        title: "Creditos Matriculados",
                        data: "totalCredits",
                        orderable :false
                    },
                    {
                        title: "Créditos Aprobados",
                        data: "approvedCredits",
                        orderable: false
                    },
                    {
                        title: "Estado",
                        data: null,
                        render: function (row) {
                            var tpm = "";
                            if (row.totalCredits == row.approvedCredits) {
                                tpm = `<span class="m-badge m-badge--primary m-badge--wide">Invicto</span>`;
                            } else {
                                tpm = `<span class="m-badge m-badge--warning m-badge--wide">No Invicto</span>`;
                            }
                            return tpm;
                        }
                    },
                    {
                        title: "Opciones",
                        data: null,
                        render: function (data) {
                            console.log(data);
                            var tpm = `<button data-student='${data.name}' data-id='${data.id}' class="btn btn-details btn-primary btn-sm m-btn  m-btn m-btn--icon"><span><i class="la la-eye"></i><span>Detalles</span></span></button>`;
                            return tpm;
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
                            $.fileDownload(`/academico/resumen-academico/reporte-excel`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        careerId: $("#career_select").val(),
                                        search: $("#search").val(),
                                        unbetean: $("#unbeaten_select").val()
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
                    },
                    {
                        text: 'PDF',
                        action: function () {
                            var button = $(this)[0].node;
                            $(button).addClass("m-loader m-loader--right m-loader--primary").attr("disabled", true);
                            $.fileDownload(`/academico/resumen-academico/reporte-pdf`.proto().parseURL(),
                                {
                                    httpMethod: 'GET',
                                    data: {
                                        termId: $("#term_select").val(),
                                        careerId: $("#career_select").val(),
                                        search: $("#search").val(),
                                        unbetean: $("#unbeaten_select").val()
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
                    },
                ]
            },
            events: {
                onDetails: function () {
                    $("#students_table").on("click", ".btn-details", function () {
                        var id = $(this).data("id");
                        var name = $(this).data("student");
                        modal.details.show(id, name);
                    });
                },
                init: function () {
                    this.onDetails();
                }
            },
            init: function () {
                datatable.students.object = $("#students_table").DataTable(datatable.students.options);
                datatable.students.events.init();
            },
            reload: function () {
                this.object.ajax.reload();
            }
        },
        studentSections: {
            object: null,
            studentId: null,
            options: {
                pageLength: 20,
                ajax: {
                    url: "/academico/resumen-academico/get-matriculas".proto().parseURL(),
                    type: "GET",
                    dataType: "JSON",
                    data: function (data) {
                        delete data.columns;
                        data.termId = $("#term_select").val();
                        data.studentId = datatable.studentSections.studentId;
                    }
                },
                columns: [
                    {
                        title: "Cod",
                        data: "code"
                    },
                    {
                        title: "Curso",
                        data: "course"
                    },
                    {
                        title: "Cred",
                        data: "credits"
                    },
                    {
                        title: "Sección",
                        data: "section"
                    },
                    {
                        title: "Nota",
                        data: "grade"
                    }
                ]
            },
            reload: function () {
                datatable.studentSections.object.ajax.reload();
            },
            init: function () {
                datatable.studentSections.object = $("#studentsections_table").DataTable(datatable.studentSections.options);
            }
        },
        init: function () {
            datatable.studentSections.init();
        }
    };

    var select = {
        term: {
            load: function () {
                $.ajax({
                    url: ("/periodos-finalizados/get").proto().parseURL()
                }).done(function (e) {
                    $("#term_select").select2({
                        data: e,
                        placeholder: "Seleccionar periodo"
                    }).trigger("change");
                });
            },
            events: {
                onChange: function () {
                    $("#term_select").on("change", function () {
                        if (datatable.students.object === null) {
                            datatable.students.init();
                        } else {
                            datatable.students.reload();
                        }
                    })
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
        career: {
            load: function () {
                $("#career_select").select2({
                    ajax: {
                        delay: 1000,
                        url: (`/carreras/get/v2`).proto().parseURL()
                    },
                    allowClear: true,
                    minimumInputLength: 0,
                    placeholder: "Seleccione escuela profesional"
                });
            },
            events: {
                onChange: function () {
                    $("#career_select").on("change", function () {
                        datatable.students.reload();
                    })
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
        unbeaten: {
            load: function () {
                $("#unbeaten_select").select2({
                    placeholder: "Seleccione estado",
                    minimumResultsForSearch: -1

                });
            },
            events: {
                onChange: function () {
                    $("#unbeaten_select").on("change", function () {
                        datatable.students.reload();
                    })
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
            select.career.init();
            select.unbeaten.init();
        }
    }

    var modal = {
        details: {
            object: $("#modal_studentsections"),
            show: function (studentId, studentName) {
                modal.details.object.find(".modal-title").text(studentName);
                modal.details.object.modal("show");
                datatable.studentSections.studentId = studentId;
                datatable.studentSections.reload();
            },
        }
    }

    var events = {
        onSearch: function () {
            $("#search").doneTyping(function () {
                datatable.students.reload();
            })
        },
        init: function () {
            events.onSearch();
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
});